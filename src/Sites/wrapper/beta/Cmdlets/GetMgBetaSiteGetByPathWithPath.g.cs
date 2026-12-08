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
    [GraphRoute("GET", "/sites/{site-id}/getByPath(path='{path}')")]
    [Cmdlet(VerbsCommon.Get, "MgBetaSiteGetByPathWithPath")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.Site))]
    public class GetMgBetaSiteGetByPathWithPathCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string SiteId { get; set; } = string.Empty;

        [Parameter(Mandatory = true, Position = 1,
            HelpMessage = "Value for the 'path' parameter of this OData function.")]
        public string Path { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", requestAdapter.BaseUrl! },
            { "site%2Did", SiteId },
            { "path", Path },
        };
        var requestBuilder = new global::Microsoft.Graph.PowerShell.Beta.Sites.Client.Sites.Item.GetByPathWithPath.GetByPathWithPathRequestBuilder(pathParameters, requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.Site? result;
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
