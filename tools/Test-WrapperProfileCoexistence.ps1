<#
.SYNOPSIS
Exercises packaged stable and beta SchemaExtensions wrappers together, offline.

.DESCRIPTION
Run in a fresh PowerShell 7 process with the locally packaged Authentication module on
PSModulePath. Unpacks both wrapper packages as installed modules, imports them in the chosen
order, and captures authenticated requests after the real Authentication token handler.
No live OAuth or Graph requests are made. Run once per import order.
Supply both Users package paths to also exercise Get-MgUser and Get-MgBetaUser.
Use -Environment USGov to check sovereign endpoint selection.
#>
[Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSAvoidUsingConvertToSecureStringWithPlainText', '', Justification = 'Dummy tokens for offline HTTP transport tests; no real credentials are used.')]
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$StablePackagePath,
    [Parameter(Mandatory)][string]$BetaPackagePath,
    [string]$StableUsersPackagePath,
    [string]$BetaUsersPackagePath,
    [ValidateSet('StableFirst', 'BetaFirst')][string]$ImportOrder = 'StableFirst',
    [string]$Environment = 'Global',
    [Parameter(DontShow)][switch]$ChildProcess,
    [Parameter(DontShow)][string]$StagingPath
)

$ErrorActionPreference = 'Stop'
if ($PSEdition -ne 'Core') { throw 'This gate requires PowerShell 7.' }
if (Get-Module Microsoft.Graph.Authentication) { throw 'Run this gate in a fresh process.' }
if ([bool]$StableUsersPackagePath -ne [bool]$BetaUsersPackagePath) { throw 'Supply both Users packages or neither.' }
$staging = Join-Path ([IO.Path]::GetTempPath()) "wrapper-coexistence-$([guid]::NewGuid().ToString('N'))"
if (-not $ChildProcess) {
    try {
        $usersArguments = @()
        if ($StableUsersPackagePath) {
            $usersArguments = @('-StableUsersPackagePath', $StableUsersPackagePath, '-BetaUsersPackagePath', $BetaUsersPackagePath)
        }
        & (Get-Process -Id $PID).Path -NoProfile -NonInteractive -File $PSCommandPath `
            -StablePackagePath $StablePackagePath -BetaPackagePath $BetaPackagePath `
            -ImportOrder $ImportOrder -Environment $Environment -ChildProcess -StagingPath $staging @usersArguments
        if ($LASTEXITCODE -ne 0) { throw "Coexistence child process failed with exit code $LASTEXITCODE." }
    }
    finally {
        if (Test-Path -LiteralPath $staging) { Remove-Item -LiteralPath $staging -Recurse -Force }
    }
    return
}
if (-not $StagingPath) { throw '-ChildProcess requires -StagingPath.' }
$staging = $StagingPath
$originalModulePath = $env:PSModulePath
$clients = [Collections.Generic.List[Net.Http.HttpClient]]::new()
$checks = [Collections.Generic.List[string]]::new()
$session = $null

function Expand-WrapperPackage([string]$Path, [string]$Name) {
    $destination = Join-Path $staging $Name
    [IO.Compression.ZipFile]::ExtractToDirectory((Resolve-Path -LiteralPath $Path).Path, $destination)
    $manifestPath = Join-Path $destination "$Name.psd1"
    $manifest = Import-PowerShellDataFile $manifestPath
    $nuspec = @(Get-ChildItem $destination -Filter '*.nuspec' -File)
    if ($nuspec.Count -ne 1 -or ([xml](Get-Content $nuspec[0].FullName -Raw)).package.metadata.id -cne $Name) {
        throw "Package ID must match its public module name: $Name"
    }
    $assemblyName = $Name -replace '^Microsoft\.Graph\.', 'Microsoft.Graph.Wrapper.'
    if ($manifest.RootModule -cne "$assemblyName.dll" -or $manifest.RequiredAssemblies) {
        throw "Incorrect package module identity or dependency preloads: $Name"
    }
    if (@($manifest.RequiredModules | Where-Object ModuleName -eq 'Microsoft.Graph.Authentication').Count -ne 1) {
        throw "Package must require Authentication: $Name"
    }
    $owned = @("$assemblyName.dll", "$assemblyName.Client.dll", 'Microsoft.Graph.Wrapper.Runtime.dll') | Sort-Object
    $actual = @(Get-ChildItem $destination -Recurse -Filter '*.dll' -File | ForEach-Object Name | Sort-Object)
    if (Compare-Object $owned $actual) { throw "Package contains missing or unowned assemblies: $Name" }
    return [pscustomobject]@{ Name = $Name; AssemblyName = $assemblyName; Manifest = $manifestPath; Guid = $manifest.Guid }
}

