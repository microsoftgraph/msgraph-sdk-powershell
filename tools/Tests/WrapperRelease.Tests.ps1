# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.
BeforeAll {
    $tools = Split-Path $PSScriptRoot -Parent
    $repo = Split-Path $tools -Parent
    $versionScript = Join-Path $tools 'Get-WrapperReleaseVersion.ps1'
}

Describe 'V3 release versions' {
    It 'uses the complete tag rather than manual version inputs (<Id>)' -TestCases @(
        @{ Id = 'a1B2c3' }
        @{ Id = '12345' }
    ) {
        param($Id)
        $release = & $versionScript -SourceBranch "refs/tags/v3.0.0-beta-$Id" `
            -ModuleVersion '9.9.9' -Prerelease 'alpha999'
        $release.ModuleVersion | Should -BeExactly '3.0.0'
        $release.Prerelease | Should -BeExactly "beta-$Id"
        $release.PackageVersion | Should -BeExactly "3.0.0-beta-$Id"
        $manifest = Join-Path $TestDrive "$Id.psd1"
        New-ModuleManifest -Path $manifest -ModuleVersion $release.ModuleVersion -Prerelease $release.Prerelease
        $data = Import-PowerShellDataFile $manifest
        $data.ModuleVersion | Should -Be '3.0.0'
        $data.PrivateData.PSData.Prerelease | Should -BeExactly "beta-$Id"
        { Test-ModuleManifest $manifest -ErrorAction Stop } | Should -Not -Throw
    }

    It 'derives the numeric version from the tag rather than hard-coding 3.0.0' {
        $release = & $versionScript -SourceBranch 'refs/tags/v3.1.0-beta-a1b2'
        $release.ModuleVersion | Should -BeExactly '3.1.0'
        $release.Prerelease | Should -BeExactly 'beta-a1b2'
        $release.PackageVersion | Should -BeExactly '3.1.0-beta-a1b2'
    }

    It 'preserves manual branch build versions' {
        $release = & $versionScript -SourceBranch 'refs/heads/powershell-v3' `
            -ModuleVersion '3.0.1' -Prerelease 'alpha123'
        $release.PackageVersion | Should -BeExactly '3.0.1-alpha123'
    }
}

Describe 'Wrapper automatic module selection' {
    BeforeAll {
        $ast = [System.Management.Automation.Language.Parser]::ParseFile(
            (Join-Path $tools 'Build-WrapperModule.ps1'), [ref]$null, [ref]$null)
        $selection = $ast.EndBlock.Statements | Where-Object {
            $_ -is [System.Management.Automation.Language.IfStatementAst] -and
            $_.Clauses[0].Item1.Extent.Text -eq '-not $Module -or $Module.Count -eq 0'
        }
        $selection | Should -Not -BeNullOrEmpty
        $selectModules = [scriptblock]::Create($selection.Extent.Text)
        $SpecRoot = Join-Path $TestDrive 'specs'
        foreach ($profile in 'v1.0', 'beta') {
            $specDir = New-Item (Join-Path $SpecRoot $profile) -ItemType Directory -Force
            foreach ($name in 'Files', 'Sites') {
                Set-Content (Join-Path $specDir "$name.yml") ''
            }
        }
        $ModuleMappingConfigPath = Join-Path $TestDrive 'modules.json'
        Set-Content $ModuleMappingConfigPath '{"Files":{},"Sites":{}}'
    }

    It 'selects the intended modules for <Profile> with explicit=<Explicit>' -TestCases @(
        @{ Profile = 'beta'; Explicit = $false; Expected = @('Sites'); Warns = $true }
        @{ Profile = 'v1.0'; Explicit = $false; Expected = @('Files', 'Sites'); Warns = $false }
        @{ Profile = 'beta'; Explicit = $true; Expected = @('Files'); Warns = $false }
        @{ Profile = 'v1.0'; Explicit = $true; Expected = @('Files'); Warns = $false }
    ) {
        param($Profile, $Explicit, $Expected, $Warns)
        $ApiVersion = $Profile
        [string[]]$Module = if ($Explicit) { @('Files') } else { @() }
        $warnings = @(. $selectModules 3>&1)
        @($Module).Count | Should -Be $Expected.Count
        for ($i = 0; $i -lt $Expected.Count; $i++) {
            $Module[$i] | Should -BeExactly $Expected[$i]
        }
        if ($Warns) {
            $warnings.Count | Should -Be 1
            "$($warnings[0])" | Should -BeLike '*Temporarily skipping Files*'
        }
        else {
            $warnings.Count | Should -Be 0
        }
    }
}

