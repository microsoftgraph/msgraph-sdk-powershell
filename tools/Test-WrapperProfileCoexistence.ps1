<#
.SYNOPSIS
Verifies stable and beta Users packages together, offline, in both import orders.

.DESCRIPTION
Requires PowerShell 7 and the adapted Authentication module on PSModulePath. Each import order
runs in a fresh process against version-folder package installations. A terminal HTTP handler
captures requests after Authentication's real pipeline; no Graph or OAuth requests are sent.
#>
[CmdletBinding(DefaultParameterSetName = 'Packages')]
param(
    [Parameter(Mandatory, ParameterSetName = 'Packages')][string]$StablePackagePath,
    [Parameter(Mandatory, ParameterSetName = 'Packages')][string]$BetaPackagePath,
    [Parameter(Mandatory, ParameterSetName = 'Installed')][string]$ModuleRoot,
    [Parameter(Mandatory, ParameterSetName = 'Installed')]
    [ValidateSet('StableFirst', 'BetaFirst')][string]$ImportOrder
)

$ErrorActionPreference = 'Stop'
if ($PSEdition -ne 'Core') { throw 'This gate requires PowerShell 7.' }

if ($PSCmdlet.ParameterSetName -eq 'Packages') {
    $staging = Join-Path ([IO.Path]::GetTempPath()) "wrapper-coexistence-$([guid]::NewGuid().ToString('N'))"
    New-Item -ItemType Directory -Path $staging | Out-Null
    try {
        foreach ($package in @(
            @{ Path = $StablePackagePath; Name = 'Microsoft.Graph.Wrapper.Users' },
            @{ Path = $BetaPackagePath; Name = 'Microsoft.Graph.Wrapper.Beta.Users' }
        )) {
            $destination = Join-Path $staging $package.Name
            [IO.Compression.ZipFile]::ExtractToDirectory((Resolve-Path $package.Path).Path, $destination)
            $manifest = Join-Path $destination "$($package.Name).psd1"
            $data = Import-PowerShellDataFile $manifest
            $assemblies = @(Get-ChildItem $destination -Filter '*.dll' -File | Sort-Object Name | ForEach-Object Name)
            $expected = @("$($package.Name).dll", "$($package.Name).Client.dll", 'Microsoft.Graph.Wrapper.Runtime.dll') | Sort-Object
            if (Compare-Object $expected $assemblies) { throw "Incorrect package assembly closure: $($package.Name)" }
            if ($data.RootModule -cne "$($package.Name).dll" -or $data.RequiredAssemblies.Count -gt 0) {
                throw "Incorrect manifest assembly identity: $($package.Name)"
            }
            if (@($data.RequiredModules | Where-Object ModuleName -eq 'Microsoft.Graph.Authentication').Count -ne 1) {
                throw "Missing Authentication dependency: $($package.Name)"
            }
            $versioned = Join-Path $destination $data.ModuleVersion
            New-Item -ItemType Directory -Path $versioned | Out-Null
            Get-ChildItem $destination -File | Move-Item -Destination $versioned
        }
        foreach ($order in 'StableFirst', 'BetaFirst') {
            & pwsh -NoLogo -NoProfile -NonInteractive -File $PSCommandPath -ModuleRoot $staging -ImportOrder $order
            if ($LASTEXITCODE -ne 0) { throw "Profile coexistence failed: $order" }
        }
    }
    finally { Remove-Item -LiteralPath $staging -Recurse -Force }
    return
}

