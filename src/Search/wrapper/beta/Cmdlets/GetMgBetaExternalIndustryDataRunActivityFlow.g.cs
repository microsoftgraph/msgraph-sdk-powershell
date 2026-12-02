#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Search.Client;
using Microsoft.Graph.PowerShell.Beta.Search.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Search
{
    [GraphRoute("GET", "/external/industryData/runs/{industryDataRun-id}/activities/{industryDataRunActivity-id}/activity")]
    [Cmdlet(VerbsCommon.Get, "MgBetaExternalIndustryDataRunActivityFlow")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Search.Client.Models.IndustryData.IndustryDataActivity))]
    public class GetMgBetaExternalIndustryDataRunActivityFlowCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string IndustryDataRunId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string IndustryDataRunActivityId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Search.Client.Models.IndustryData.IndustryDataActivity? result;
            try
            {
                result = client.External.IndustryData.Runs[IndustryDataRunId].Activities[IndustryDataRunActivityId].Activity.GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, IndustryDataRunActivityId);
                return;
            }

            WriteObject(result);
        }
    }
}