Describe 'Authentication release version overrides' {
    BeforeAll {
        $fixture = Join-Path $TestDrive 'auth-build'
        $fixtureTools = New-Item (Join-Path $fixture 'tools') -ItemType Directory -Force
        $config = New-Item (Join-Path $fixture 'config') -ItemType Directory -Force
        $null = New-Item (Join-Path $fixture 'src\Authentication\Authentication') -ItemType Directory -Force
        Copy-Item (Join-Path $tools 'GenerateAuthenticationModule.ps1') $fixtureTools
        Set-Content (Join-Path $config 'ModuleMetadata.json') @'
{"versions":{"authentication":{"version":"2.41.2","prerelease":""}}}
'@
        Set-Content (Join-Path $fixtureTools 'CSProjHelper.ps1') 'function Set-CSProjValues {}'
        foreach ($scriptName in 'PackModule.ps1', 'PublishModule.ps1', 'TestModule.ps1') {
            Set-Content (Join-Path $fixtureTools $scriptName) ''
        }
        Set-Content (Join-Path $fixture 'src\Authentication\Authentication\run-module.ps1') ''
        Set-Content (Join-Path $fixtureTools 'BuildModule.ps1') @'
param($ModuleFullName, $ModuleSrc, $EnableSigning, $Version, $Prerelease, $ModuleMetadata)
[pscustomobject]@{ Version = $Version; Prerelease = $Prerelease }
'@
        $authScript = Join-Path $fixtureTools 'GenerateAuthenticationModule.ps1'
    }

    It 'stamps the release without changing the v2 metadata file' {
        $metadataPath = Join-Path $fixture 'config\ModuleMetadata.json'
        $before = Get-Content $metadataPath -Raw
        $result = & $authScript -Build -ModuleVersion '3.0.0' -Prerelease 'beta-a1b2'
        $result.Version | Should -BeExactly '3.0.0'
        $result.Prerelease | Should -BeExactly 'beta-a1b2'
        Get-Content $metadataPath -Raw | Should -BeExactly $before
    }

    It 'retains the existing metadata when no override is supplied' {
        $result = & $authScript -Build
        $result.Version | Should -BeExactly '2.41.2'
        $result.Prerelease | Should -BeNullOrEmpty
    }
}

