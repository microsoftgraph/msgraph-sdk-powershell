#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.Governance
{
    [GraphRoute("PATCH", "/identityGovernance/entitlementManagement/accessPackageSuggestions/{accessPackageSuggestion-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaEntitlementManagementAccessPackageSuggestion", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.AccessPackageSuggestion))]
    public class UpdateMgBetaEntitlementManagementAccessPackageSuggestionCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string AccessPackageSuggestionId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.AccessPackageSuggestionReason[]? Reasons { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(AccessPackageSuggestionId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.AccessPackageSuggestion();


    if (this.IsParameterBound(nameof(Reasons)))
        body.Reasons = Reasons!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.AccessPackageSuggestion? result;
            try
            {
                result = client.IdentityGovernance.EntitlementManagement.AccessPackageSuggestions[AccessPackageSuggestionId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, AccessPackageSuggestionId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
