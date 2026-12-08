# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$SourceBranch,
    [ValidatePattern('^\d+\.\d+\.\d+$')][string]$ModuleVersion = '3.0.0',
    [ValidatePattern('^[A-Za-z0-9]+(?:-[A-Za-z0-9]+)*$')][string]$Prerelease = "alpha$env:BUILD_BUILDID"
)

$ErrorActionPreference = 'Stop'
if ($SourceBranch.StartsWith('refs/tags/', [StringComparison]::Ordinal)) {
    if ($SourceBranch -cnotmatch '^refs/tags/v(?<Version>3\.0\.0)-(?<Id>[A-Za-z0-9]+)-beta$') {
        throw "Unsupported v3 release tag '$SourceBranch'. Expected v3.0.0-<alphanumeric id>-beta."
    }
    $ModuleVersion = $Matches.Version
    $Prerelease = "$($Matches.Id)-beta"
}

[pscustomobject]@{
    ModuleVersion = $ModuleVersion
    Prerelease = $Prerelease
    PackageVersion = "$ModuleVersion-$Prerelease"
}
