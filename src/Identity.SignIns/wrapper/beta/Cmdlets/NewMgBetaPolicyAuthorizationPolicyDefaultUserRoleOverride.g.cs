#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.SignIns
{
    [GraphRoute("POST", "/policies/authorizationPolicy/{authorizationPolicy-id}/defaultUserRoleOverrides")]
    [Cmdlet(VerbsCommon.New, "MgBetaPolicyAuthorizationPolicyDefaultUserRoleOverride", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.DefaultUserRoleOverride))]
    public class NewMgBetaPolicyAuthorizationPolicyDefaultUserRoleOverrideCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string AuthorizationPolicyId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public bool? IsDefault { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.UnifiedRolePermission[]? RolePermissions { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(AuthorizationPolicyId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.DefaultUserRoleOverride();

    if (this.IsParameterBound(nameof(IsDefault)))
        body.IsDefault = IsDefault;

    if (this.IsParameterBound(nameof(RolePermissions)))
        body.RolePermissions = RolePermissions!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.DefaultUserRoleOverride? result;
            try
            {
                result = client.Policies.AuthorizationPolicy[AuthorizationPolicyId].DefaultUserRoleOverrides.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, body);
                return;
            }

            WriteObject(result);
        }
    }
}
