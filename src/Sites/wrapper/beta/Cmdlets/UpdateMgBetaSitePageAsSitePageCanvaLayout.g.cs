#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Sites.Client;
using Microsoft.Graph.PowerShell.Beta.Sites.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Sites
{
    [GraphRoute("PATCH", "/sites/{site-id}/pages/{baseSitePage-id}/graph.sitePage/canvasLayout")]
    [Cmdlet(VerbsData.Update, "MgBetaSitePageAsSitePageCanvaLayout", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.CanvasLayout))]
    public class UpdateMgBetaSitePageAsSitePageCanvaLayoutCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string SiteId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string BaseSitePageId { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {
            if (!ShouldProcess(BaseSitePageId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.CanvasLayout();




        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.CanvasLayout? result;
            try
            {
                result = client.Sites[SiteId].Pages[BaseSitePageId].GraphSitePage.CanvasLayout.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, BaseSitePageId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
