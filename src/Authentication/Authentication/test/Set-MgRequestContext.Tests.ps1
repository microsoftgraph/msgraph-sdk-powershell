# ------------------------------------------------------------------------------
# Copyright (c) Microsoft Corporation. All Rights Reserved. Licensed under the MIT License. See License in the project root for license information.
# ------------------------------------------------------------------------------

Describe "Set-MgRequestContext" {
    BeforeAll {
        $ModuleName = "Microsoft.Graph.Authentication"
        $ModulePath = Join-Path $PSScriptRoot "..\artifacts\$ModuleName.psd1"
        Import-Module $ModulePath -Force -ErrorAction SilentlyContinue
        $OriginalMaxRetry = (Get-MgRequestContext).MaxRetry
    }
    AfterAll {
        Set-MgRequestContext -MaxRetry $OriginalMaxRetry -RetryUnprocessedMutationsOnly:$false | Out-Null
    }
    Context "When setting RetryUnprocessedMutationsOnly" {
        It 'Is off by default' {
            (Get-MgRequestContext).RetryUnprocessedMutationsOnly | Should -BeFalse
        }

        It 'Turns the setting on with the switch' {
            (Set-MgRequestContext -RetryUnprocessedMutationsOnly).RetryUnprocessedMutationsOnly | Should -BeTrue
            (Get-MgRequestContext).RetryUnprocessedMutationsOnly | Should -BeTrue
        }

        It 'Keeps the setting when only other parameters are set' {
            Set-MgRequestContext -RetryUnprocessedMutationsOnly | Out-Null
            Set-MgRequestContext -MaxRetry 2 | Out-Null
            (Get-MgRequestContext).RetryUnprocessedMutationsOnly | Should -BeTrue
        }

        It 'Turns the setting off with -RetryUnprocessedMutationsOnly:$false' {
            Set-MgRequestContext -RetryUnprocessedMutationsOnly | Out-Null
            (Set-MgRequestContext -RetryUnprocessedMutationsOnly:$false).RetryUnprocessedMutationsOnly | Should -BeFalse
            (Get-MgRequestContext).RetryUnprocessedMutationsOnly | Should -BeFalse
        }

        It 'Accepts the setting from the pipeline by property name' {
            [pscustomobject]@{ RetryUnprocessedMutationsOnly = $true } | Set-MgRequestContext | Out-Null
            (Get-MgRequestContext).RetryUnprocessedMutationsOnly | Should -BeTrue
            [pscustomobject]@{ RetryUnprocessedMutationsOnly = $false } | Set-MgRequestContext | Out-Null
            (Get-MgRequestContext).RetryUnprocessedMutationsOnly | Should -BeFalse
        }
    }
}
