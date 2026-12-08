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
    [GraphRoute("PATCH", "/solutions/businessScenarios/{businessScenario-id}/planner")]
    [Cmdlet(VerbsData.Update, "MgBetaBusinessScenarioPlanner", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.BusinessScenarioPlanner))]
    public class UpdateMgBetaBusinessScenarioPlannerCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string BusinessScenarioId { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {
            if (!ShouldProcess(BusinessScenarioId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.BusinessScenarioPlanner();




        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.BusinessScenarioPlanner? result;
            try
            {
                result = client.Solutions.BusinessScenarios[BusinessScenarioId].Planner.PatchAsync(body, requestConfiguration =>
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