Describe 'Authentication manifest and package stamping' {
    BeforeAll {
        $modulePath = Join-Path $TestDrive 'stamp-auth'
        $null = New-Item $modulePath -ItemType Directory
        $name = 'Microsoft.Graph.Authentication'
        Set-Content (Join-Path $modulePath 'build-module.ps1') ''
        Set-Content (Join-Path $modulePath "$name.csproj") '<Project><PropertyGroup><Version>2.41.2</Version></PropertyGroup></Project>'
        Set-Content (Join-Path $modulePath "$name.nuspec") "<package><metadata><id>$name</id><version>2.41.2</version></metadata></package>"
        New-ModuleManifest -Path (Join-Path $modulePath "$name.psd1") -ModuleVersion 2.41.2
        Mock Find-Module { [pscustomobject]@{ AdditionalMetadata = @{ GUID = '8a11e1b5-95b3-4dbf-b0ba-6d58b0f6f6a4' } } }
    }

    It 'keeps the hyphenated prerelease in the loadable manifest and nuspec' {
        & (Join-Path $tools 'BuildModule.ps1') -ModuleSrc $modulePath -ModuleFullName $name `
            -Version 3.0.0 -Prerelease beta-a1b2 -ModuleMetadata @{
                iconUri = 'https://example.com/icon.png'
                releaseNotes = 'Release fixture'
            }
        $manifestPath = Join-Path $modulePath "$name.psd1"
        $manifest = Import-PowerShellDataFile $manifestPath
        $manifest.ModuleVersion | Should -Be '3.0.0'
        $manifest.PrivateData.PSData.Prerelease | Should -BeExactly 'beta-a1b2'
        { Test-ModuleManifest $manifestPath -ErrorAction Stop } | Should -Not -Throw
        $nuspec = [xml](Get-Content (Join-Path $modulePath "$name.nuspec") -Raw)
        $nuspec.package.metadata.version | Should -BeExactly '3.0.0-beta-a1b2'
    }
}

Describe 'Authentication pack exit codes' {
    It 'does not shadow the native pack exit code (<ExitCode>)' -TestCases @(
        @{ ExitCode = 0 }
        @{ ExitCode = 1 }
    ) {
        param($ExitCode)
        $modulePath = Join-Path $TestDrive "pack-$ExitCode"
        $bin = New-Item (Join-Path $modulePath 'bin') -ItemType Directory -Force
        Set-Content (Join-Path $bin 'Microsoft.Graph.Authentication.3.0.0-beta-test.nupkg') 'fixture'
        Set-Content (Join-Path $modulePath 'pack-module.ps1') @"
& (Get-Process -Id `$PID).Path -NoProfile -NonInteractive -Command 'exit $ExitCode'
if (`$LASTEXITCODE -ne 0) { throw 'Native pack failed.' }
"@
        $pack = {
            & (Join-Path $tools 'PackModule.ps1') -Module Authentication `
                -ModuleFullName Microsoft.Graph.Authentication -ModuleSrc $modulePath `
                -ArtifactsLocation (Join-Path $TestDrive "artifacts-$ExitCode")
        }
        if ($ExitCode -eq 0) {
            & $pack | Out-Null
            Join-Path $TestDrive "artifacts-$ExitCode\Authentication\Microsoft.Graph.Authentication.3.0.0-beta-test.nupkg" |
                Should -Exist
        }
        else {
            $pack | Should -Throw '*Native pack failed*'
        }
    }
}

Describe 'Wrapper release keeps the v3 build' {
    It 'generates and packs both profiles using the wrapper build script' {
        $lines = @(Get-Content (Join-Path $repo '.azure-pipelines\wrapper-release.yml'))
        $stepIndex = [Array]::IndexOf($lines, '          displayName: Build and pack wrapper modules')
        $stepIndex | Should -BeGreaterThan -1
        $scriptStart = $stepIndex + 1
        while ($scriptStart -lt $lines.Count -and $lines[$scriptStart] -ne '            script: |') {
            $scriptStart++
        }
        $scriptStart | Should -BeLessThan $lines.Count
        $scriptLines = [Collections.Generic.List[string]]::new()
        for ($i = $scriptStart + 1; $i -lt $lines.Count; $i++) {
            if ($lines[$i] -match '^\s{0,12}\S') { break }
            $scriptLines.Add(($lines[$i] -replace '^              ', ''))
        }
        $fixture = Join-Path $TestDrive 'wrapper-pipeline'
        $fixtureTools = New-Item (Join-Path $fixture 'tools') -ItemType Directory -Force
        $auth = New-Item (Join-Path $fixture 'src\Authentication\Authentication\artifacts') -ItemType Directory -Force
        Set-Content (Join-Path $auth 'Microsoft.Graph.Authentication.psd1') '@{}'
        Set-Content (Join-Path $fixtureTools 'Build-WrapperModule.ps1') @'
param($Configuration, $ArtifactsLocation, $ModuleVersion, $Prerelease, $ApiVersion, [switch]$Pack)
$global:LASTEXITCODE = 0
[pscustomobject]@{
    ApiVersion = $ApiVersion
    Version = "$ModuleVersion-$Prerelease"
    Configuration = $Configuration
    Pack = $Pack.IsPresent
    SkipKiota = $args -contains '-SkipKiota'
}
'@
        $buildScript = ($scriptLines -join "`n").
            Replace('$(Build.SourcesDirectory)', $fixture).
            Replace('$(Agent.TempDirectory)', $fixture).
            Replace('$(Build.ArtifactStagingDirectory)', (Join-Path $fixture 'artifacts')).
            Replace('$(WrapperConfiguration)', 'Release').
            Replace('$(WrapperModuleVersion)', '3.0.0').
            Replace('$(WrapperPrerelease)', 'beta-a1b2')
        $originalModulePath = $env:PSModulePath
        try {
            $builds = @(& ([scriptblock]::Create($buildScript)))
            $builds.Count | Should -Be 2
            $builds.ApiVersion | Should -Be @('v1.0', 'beta')
            foreach ($build in $builds) {
                $build.Version | Should -BeExactly '3.0.0-beta-a1b2'
                $build.Configuration | Should -BeExactly 'Release'
                $build.Pack | Should -BeTrue
                $build.SkipKiota | Should -BeFalse
            }
        }
        finally {
            $env:PSModulePath = $originalModulePath
        }
    }
}

