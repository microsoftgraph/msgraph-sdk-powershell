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
    [GraphRoute("PATCH", "/identityGovernance/entitlementManagement/settings")]
    [Cmdlet(VerbsData.Update, "MgBetaEntitlementManagementSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.EntitlementManagementSettings))]
    public class UpdateMgBetaEntitlementManagementSettingCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public int? DaysUntilExternalUserDeletedAfterBlocked { get; set; }

        [Parameter(Mandatory = false)]
        public string? ExternalUserLifecycleAction { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.EntitlementManagementSettings();

    if (this.IsParameterBound(nameof(DaysUntilExternalUserDeletedAfterBlocked)))
        body.DaysUntilExternalUserDeletedAfterBlocked = DaysUntilExternalUserDeletedAfterBlocked;

    if (this.IsParameterBound(nameof(ExternalUserLifecycleAction)))
        body.ExternalUserLifecycleAction = ExternalUserLifecycleAction;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.EntitlementManagementSettings? result;
            try
            {
                result = client.IdentityGovernance.EntitlementManagement.Settings.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, null);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
