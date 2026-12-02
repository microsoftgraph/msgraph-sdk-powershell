#nullable enable

using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Sites.Client;
using Microsoft.Graph.PowerShell.Beta.Sites.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Sites
{
    [GraphRoute("GET", "/groups/{group-id}/sites/{site-id}/contentModels/getByName(modelName='{modelName}')")]
    [Cmdlet(VerbsCommon.Get, "MgBetaGroupSiteContentModelGetByNameWithModelName")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.ContentModel))]
    public class GetMgBetaGroupSiteContentModelGetByNameWithModelNameCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GroupId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string SiteId { get; set; } = string.Empty;

        [Parameter(Mandatory = true, Position = 2,
            HelpMessage = "Value for the 'modelName' parameter of this OData function.")]
        public string ModelName { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", requestAdapter.BaseUrl! },
            { "group%2Did", GroupId },
            { "site%2Did", SiteId },
            { "modelName", ModelName },
        };
        var requestBuilder = new global::Microsoft.Graph.PowerShell.Beta.Sites.Client.Groups.Item.Sites.Item.ContentModels.GetByNameWithModelName.GetByNameWithModelNameRequestBuilder(pathParameters, requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.ContentModel? result;
            try
            {
                result = requestBuilder.GetAsync(requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, SiteId);
                return;
            }

            WriteObject(result);
        }
    }
}
