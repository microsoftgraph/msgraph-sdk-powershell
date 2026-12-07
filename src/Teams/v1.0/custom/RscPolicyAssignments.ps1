# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

class TeamsRscPolicyAssignments {
    hidden static [string] $OwnedPrefix = 'ManagePermissionGrantsForOwnedResource.'
    hidden static [string[]] $EnabledStates = 'EnabledForAllApps', 'EnabledForPreApprovedAppsOnly', 'ManagedByMicrosoft'

    hidden [string] $Scope
    hidden [Nullable[bool]] $LegacyChatEnabled
    hidden [string] $PolicyState = 'DisabledForAllApps'
    hidden [hashtable] $PoliciesForScope = @{}
    hidden [string[]] $PreservedAssignments

    # The catalog is keyed by policy ID. Every assigned owned-resource policy needs an
    # explicit Chat, Team, or Other scope; only recognized policies need a State.
    # Other means positively unrelated, not an unrecognized service value.
    TeamsRscPolicyAssignments([string] $scope, [string[]] $assignments, [hashtable] $catalog, [Nullable[bool]] $legacyChatEnabled) {
        if ($scope -notin 'Chat', 'Team') {
            throw [ArgumentException]::new("Unsupported RSC scope '$scope'.")
        }
        if ($null -eq $assignments -or $null -eq $catalog) {
            throw [ArgumentException]::new('Both policy assignments and a scope catalog are required.')
        }
        $this.Scope = $scope
        $this.LegacyChatEnabled = $legacyChatEnabled
        $byId = [hashtable]::new($catalog, [StringComparer]::OrdinalIgnoreCase)
        $prefix = [TeamsRscPolicyAssignments]::OwnedPrefix
        foreach ($entry in $byId.GetEnumerator()) {
            if ($null -ne $entry.Value -and $entry.Value['Scope'] -eq $scope) {
                $this.PoliciesForScope[$prefix + $entry.Key] = $entry.Value['State']
            }
        }

        $scoped = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
        $preserved = [System.Collections.Generic.List[string]]::new()
        foreach ($assignment in $assignments) {
            if ([string]::IsNullOrWhiteSpace($assignment)) {
                throw [ArgumentException]::new('A policy assignment cannot be empty.')
            }
            if ($assignment.StartsWith($prefix, [StringComparison]::OrdinalIgnoreCase)) {
                $id = $assignment.Substring($prefix.Length)
                $policy = $byId[$id]
                if ($null -eq $policy -or $policy['Scope'] -notin 'Chat', 'Team', 'Other') {
                    throw [InvalidOperationException]::new("Cannot determine the scope of owned-resource policy '$id'.")
                }
                if ($this.PoliciesForScope.ContainsKey($assignment)) {
                    if ($scoped.Add($assignment)) {
                        $state = $this.PoliciesForScope[$assignment]
                        $this.PolicyState = if ($scoped.Count -eq 1 -and $state -in [TeamsRscPolicyAssignments]::EnabledStates) {
                            $state
                        } else {
                            'Custom'
                        }
                    }
                    continue
                }
            }
            $preserved.Add($assignment)
        }
        $this.PreservedAssignments = $preserved.ToArray()
    }

    [string] GetState() {
        if ($this.Scope -eq 'Chat') {
            if ($null -eq $this.LegacyChatEnabled) {
                throw [InvalidOperationException]::new('Cannot determine chat RSC while the legacy chat setting is unknown.')
            }
            if ($this.LegacyChatEnabled) {
                return 'EnabledForAllApps'
            }
        }
        return $this.PolicyState
    }

    [string[]] WithState([string] $state) {
        if ($this.Scope -eq 'Chat' -and $this.LegacyChatEnabled -ne $false) {
            throw [InvalidOperationException]::new('Cannot plan a policy-only chat update unless the legacy chat setting is confirmed off.')
        }
        if ($state -eq 'DisabledForAllApps') {
            return $this.PreservedAssignments.Clone()
        }
        if ($state -notin [TeamsRscPolicyAssignments]::EnabledStates) {
            throw [ArgumentException]::new("'$state' is not a writable RSC state.")
        }
        $candidates = @($this.PoliciesForScope.GetEnumerator() | Where-Object { $_.Value -eq $state })
        if ($candidates.Count -ne 1) {
            throw [InvalidOperationException]::new("Expected exactly one $($this.Scope) policy for '$state'; found $($candidates.Count).")
        }
        return $this.PreservedAssignments + $candidates[0].Key
    }
}
