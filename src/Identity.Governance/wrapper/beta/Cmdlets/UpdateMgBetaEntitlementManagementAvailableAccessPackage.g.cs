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
    [GraphRoute("PATCH", "/identityGovernance/entitlementManagement/availableAccessPackages/{availableAccessPackage-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaEntitlementManagementAvailableAccessPackage", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.AvailableAccessPackage))]
    public class UpdateMgBetaEntitlementManagementAvailableAccessPackageCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string AvailableAccessPackageId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Description { get; set; }

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(AvailableAccessPackageId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.AvailableAccessPackage();

    if (this.IsParameterBound(nameof(Description)))
        body.Description = Description;

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.AvailableAccessPackage? result;
            try
            {
                result = client.IdentityGovernance.EntitlementManagement.AvailableAccessPackages[AvailableAccessPackageId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, AvailableAccessPackageId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
