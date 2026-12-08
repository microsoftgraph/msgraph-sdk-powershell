#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.People.Client;
using Microsoft.Graph.PowerShell.Beta.People.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.People
{
    [GraphRoute("PATCH", "/users/{user-id}/analytics/activityStatistics/{activityStatistics-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaUserActivityStatistics", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.People.Client.Models.ActivityStatistics))]
    public class UpdateMgBetaUserActivityStatisticsCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ActivityStatisticsId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public global::System.TimeSpan? Duration { get; set; }

        [Parameter(Mandatory = false)]
        public global::Microsoft.Kiota.Abstractions.Date? EndDate { get; set; }

        [Parameter(Mandatory = false)]
        public global::Microsoft.Kiota.Abstractions.Date? StartDate { get; set; }

        [Parameter(Mandatory = false)]
        public string? TimeZoneUsed { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.People.Client.Models.AnalyticsActivityType? Activity { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ActivityStatisticsId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.People.Client.Models.ActivityStatistics();

    if (this.IsParameterBound(nameof(Duration)))
        body.Duration = Duration;

    if (this.IsParameterBound(nameof(EndDate)))
        body.EndDate = EndDate;

    if (this.IsParameterBound(nameof(StartDate)))
        body.StartDate = StartDate;

    if (this.IsParameterBound(nameof(TimeZoneUsed)))
        body.TimeZoneUsed = TimeZoneUsed;

    if (this.IsParameterBound(nameof(Activity)))
        body.Activity = Activity;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.People.Client.Models.ActivityStatistics? result;
            try
            {
                result = client.Users[UserId].Analytics.ActivityStatistics[ActivityStatisticsId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ActivityStatisticsId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
