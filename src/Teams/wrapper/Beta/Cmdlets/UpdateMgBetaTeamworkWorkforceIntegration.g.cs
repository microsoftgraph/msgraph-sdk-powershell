#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Teams.Client;
using Microsoft.Graph.PowerShell.Beta.Teams.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Teams
{
    [GraphRoute("PATCH", "/teamwork/workforceIntegrations/{workforceIntegration-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaTeamworkWorkforceIntegration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.WorkforceIntegration))]
    public class UpdateMgBetaTeamworkWorkforceIntegrationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string WorkforceIntegrationId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public int? ApiVersion { get; set; }

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsActive { get; set; }

        [Parameter(Mandatory = false)]
        public string? Url { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.IdentitySet? CreatedBy { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.EligibilityFilteringEnabledEntities? EligibilityFilteringEnabledEntities { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.WorkforceIntegrationEncryption? Encryption { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.WorkforceIntegrationSupportedEntities? SupportedEntities { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.WorkforceIntegrationSupportedEntities? Supports { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(WorkforceIntegrationId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.WorkforceIntegration();

    if (this.IsParameterBound(nameof(ApiVersion)))
        body.ApiVersion = ApiVersion;

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(IsActive)))
        body.IsActive = IsActive;

    if (this.IsParameterBound(nameof(Url)))
        body.Url = Url;

    if (this.IsParameterBound(nameof(CreatedBy)))
        body.CreatedBy = CreatedBy;

    if (this.IsParameterBound(nameof(EligibilityFilteringEnabledEntities)))
        body.EligibilityFilteringEnabledEntities = EligibilityFilteringEnabledEntities;

    if (this.IsParameterBound(nameof(Encryption)))
        body.Encryption = Encryption;

    if (this.IsParameterBound(nameof(SupportedEntities)))
        body.SupportedEntities = SupportedEntities;

    if (this.IsParameterBound(nameof(Supports)))
        body.Supports = Supports;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.WorkforceIntegration? result;
            try
            {
                result = client.Teamwork.WorkforceIntegrations[WorkforceIntegrationId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, WorkforceIntegrationId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