Describe 'V3 reuses the v2 PSResource ACR deployment' {
    BeforeAll {
        $template = Join-Path $repo '.azure-pipelines\common-templates\publish-psresources-acr.yml'
        $lines = @(Get-Content $template)
        $start = [Array]::IndexOf($lines, '      Inline: |') + 1
        if ($start -eq 0) { throw 'Publisher inline script not found.' }
        $publisherText = ($lines[$start..($lines.Count - 1)] -replace '^        ', '') -join "`n"
        function Get-AzContainerRegistryTag { param($RegistryName, $RepositoryName, $Name) }
        function Get-PSResourceRepository { param($Name) }
        function Register-PSResourceRepository { param($Name, $Uri) }
        function Publish-PSResource { param($NupkgPath, $Repository, $ModulePrefix) }
        function New-TestPackage([string]$Id) {
            $path = Join-Path $drop "$Id.3.0.0-beta-a1b2.nupkg"
            $archive = [IO.Compression.ZipFile]::Open($path, [IO.Compression.ZipArchiveMode]::Create)
            try {
                $writer = [IO.StreamWriter]::new($archive.CreateEntry("$Id.nuspec").Open())
                try {
                    $writer.Write("<package><metadata><id>$Id</id><version>3.0.0-beta-a1b2</version></metadata></package>")
                }
                finally { $writer.Dispose() }
            }
            finally { $archive.Dispose() }
        }
    }

    BeforeEach {
        $working = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        $drop = New-Item (Join-Path $working 'drop') -ItemType Directory -Force
        $publisher = [scriptblock]::Create($publisherText.
            Replace('$(System.DefaultWorkingDirectory)', $working).
            Replace('${{ parameters.RegistryName }}', 'testregistry').
            Replace('${{ parameters.Registry }}', 'testregistry.azurecr.io'))
        $published = [Collections.Generic.List[string]]::new()
        $existing = [Collections.Generic.HashSet[string]]::new()
        Mock Get-Module { [pscustomobject]@{ Version = [version]'1.2.1' } }
        Mock Import-Module {}
        Mock Get-PSResourceRepository {}
        Mock Register-PSResourceRepository {}
        Mock Start-Sleep {}
        Mock Get-AzContainerRegistryTag {
            if ($existing.Contains($RepositoryName)) { [pscustomobject]@{ Name = $Name } }
        }
        Mock Publish-PSResource {
            $id = [IO.Path]::GetFileName($NupkgPath).Replace('.3.0.0-beta-a1b2.nupkg', '')
            $published.Add($id)
            $null = $existing.Add("$ModulePrefix/$($id.ToLowerInvariant())")
        }
    }

    It 'publishes Authentication before both public profiles and retries idempotently' {
        New-TestPackage 'Microsoft.Graph.Beta.Mail'
        New-TestPackage 'Microsoft.Graph.Mail'
        New-TestPackage 'Microsoft.Graph.Authentication'
        & $publisher
        $published[0] | Should -BeExactly 'Microsoft.Graph.Authentication'
        $published.Count | Should -Be 3
        $published | Should -Contain 'Microsoft.Graph.Mail'
        $published | Should -Contain 'Microsoft.Graph.Beta.Mail'
        & $publisher
        $published.Count | Should -Be 3
        Should -Invoke Publish-PSResource -Times 3 -Exactly -ParameterFilter {
            $Repository -eq 'testregistry' -and $ModulePrefix -eq 'public/psresource'
        }
    }

    It 'fails rather than reporting success for an empty artifact' {
        { & $publisher } | Should -Throw '*No Microsoft Graph PowerShell packages*'
        Should -Invoke Publish-PSResource -Times 0
    }

    It 'fails if the published version cannot be verified in ACR' {
        New-TestPackage 'Microsoft.Graph.Authentication'
        Mock Get-AzContainerRegistryTag {}
        { & $publisher } | Should -Throw "*couldn't be found*"
        Should -Invoke Publish-PSResource -Times 1 -Exactly
    }
}
