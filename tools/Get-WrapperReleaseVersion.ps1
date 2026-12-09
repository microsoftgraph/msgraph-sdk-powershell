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
    $ModuleVersion, $Prerelease = $SourceBranch.Substring('refs/tags/v'.Length) -split '-', 2
}

[pscustomobject]@{
    ModuleVersion = $ModuleVersion
    Prerelease = $Prerelease
    PackageVersion = "$ModuleVersion-$Prerelease"
}
