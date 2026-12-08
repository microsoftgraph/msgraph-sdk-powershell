#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement
{
    [GraphRoute("PATCH", "/directory/tenantGovernance/settings")]
    [Cmdlet(VerbsData.Update, "MgBetaDirectoryTenantGovernanceSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.TenantGovernanceSetting))]
    public class UpdateMgBetaDirectoryTenantGovernanceSettingCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public bool? CanReceiveInvitations { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsRelatedTenantsEnabled { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.TenantGovernanceSetting();

    if (this.IsParameterBound(nameof(CanReceiveInvitations)))
        body.CanReceiveInvitations = CanReceiveInvitations;

    if (this.IsParameterBound(nameof(IsRelatedTenantsEnabled)))
        body.IsRelatedTenantsEnabled = IsRelatedTenantsEnabled;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.TenantGovernanceSetting? result;
            try
            {
                result = client.Directory.TenantGovernance.Settings.PatchAsync(body, requestConfiguration =>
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
