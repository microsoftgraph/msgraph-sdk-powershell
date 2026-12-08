#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client;
using Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.BusinessScenario
{
    [GraphRoute("PATCH", "/solutions/businessScenarios/{businessScenario-id}/planner/taskConfiguration")]
    [Cmdlet(VerbsData.Update, "MgBetaBusinessScenarioPlannerTaskConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.PlannerTaskConfiguration))]
    public class UpdateMgBetaBusinessScenarioPlannerTaskConfigurationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string BusinessScenarioId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.PlannerTaskPolicy? EditPolicy { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(BusinessScenarioId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.PlannerTaskConfiguration();


    if (this.IsParameterBound(nameof(EditPolicy)))
        body.EditPolicy = EditPolicy;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.PlannerTaskConfiguration? result;
            try
            {
                result = client.Solutions.BusinessScenarios[BusinessScenarioId].Planner.TaskConfiguration.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, BusinessScenarioId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
