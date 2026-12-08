#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Planner.Client;
using Microsoft.Graph.PowerShell.Beta.Planner.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Planner
{
    [GraphRoute("GET", "/planner/plans_v2/{plan-id}/customFieldDefinitions/{customFieldDefinition-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaPlannerPlanV2CustomFieldDefinition_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Planner.Client.Models.CustomFieldDefinition))]
    public class GetMgBetaPlannerPlanV2CustomFieldDefinition_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string PlanId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string CustomFieldDefinitionId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        [Alias("Select")]
        public string[]? Property { get; set; }
        [Parameter(Mandatory = false)]
        [Alias("Expand")]
        public string[]? ExpandProperty { get; set; }



        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Planner.Client.Models.CustomFieldDefinition? result;
            try
            {
                result = client.Planner.Plans_v2[PlanId].CustomFieldDefinitions[CustomFieldDefinitionId].GetAsync(requestConfiguration =>
                {
                    if (this.IsParameterBound(nameof(Property)))
                        requestConfiguration.QueryParameters.Select = Property;

                    if (this.IsParameterBound(nameof(ExpandProperty)))
                        requestConfiguration.QueryParameters.Expand = ExpandProperty;




        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, CustomFieldDefinitionId);
                return;
            }

            WriteObject(result);
        }
    }
}
