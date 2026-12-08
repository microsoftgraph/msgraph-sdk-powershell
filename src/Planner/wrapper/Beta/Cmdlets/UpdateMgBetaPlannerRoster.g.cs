#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Planner.Client;
using Microsoft.Graph.PowerShell.Beta.Planner.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Planner
{
    [GraphRoute("PATCH", "/planner/rosters/{plannerRoster-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaPlannerRoster", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Planner.Client.Models.PlannerRoster))]
    public class UpdateMgBetaPlannerRosterCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string PlannerRosterId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Planner.Client.Models.SensitivityLabelAssignment? AssignedSensitivityLabel { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(PlannerRosterId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Planner.Client.Models.PlannerRoster();


    if (this.IsParameterBound(nameof(AssignedSensitivityLabel)))
        body.AssignedSensitivityLabel = AssignedSensitivityLabel;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Planner.Client.Models.PlannerRoster? result;
            try
            {
                result = client.Planner.Rosters[PlannerRosterId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, PlannerRosterId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
