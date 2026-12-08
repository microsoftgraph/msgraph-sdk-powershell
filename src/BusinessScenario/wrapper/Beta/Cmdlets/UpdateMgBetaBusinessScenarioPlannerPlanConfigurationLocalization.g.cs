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
    [GraphRoute("PATCH", "/solutions/businessScenarios/{businessScenario-id}/planner/planConfiguration/localizations/{plannerPlanConfigurationLocalization-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaBusinessScenarioPlannerPlanConfigurationLocalization", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.PlannerPlanConfigurationLocalization))]
    public class UpdateMgBetaBusinessScenarioPlannerPlanConfigurationLocalizationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string BusinessScenarioId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string PlannerPlanConfigurationLocalizationId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? LanguageTag { get; set; }

        [Parameter(Mandatory = false)]
        public string? PlanTitle { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.PlannerPlanConfigurationBucketLocalization[]? Buckets { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(PlannerPlanConfigurationLocalizationId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.PlannerPlanConfigurationLocalization();

    if (this.IsParameterBound(nameof(LanguageTag)))
        body.LanguageTag = LanguageTag;

    if (this.IsParameterBound(nameof(PlanTitle)))
        body.PlanTitle = PlanTitle;

    if (this.IsParameterBound(nameof(Buckets)))
        body.Buckets = Buckets!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.BusinessScenario.Client.Models.PlannerPlanConfigurationLocalization? result;
            try
            {
                result = client.Solutions.BusinessScenarios[BusinessScenarioId].Planner.PlanConfiguration.Localizations[PlannerPlanConfigurationLocalizationId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, PlannerPlanConfigurationLocalizationId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