if (Get-Module Microsoft.Graph.Authentication) { throw 'Run each import order in a fresh process.' }
$env:PSModulePath = $ModuleRoot + [IO.Path]::PathSeparator + $env:PSModulePath
$names = @('Microsoft.Graph.Wrapper.Users', 'Microsoft.Graph.Wrapper.Beta.Users')
if ($ImportOrder -eq 'BetaFirst') { [array]::Reverse($names) }
$modules = @{}
foreach ($name in $names) {
    $manifests = @(Get-ChildItem (Join-Path $ModuleRoot $name) -Recurse -Filter "$name.psd1" -File)
    if ($manifests.Count -ne 1) { throw "Expected one installed manifest: $name" }
    $manifest = $manifests[0]
    $data = Import-PowerShellDataFile $manifest.FullName
    $modules[$name] = Import-Module -FullyQualifiedName @{
        ModuleName = $name; RequiredVersion = $data.ModuleVersion; Guid = $data.GUID
    } -PassThru
}
$stable = $modules['Microsoft.Graph.Wrapper.Users']
$beta = $modules['Microsoft.Graph.Wrapper.Beta.Users']
if ($stable.Guid -eq $beta.Guid) { throw 'Profile manifest GUIDs must differ.' }
$runtimes = @()
foreach ($profile in 'v1.0', 'beta') {
    $prefix = if ($profile -eq 'beta') { 'MgBeta' } else { 'Mg' }
    $module = if ($profile -eq 'beta') { $beta } else { $stable }
    foreach ($verb in 'Get', 'New', 'Update', 'Remove') {
        $command = Get-Command "$verb-${prefix}User"
        if ($command.ModuleName -cne $module.Name) { throw "Command was shadowed: $($command.Name)" }
    }
    foreach ($command in $module.ExportedCmdlets.Values) {
        if ($command.Noun -notlike "$prefix*" -or ($profile -eq 'v1.0' -and $command.Noun -like 'MgBeta*')) {
            throw "Incorrect command prefix: $($command.Name)"
        }
        if ($command.ImplementingType.Assembly.GetName().Name -cne $module.Name) {
            throw "Incorrect wrapper assembly: $($command.Name)"
        }
    }
    $runtimes += $module.ExportedCmdlets["New-${prefix}User"].ImplementingType.BaseType.Assembly
}
if (-not [object]::ReferenceEquals($runtimes[0], $runtimes[1])) { throw 'Profiles must share the runtime assembly.' }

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
        public string Method, Uri, Body, Authorization;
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
            var profile = request.RequestUri.AbsolutePath.StartsWith("/beta/") ? "beta" : "v1.0";
            var entity = "{\"@odata.type\":\"#microsoft.graph.user\",\"id\":\"" + profile + "-proof\",\"displayName\":\"offline\"}";
            var list = request.Method == HttpMethod.Get && request.RequestUri.AbsolutePath.EndsWith("/users");
            return new HttpResponseMessage(request.Method == HttpMethod.Post ? HttpStatusCode.Created : HttpStatusCode.OK) {
                Content = new StringContent(list ? "{\"value\":[" + entity + "]}" : entity, Encoding.UTF8, "application/json")
            };
        }
    }
}
'@

$null = Get-MgContext
$core = @([AppDomain]::CurrentDomain.GetAssemblies() | Where-Object { $_.GetName().Name -eq 'Microsoft.Graph.Authentication.Core' })
if ($core.Count -ne 1) { throw 'Expected a single Authentication.Core assembly.' }
$session = $core[0].GetType('Microsoft.Graph.PowerShell.Authentication.GraphSession', $true).GetProperty('Instance').GetValue($null)
$factory = $core[0].GetType('Microsoft.Graph.PowerShell.Authentication.Core.Http.GraphHttpClientFactory', $true)
. (Join-Path $PSScriptRoot '..\src\Authentication\Authentication\test\TypeHelpers.ps1')
Set-MgTestDataStore
$token = 'offline-coexistence-token'
$clients = [Collections.Generic.List[Net.Http.HttpClient]]::new()
$id = 'offline-user'
$requestCount = 0

function Set-OfflineClient {
    $handler = [WrapperCoexistenceTest.TerminalHandler]::new()
    $client = $factory.GetMethod('Create').Invoke($null, @(
        $session.AuthContext, $session.RequestContext, [Net.Http.DelegatingHandler[]]@($handler), $null, $false
    ))
    $clients.Add($client)
    $session.GraphHttpClient = $client
    return $handler
}

function Assert-TypedUser($Result, [string]$Profile) {
    $namespace = if ($Profile -eq 'beta') { 'Microsoft.Graph.PowerShell.Beta.Users.Client.Models' } else { 'Microsoft.Graph.PowerShell.Users.Client.Models' }
    $assembly = if ($Profile -eq 'beta') { 'Microsoft.Graph.Wrapper.Beta.Users.Client' } else { 'Microsoft.Graph.Wrapper.Users.Client' }
    if ($Result.Id -cne "$Profile-proof" -or $Result.GetType().FullName -cne "$namespace.User" -or
        $Result.GetType().Assembly.GetName().Name -cne $assembly) {
        throw "Incorrect profile model identity: $Profile"
    }
}

