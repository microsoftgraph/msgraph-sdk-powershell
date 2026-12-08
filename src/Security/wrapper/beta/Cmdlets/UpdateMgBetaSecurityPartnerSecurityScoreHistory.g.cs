#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Security.Client;
using Microsoft.Graph.PowerShell.Beta.Security.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Security
{
    [GraphRoute("PATCH", "/security/partner/securityScore/history/{securityScoreHistory-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaSecurityPartnerSecurityScoreHistory", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Partner.Security.SecurityScoreHistory))]
    public class UpdateMgBetaSecurityPartnerSecurityScoreHistoryCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string SecurityScoreHistoryId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public long? CompliantRequirementsCount { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? CreatedDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public float? Score { get; set; }

        [Parameter(Mandatory = false)]
        public long? TotalRequirementsCount { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(SecurityScoreHistoryId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Partner.Security.SecurityScoreHistory();

    if (this.IsParameterBound(nameof(CompliantRequirementsCount)))
        body.CompliantRequirementsCount = CompliantRequirementsCount;

    if (this.IsParameterBound(nameof(CreatedDateTime)))
        body.CreatedDateTime = CreatedDateTime;

    if (this.IsParameterBound(nameof(Score)))
        body.Score = Score;

    if (this.IsParameterBound(nameof(TotalRequirementsCount)))
        body.TotalRequirementsCount = TotalRequirementsCount;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Partner.Security.SecurityScoreHistory? result;
            try
            {
                result = client.Security.Partner.SecurityScore.History[SecurityScoreHistoryId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, SecurityScoreHistoryId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
