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
    [GraphRoute("PUT", "/users/{user-id}/settings/workHoursAndLocations/occurrences/{workPlanOccurrence-id}")]
    [Cmdlet(VerbsCommon.Set, "MgBetaUserSettingWorkHourAndLocationOccurrence", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Users.Client.Models.WorkPlanOccurrence))]
    public class SetMgBetaUserSettingWorkHourAndLocationOccurrenceCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string WorkPlanOccurrenceId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? PlaceId { get; set; }

        [Parameter(Mandatory = false)]
        public string? RecurrenceId { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Users.Client.Models.DateTimeTimeZone? End { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Users.Client.Models.DateTimeTimeZone? Start { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Users.Client.Models.TimeOffDetails? TimeOffDetails { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Users.Client.Models.WorkLocationType? WorkLocationType { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(WorkPlanOccurrenceId, "Set"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Users.Client.Models.WorkPlanOccurrence();

    if (this.IsParameterBound(nameof(PlaceId)))
        body.PlaceId = PlaceId;

    if (this.IsParameterBound(nameof(RecurrenceId)))
        body.RecurrenceId = RecurrenceId;

    if (this.IsParameterBound(nameof(End)))
        body.End = End;

    if (this.IsParameterBound(nameof(Start)))
        body.Start = Start;

    if (this.IsParameterBound(nameof(TimeOffDetails)))
        body.TimeOffDetails = TimeOffDetails;

    if (this.IsParameterBound(nameof(WorkLocationType)))
        body.WorkLocationType = WorkLocationType;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Users.Client.Models.WorkPlanOccurrence? result;
            try
            {
                result = client.Users[UserId].Settings.WorkHoursAndLocations.Occurrences[WorkPlanOccurrenceId].PutAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, WorkPlanOccurrenceId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