try {
    foreach ($stage in 'Connect', 'RequestContext', 'Reconnect') {
        if ($stage -eq 'RequestContext') {
            Set-MgRequestContext -ClientTimeout 42
        }
        else {
            if ($stage -eq 'Reconnect') { Disconnect-MgGraph | Out-Null }
            $environment = if ($stage -eq 'Reconnect') { 'USGov' } else { 'Global' }
            Connect-MgGraph -AccessToken (ConvertTo-SecureString $token -AsPlainText -Force) -Environment $environment -NoWelcome
        }
        $handler = Set-OfflineClient
        $endpoint = (Get-MgEnvironment -Name (Get-MgContext).Environment).GraphEndpoint.TrimEnd('/')
        # Alternate profiles repeatedly so a mutable global root or dispatcher name is observable.
        foreach ($profile in 'v1.0', 'beta', 'v1.0', 'beta') {
            $prefix = if ($profile -eq 'beta') { 'MgBeta' } else { 'Mg' }
            foreach ($shape in 'List', 'Get', 'New', 'Update', 'Remove') {
                $verb = if ($shape -eq 'List') { 'Get' } else { $shape }
                $arguments = @{ ErrorAction = 'Stop' }
                if ($shape -eq 'List') { $arguments.Top = 1 }
                elseif ($shape -ne 'New') { $arguments.UserId = $id }
                if ($shape -in 'New', 'Update') { $arguments.DisplayName = "$profile body" }
                if ($shape -in 'New', 'Update', 'Remove') { $arguments.Confirm = $false }
                $before = $handler.Requests.Count
                $result = & "$verb-${prefix}User" @arguments
                if ($handler.Requests.Count -ne $before + 1) { throw "Unexpected request count: $profile/$shape/$stage" }
                $request = $handler.Requests[$before]
                $method = switch ($shape) { List { 'GET' } Get { 'GET' } New { 'POST' } Update { 'PATCH' } Remove { 'DELETE' } }
                $uri = "$endpoint/$profile/users"
                if ($shape -notin 'List', 'New') { $uri += "/$id" }
                if ($shape -eq 'List') { $uri += '?%24top=1' }
                if ($request.Method -cne $method -or $request.Uri -cne $uri -or $request.Authorization -cne "Bearer $token") {
                    throw "Incorrect authenticated profile request: $($request | ConvertTo-Json -Compress)"
                }
                if ($shape -in 'List', 'Get', 'New') { Assert-TypedUser $result $profile }
                elseif ($null -ne $result) { throw 'A 204 mutation must produce no output.' }
                if ($shape -in 'New', 'Update' -and ($request.Body | ConvertFrom-Json).displayName -cne "$profile body") {
                    throw "Incorrect profile request serialization: $profile/$shape"
                }
            }
        }
        $requestCount += $handler.Requests.Count
    }
    $clientNames = @([AppDomain]::CurrentDomain.GetAssemblies() | Where-Object {
        $_.GetName().Name -in 'Microsoft.Graph.Wrapper.Users.Client', 'Microsoft.Graph.Wrapper.Beta.Users.Client'
    })
    if ($clientNames.Count -ne 2) { throw 'Expected exactly two profile-specific client assemblies.' }
    Disconnect-MgGraph | Out-Null
    foreach ($command in 'Get-MgUser', 'Get-MgBetaUser') {
        $caught = $null
        try { & $command -UserId $id -ErrorAction Stop | Out-Null }
        catch { $caught = $_ }
        if (-not $caught -or $caught.FullyQualifiedErrorId -notlike '*NoGraphSession*') {
            throw "Disconnected session contract failed: $command"
        }
    }
    [pscustomobject]@{ ImportOrder = $ImportOrder; Requests = $requestCount; Profiles = 2; LifecycleStages = 3; Status = 'PASS' } |
        ConvertTo-Json -Compress
}
finally {
    if (Get-MgContext) { Disconnect-MgGraph | Out-Null }
    foreach ($client in $clients) { $client.Dispose() }
}
