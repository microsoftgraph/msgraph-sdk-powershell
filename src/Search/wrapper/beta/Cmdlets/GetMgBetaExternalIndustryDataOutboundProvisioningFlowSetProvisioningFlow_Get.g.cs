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
    [GraphRoute("GET", "/external/industryData/outboundProvisioningFlowSets/{outboundProvisioningFlowSet-id}/provisioningFlows/{provisioningFlow-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaExternalIndustryDataOutboundProvisioningFlowSetProvisioningFlow_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Search.Client.Models.IndustryData.ProvisioningFlow))]
    public class GetMgBetaExternalIndustryDataOutboundProvisioningFlowSetProvisioningFlow_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string OutboundProvisioningFlowSetId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ProvisioningFlowId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Search.Client.Models.IndustryData.ProvisioningFlow? result;
            try
            {
                result = client.External.IndustryData.OutboundProvisioningFlowSets[OutboundProvisioningFlowSetId].ProvisioningFlows[ProvisioningFlowId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, ProvisioningFlowId);
                return;
            }

            WriteObject(result);
        }
    }
}
