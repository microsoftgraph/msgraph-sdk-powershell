#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement
{
    [GraphRoute("GET", "/directory/recommendations/{recommendation-id}/impactedResources/{impactedResource-id}/tags/{recommendationTag-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaDirectoryRecommendationImpactedResourceTag_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.RecommendationTag))]
    public class GetMgBetaDirectoryRecommendationImpactedResourceTag_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string RecommendationId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ImpactedResourceId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string RecommendationTagId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.RecommendationTag? result;
            try
            {
                result = client.Directory.Recommendations[RecommendationId].ImpactedResources[ImpactedResourceId].Tags[RecommendationTagId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, RecommendationTagId);
                return;
            }

            WriteObject(result);
        }
    }
}