try {
    $stable = Expand-WrapperPackage $StablePackagePath 'Microsoft.Graph.SchemaExtensions'
    $beta = Expand-WrapperPackage $BetaPackagePath 'Microsoft.Graph.Beta.SchemaExtensions'
    if ($stable.Guid -eq $beta.Guid) { throw 'Profiles share a manifest GUID.' }
    $stablePackages = @($stable)
    $betaPackages = @($beta)
    if ($StableUsersPackagePath) {
        $stablePackages += Expand-WrapperPackage $StableUsersPackagePath 'Microsoft.Graph.Users'
        $betaPackages += Expand-WrapperPackage $BetaUsersPackagePath 'Microsoft.Graph.Beta.Users'
        if ($stablePackages[1].Guid -eq $betaPackages[1].Guid) { throw 'Users profiles share a manifest GUID.' }
    }
    $env:PSModulePath = "$staging$([IO.Path]::PathSeparator)$originalModulePath"
    $imports = if ($ImportOrder -eq 'StableFirst') { $stablePackages + $betaPackages } else { $betaPackages + $stablePackages }
    foreach ($package in $imports) { Import-Module $package.Name }
    $auth = Get-Module Microsoft.Graph.Authentication
    if (-not $auth) { throw 'Normal wrapper imports did not load Authentication.' }
    foreach ($package in $imports) {
        $prefix = if ($package.Name -like 'Microsoft.Graph.Beta.*') { 'MgBeta' } else { 'Mg' }
        $module = Get-Module $package.Name
        $manifest = Import-PowerShellDataFile $package.Manifest
        if ($module.ExportedCmdlets.Count -ne $manifest.CmdletsToExport.Count) { throw 'Manifest exports were shadowed.' }
        foreach ($command in $module.ExportedCmdlets.Values) {
            if ($command.Noun -notmatch "^$prefix" -or
                ($prefix -eq 'Mg' -and $command.Noun -match '^MgBeta') -or
                (Get-Command $command.Name).ModuleName -cne $package.Name) {
                throw "Incorrect profile command export: $($command.Name)"
            }
        }
    }
    $checks.Add('Both installed package identities, GUIDs and command surfaces coexist')

    Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WrapperCoexistenceTest
{
    public sealed class CapturedRequest
    {
        public string Method;
        public string Uri;
        public string Body;
        public string Authorization;
    }
    public sealed class TerminalHandler : DelegatingHandler
    {
        public readonly List<CapturedRequest> Requests = new List<CapturedRequest>();
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Requests.Add(new CapturedRequest {
                Method = request.Method.Method,
                Uri = request.RequestUri.AbsoluteUri,
                Body = request.Content == null ? "" : await request.Content.ReadAsStringAsync(),
                Authorization = request.Headers.Authorization == null ? "" : request.Headers.Authorization.ToString()
            });
            if (request.Method == HttpMethod.Delete || request.Method.Method == "PATCH")
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            bool list = request.RequestUri.AbsolutePath.EndsWith("/schemaExtensions", StringComparison.Ordinal)
                && request.Method == HttpMethod.Get;
            string json = list ? "{\"value\":[{\"id\":\"offline-proof\"}]}" : "{\"id\":\"offline-proof\"}";
            return new HttpResponseMessage(HttpStatusCode.OK) {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }
    }
}
'@
    $null = Get-MgContext
    $core = @([AppDomain]::CurrentDomain.GetAssemblies() | Where-Object { $_.GetName().Name -eq 'Microsoft.Graph.Authentication.Core' })
    if ($core.Count -ne 1) { throw 'Expected a single Authentication.Core identity.' }
    $session = $core[0].GetType('Microsoft.Graph.PowerShell.Authentication.GraphSession', $true).GetProperty('Instance').GetValue($null)
    . (Join-Path $PSScriptRoot '..\src\Authentication\Authentication\test\TypeHelpers.ps1')
    Set-MgTestDataStore
    $factory = $core[0].GetType('Microsoft.Graph.PowerShell.Authentication.Core.Http.GraphHttpClientFactory', $true)
    $token = 'offline-coexistence-token'
    $id = 'extension /% space'
    $endpoint = (Get-MgEnvironment -Name $Environment).GraphEndpoint.TrimEnd('/')
    $types = @{}

    function Set-OfflineClient {
        $handler = [WrapperCoexistenceTest.TerminalHandler]::new()
        $client = $factory.GetMethod('Create').Invoke($null, @(
            $session.AuthContext, $session.RequestContext, [Net.Http.DelegatingHandler[]]@($handler), $null, $false
        ))
        $clients.Add($client)
        $session.GraphHttpClient = $client
        return $handler
    }

    function Assert-Request([int]$Before, [string]$Method, [string]$Uri) {
        if ($handler.Requests.Count -ne $Before + 1) { throw 'Expected exactly one HTTP request; no implicit readback is allowed.' }
        $request = $handler.Requests[$Before]
        if ($request.Method -cne $Method -or $request.Uri -cne $Uri -or $request.Authorization -cne "Bearer $token") {
            throw "Incorrect authenticated profile request: $($request | ConvertTo-Json -Compress)"
        }
    }

    function Invoke-ProfileReads {
        foreach ($profile in 'v1.0', 'beta', 'v1.0', 'beta') {
            $prefix = if ($profile -eq 'beta') { 'MgBeta' } else { 'Mg' }
            $namespace = if ($profile -eq 'beta') { 'Microsoft.Graph.PowerShell.Beta.SchemaExtensions' } else { 'Microsoft.Graph.PowerShell.SchemaExtensions' }
            $assembly = if ($profile -eq 'beta') { $beta.AssemblyName } else { $stable.AssemblyName }
            $command = Get-Command "Get-${prefix}SchemaExtension"
            if ($command.ImplementingType.FullName -cne "$namespace.Get${prefix}SchemaExtensionCommand" -or
                $command.ImplementingType.Assembly.GetName().Name -cne $assembly) { throw 'Wrong wrapper CLR identity.' }
            $before = $handler.Requests.Count
            $result = & $command -SchemaExtensionId $id
            Assert-Request $before 'GET' "$endpoint/$profile/schemaExtensions/$([uri]::EscapeDataString($id))"
            if ($result.Id -cne 'offline-proof' -or
                $result.GetType().FullName -cne "$namespace.Client.Models.SchemaExtension" -or
                $result.GetType().Assembly.GetName().Name -cne "$assembly.Client") { throw 'Wrong typed profile output.' }
            $types[$profile] = $result.GetType()
            $before = $handler.Requests.Count
            $list = @(& $command)
            Assert-Request $before 'GET' "$endpoint/$profile/schemaExtensions"
            if ($list.Count -ne 1 -or $list[0].GetType() -ne $types[$profile]) { throw 'List dispatcher used the wrong worker or model.' }
            if ($StableUsersPackagePath) {
                $before = $handler.Requests.Count
                $user = & "Get-${prefix}User" -UserId $id
                Assert-Request $before 'GET' "$endpoint/$profile/users/$([uri]::EscapeDataString($id))"
                $userNamespace = if ($profile -eq 'beta') { 'Microsoft.Graph.PowerShell.Beta.Users' } else { 'Microsoft.Graph.PowerShell.Users' }
                $userAssembly = if ($profile -eq 'beta') { 'Microsoft.Graph.Wrapper.Beta.Users.Client' } else { 'Microsoft.Graph.Wrapper.Users.Client' }
                if ($user.Id -cne 'offline-proof' -or $user.GetType().FullName -cne "$userNamespace.Client.Models.User" -or
                    $user.GetType().Assembly.GetName().Name -cne $userAssembly) { throw 'Users dispatcher returned the wrong profile model.' }
            }
        }
    }

    Connect-MgGraph -AccessToken (ConvertTo-SecureString $token -AsPlainText -Force) -Environment $Environment -NoWelcome
    $handler = Set-OfflineClient
    $transport = $session.GraphHttpClient
    $baseAddress = $transport.BaseAddress
    Invoke-ProfileReads
    if ($types['v1.0'] -eq $types['beta']) { throw 'Profiles share a client model identity.' }
    foreach ($profile in 'v1.0', 'beta') {
        $prefix = if ($profile -eq 'beta') { 'MgBeta' } else { 'Mg' }
        $collection = "$endpoint/$profile/schemaExtensions"
        $item = "$collection/$([uri]::EscapeDataString($id))"
        foreach ($verb in 'New', 'Update', 'Remove') {
            $arguments = @{ Confirm = $false }
            if ($verb -ne 'New') { $arguments.SchemaExtensionId = $id }
            if ($verb -ne 'Remove') {
                $arguments.Description = "typed $profile body"
                $arguments.TargetTypes = @('User')
                $arguments.Properties = @(@{ Name = 'testProperty'; Type = 'String' })
            }
            $before = $handler.Requests.Count
            $result = & "$verb-${prefix}SchemaExtension" @arguments
            $method = switch ($verb) { New { 'POST' } Update { 'PATCH' } Remove { 'DELETE' } }
            Assert-Request $before $method $(if ($verb -eq 'New') { $collection } else { $item })
            if ($verb -eq 'New' -and $result.GetType() -ne $types[$profile]) { throw 'POST returned the wrong profile model.' }
            if ($verb -ne 'New' -and $null -ne $result) { throw '204 mutation unexpectedly returned output.' }
            if ($verb -ne 'Remove') {
                $body = $handler.Requests[$before].Body | ConvertFrom-Json
                if ($body.description -cne $arguments.Description -or $body.targetTypes[0] -cne 'User' -or
                    $body.properties[0].name -cne 'testProperty' -or $body.properties[0].type -cne 'String') {
                    throw 'Incorrect typed profile mutation body.'
                }
            }
        }
    }
    if (-not [object]::ReferenceEquals($transport, $session.GraphHttpClient) -or
        -not [object]::Equals($baseAddress, $transport.BaseAddress)) { throw 'Profile switching mutated the shared transport.' }
    $checks.Add('Alternating authenticated item/list dispatch, typed CRUD, encoded IDs and profile endpoints; PATCH204 has no GET')
    if ($StableUsersPackagePath) { $checks.Add('Get-MgUser and Get-MgBetaUser coexist and dispatch authenticated typed requests') }

    $null = Set-MgRequestContext -ClientTimeout 42
    if ($null -ne $session.GraphHttpClient) { throw 'Context change retained the old transport.' }
    $handler = Set-OfflineClient
    Invoke-ProfileReads
    if ($session.GraphHttpClient.Timeout.TotalSeconds -ne 42) { throw 'New context timeout was not used.' }
    $token = 'offline-reconnected-token'
    Connect-MgGraph -AccessToken (ConvertTo-SecureString $token -AsPlainText -Force) -Environment $Environment -NoWelcome
    if ($null -ne $session.GraphHttpClient) { throw 'Reconnect retained the old transport.' }
    $handler = Set-OfflineClient
    Invoke-ProfileReads
    Disconnect-MgGraph | Out-Null
    foreach ($prefix in 'Mg', 'MgBeta') {
        try {
            $null = & "Get-${prefix}SchemaExtension" -SchemaExtensionId $id
            throw 'Expected NoGraphSession.'
        }
        catch {
            if ($_.FullyQualifiedErrorId -notlike 'NoGraphSession,*' -or $_.CategoryInfo.Category -ne 'AuthenticationError') { throw }
        }
    }
    $checks.Add('Both profiles honor request-context changes, reconnect tokens and disconnect')

    $dependencies = @([AppDomain]::CurrentDomain.GetAssemblies() | Where-Object {
        $_.GetName().Name -like 'Microsoft.Graph.Authentication*' -or $_.GetName().Name -like 'Microsoft.Kiota.*' -or
        $_.GetName().Name -in 'Microsoft.IO.RecyclableMemoryStream', 'Std.UriTemplate'
    })
    if (@($dependencies | Group-Object { $_.GetName().Name } | Where-Object Count -ne 1).Count) { throw 'Duplicate dependency identities.' }
    foreach ($dependency in $dependencies) {
        $name = $dependency.GetName().Name
        $context = [Runtime.Loader.AssemblyLoadContext]::GetLoadContext($dependency).Name
        $expected = if ($name -in 'Microsoft.Graph.Authentication', 'Microsoft.Graph.Authentication.Loader') { 'Default' } else { 'Microsoft.Graph.Authentication' }
        if ($context -cne $expected -or
            -not $dependency.Location.StartsWith("$($auth.ModuleBase)$([IO.Path]::DirectorySeparatorChar)", [StringComparison]::OrdinalIgnoreCase)) {
            throw "Dependency escaped Authentication ownership: $name"
        }
    }
    $checks.Add('Single Authentication-owned dependency closure; wrappers contain only their three owned DLLs')
    [pscustomobject]@{
        ImportOrder = $ImportOrder; Environment = $Environment; PowerShell = "$($PSVersionTable.PSVersion)"; Checks = @($checks)
        StableModel = $types['v1.0'].AssemblyQualifiedName; BetaModel = $types['beta'].AssemblyQualifiedName
        AuthenticationPath = $auth.ModuleBase; AuthenticationVersion = "$($auth.Version)"
        LiveGraphRequests = 0
    } | ConvertTo-Json -Depth 4
}
catch {
    Write-Error -Message $_.ScriptStackTrace -ErrorAction Continue
    throw
}
finally {
    if ($session) { $session.GraphHttpClient = $null }
    foreach ($client in $clients) { $client.Dispose() }
    $env:PSModulePath = $originalModulePath
}
