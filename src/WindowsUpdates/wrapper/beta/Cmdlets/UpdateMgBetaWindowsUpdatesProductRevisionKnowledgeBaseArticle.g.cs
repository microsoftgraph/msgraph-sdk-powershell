#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client;
using Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.WindowsUpdates
{
    [GraphRoute("PATCH", "/admin/windows/updates/products/{product-id}/revisions/{productRevision-id}/knowledgeBaseArticle")]
    [Cmdlet(VerbsData.Update, "MgBetaWindowsUpdatesProductRevisionKnowledgeBaseArticle", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.KnowledgeBaseArticle))]
    public class UpdateMgBetaWindowsUpdatesProductRevisionKnowledgeBaseArticleCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ProductId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ProductRevisionId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Url { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ProductRevisionId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.KnowledgeBaseArticle();

    if (this.IsParameterBound(nameof(Url)))
        body.Url = Url;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.KnowledgeBaseArticle? result;
            try
            {
                result = client.Admin.Windows.Updates.Products[ProductId].Revisions[ProductRevisionId].KnowledgeBaseArticle.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ProductRevisionId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
