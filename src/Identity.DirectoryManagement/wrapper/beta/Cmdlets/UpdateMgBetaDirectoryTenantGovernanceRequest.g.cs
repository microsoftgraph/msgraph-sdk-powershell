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
    [GraphRoute("PATCH", "/directory/tenantGovernance/governanceRequests/{governanceRequest-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaDirectoryTenantGovernanceRequest", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.GovernanceRequest))]
    public class UpdateMgBetaDirectoryTenantGovernanceRequestCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GovernanceRequestId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? ExpirationDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? GovernedTenantId { get; set; }

        [Parameter(Mandatory = false)]
        public string? GovernedTenantName { get; set; }

        [Parameter(Mandatory = false)]
        public string? GoverningTenantId { get; set; }

        [Parameter(Mandatory = false)]
        public string? GoverningTenantName { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? RequestDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.RelationshipPolicy? PolicySnapshot { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.RequestStatus? Status { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(GovernanceRequestId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.GovernanceRequest();

    if (this.IsParameterBound(nameof(ExpirationDateTime)))
        body.ExpirationDateTime = ExpirationDateTime;

    if (this.IsParameterBound(nameof(GovernedTenantId)))
        body.GovernedTenantId = GovernedTenantId;

    if (this.IsParameterBound(nameof(GovernedTenantName)))
        body.GovernedTenantName = GovernedTenantName;

    if (this.IsParameterBound(nameof(GoverningTenantId)))
        body.GoverningTenantId = GoverningTenantId;

    if (this.IsParameterBound(nameof(GoverningTenantName)))
        body.GoverningTenantName = GoverningTenantName;

    if (this.IsParameterBound(nameof(RequestDateTime)))
        body.RequestDateTime = RequestDateTime;

    if (this.IsParameterBound(nameof(PolicySnapshot)))
        body.PolicySnapshot = PolicySnapshot;

    if (this.IsParameterBound(nameof(Status)))
        body.Status = Status;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.GovernanceRequest? result;
            try
            {
                result = client.Directory.TenantGovernance.GovernanceRequests[GovernanceRequestId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, GovernanceRequestId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
