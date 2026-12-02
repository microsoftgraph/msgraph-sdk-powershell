#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Users.Client;
using Microsoft.Graph.PowerShell.Beta.Users.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Users
{
    [GraphRoute("PATCH", "/users/{user-id}/insights/used/{usedInsight-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaUserInsightUsed", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Users.Client.Models.UsedInsight))]
    public class UpdateMgBetaUserInsightUsedCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string UsedInsightId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Users.Client.Models.UsageDetails? LastUsed { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(UsedInsightId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Users.Client.Models.UsedInsight();


    if (this.IsParameterBound(nameof(LastUsed)))
        body.LastUsed = LastUsed;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Users.Client.Models.UsedInsight? result;
            try
            {
                result = client.Users[UserId].Insights.Used[UsedInsightId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, UsedInsightId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
