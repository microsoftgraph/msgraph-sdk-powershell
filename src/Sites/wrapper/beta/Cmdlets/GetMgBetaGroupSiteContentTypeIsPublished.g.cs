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
    [GraphRoute("GET", "/groups/{group-id}/sites/{site-id}/contentTypes/{contentType-id}/isPublished()")]
    [Cmdlet(VerbsCommon.Get, "MgBetaGroupSiteContentTypeIsPublished")]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.Sites.Client.Groups.Item.Sites.Item.ContentTypes.Item.IsPublished.IsPublishedGetResponse))]
    public class GetMgBetaGroupSiteContentTypeIsPublishedCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GroupId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string SiteId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string ContentTypeId { get; set; } = string.Empty;









        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            global::Microsoft.Graph.PowerShell.Beta.Sites.Client.Groups.Item.Sites.Item.ContentTypes.Item.IsPublished.IsPublishedGetResponse? result;
            try
            {
                result = client.Groups[GroupId].Sites[SiteId].ContentTypes[ContentTypeId].IsPublished.GetAsIsPublishedGetResponseAsync(requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ContentTypeId);
                return;
            }

            WriteObject(result);
        }
    }
}
