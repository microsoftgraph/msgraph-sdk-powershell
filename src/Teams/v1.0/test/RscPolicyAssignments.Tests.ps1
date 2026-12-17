# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

Describe 'Teams RSC policy assignments' {
    BeforeAll {
        . (Join-Path $PSScriptRoot '..\custom\RscPolicyAssignments.ps1')

        $owned = 'ManagePermissionGrantsForOwnedResource.'
        $self = 'ManagePermissionGrantsForSelf.'
        # IDs are deliberately opaque: only the catalog determines scope and state.
        $catalog = @{
            'a' = @{ Scope = 'Chat'; State = 'EnabledForAllApps' }
            'b' = @{ Scope = 'Chat'; State = 'EnabledForPreApprovedAppsOnly' }
            'c' = @{ Scope = 'Team'; State = 'ManagedByMicrosoft' }
            'tenant-for-team' = @{ Scope = 'Chat' }
            'tenant-for-chat' = @{ Scope = 'Team' }
            'd' = @{ Scope = 'Other' }
        }
    }

    It 'disables <Scope> without changing the other scope or unrelated assignments' -ForEach @(
        @{ Scope = 'Chat'; Keep = 'c', 'tenant-for-chat'; Other = 'Team' }
        @{ Scope = 'Team'; Keep = 'A', 'tenant-for-team'; Other = 'Chat' }
    ) {
        [string[]]$assigned = "${self}a", "${owned}A", "${owned}tenant-for-team",
            "${owned}c", "${owned}tenant-for-chat", "${owned}d", "${self}a"
        $original = $assigned.Clone()
        $current = [TeamsRscPolicyAssignments]::new($Scope, $assigned, $catalog, $false)
        $current.GetState() | Should -Be 'Custom'

        $next = $current.WithState('DisabledForAllApps')
        $next | Should -BeExactly @("${self}a", "$owned$($Keep[0])", "$owned$($Keep[1])", "${owned}d", "${self}a")
        $assigned | Should -BeExactly $original
        [TeamsRscPolicyAssignments]::new($Scope, $next, $catalog, $false).GetState() | Should -Be 'DisabledForAllApps'
        [TeamsRscPolicyAssignments]::new($Other, $next, $catalog, $false).GetState() | Should -Be 'Custom'
    }

    It 'replaces a custom assignment with the resolved <State> policy for <Scope>' -ForEach @(
        @{ Scope = 'Chat'; State = 'EnabledForAllApps'; Id = 'a'; Old = 'tenant-for-team' }
        @{ Scope = 'Chat'; State = 'EnabledForPreApprovedAppsOnly'; Id = 'b'; Old = 'tenant-for-team' }
        @{ Scope = 'Team'; State = 'ManagedByMicrosoft'; Id = 'c'; Old = 'tenant-for-chat' }
    ) {
        $current = [TeamsRscPolicyAssignments]::new($Scope, @("$owned$Old", "${self}c"), $catalog, $false)
        $current.GetState() | Should -Be 'Custom'
        $next = $current.WithState($State)
        $next | Should -BeExactly @("${self}c", "$owned$Id")
        [TeamsRscPolicyAssignments]::new($Scope, $next, $catalog, $false).GetState() | Should -Be $State
    }

    It 'does not infer scope when an owned-resource policy has <Case>' -ForEach @(
        @{ Case = 'no catalog entry'; Metadata = $null }
        @{ Case = 'an unresolved scope'; Metadata = @{ Scope = 'unknownFutureValue' } }
    ) {
        $incomplete = $catalog.Clone()
        if ($null -ne $Metadata) { $incomplete['unknown-for-chat'] = $Metadata }
        { [TeamsRscPolicyAssignments]::new('Team', @("${owned}unknown-for-chat"), $incomplete, $false) } |
            Should -Throw '*scope*unknown-for-chat*'
    }

    It 'distinguishes an empty assignment list from a missing one' {
        { [TeamsRscPolicyAssignments]::new('Team', $null, $catalog, $null) } | Should -Throw '*assignments*'
        $empty = [TeamsRscPolicyAssignments]::new('Team', @(), $catalog, $null)
        $empty.GetState() | Should -Be 'DisabledForAllApps'
        $empty.WithState('DisabledForAllApps').Count | Should -Be 0
    }

    It 'does not treat an unknown legacy chat setting as disabled or prepare a chat write' {
        $chat = [TeamsRscPolicyAssignments]::new('Chat', @(), $catalog, $null)
        { $chat.GetState() } | Should -Throw '*legacy chat*'
        { $chat.WithState('DisabledForAllApps') } | Should -Throw '*legacy chat*'
    }

    It 'honors the legacy chat override without silently planning a policy-only chat update' {
        $assigned = @("${owned}c")
        $chat = [TeamsRscPolicyAssignments]::new('Chat', $assigned, $catalog, $true)
        $chat.GetState() | Should -Be 'EnabledForAllApps'
        { $chat.WithState('DisabledForAllApps') } | Should -Throw '*legacy chat*'
        $team = [TeamsRscPolicyAssignments]::new('Team', $assigned, $catalog, $true)
        $team.GetState() | Should -Be 'ManagedByMicrosoft'
        $team.WithState('DisabledForAllApps').Count | Should -Be 0
    }

    It 'requires exactly one target-scope policy for a requested enabled state' {
        $ambiguous = $catalog.Clone()
        $ambiguous['second'] = @{ Scope = 'Chat'; State = 'EnabledForAllApps' }
        $chat = [TeamsRscPolicyAssignments]::new('Chat', @(), $ambiguous, $false)
        { $chat.WithState('EnabledForAllApps') } | Should -Throw '*exactly one*'
        { $chat.WithState('ManagedByMicrosoft') } | Should -Throw '*exactly one*'
        { $chat.WithState('Custom') } | Should -Throw '*not a writable*'
    }
}
