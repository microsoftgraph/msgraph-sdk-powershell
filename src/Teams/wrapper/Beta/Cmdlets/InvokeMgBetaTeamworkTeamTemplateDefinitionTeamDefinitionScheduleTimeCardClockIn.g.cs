#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Teams.Client;
using Microsoft.Graph.PowerShell.Beta.Teams.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Teams
{
    [GraphRoute("POST", "/teamwork/teamTemplates/{teamTemplate-id}/definitions/{teamTemplateDefinition-id}/teamDefinition/schedule/timeCards/clockIn")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaTeamworkTeamTemplateDefinitionTeamDefinitionScheduleTimeCardClockIn", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.TimeCard))]
    public class InvokeMgBetaTeamworkTeamTemplateDefinitionTeamDefinitionScheduleTimeCardClockInCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string TeamTemplateId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string TeamTemplateDefinitionId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public bool? AtApprovedLocation { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsAtApprovedLocation { get; set; }

        [Parameter(Mandatory = false)]
        public string? OnBehalfOfUserId { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.ItemBody? Notes { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(TeamTemplateDefinitionId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Teams.Client.Teamwork.TeamTemplates.Item.Definitions.Item.TeamDefinition.Schedule.TimeCards.ClockIn.ClockInPostRequestBody();

    if (this.IsParameterBound(nameof(AtApprovedLocation)))
        body.AtApprovedLocation = AtApprovedLocation;

    if (this.IsParameterBound(nameof(IsAtApprovedLocation)))
        body.IsAtApprovedLocation = IsAtApprovedLocation;

    if (this.IsParameterBound(nameof(OnBehalfOfUserId)))
        body.OnBehalfOfUserId = OnBehalfOfUserId;
    if (this.IsParameterBound(nameof(Notes)))
        body.Notes = Notes;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.TimeCard? result;
            try
            {
                result = client.Teamwork.TeamTemplates[TeamTemplateId].Definitions[TeamTemplateDefinitionId].TeamDefinition.Schedule.TimeCards.ClockIn.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, TeamTemplateDefinitionId);
                return;
            }

            WriteObject(result);
        }
    }
}
