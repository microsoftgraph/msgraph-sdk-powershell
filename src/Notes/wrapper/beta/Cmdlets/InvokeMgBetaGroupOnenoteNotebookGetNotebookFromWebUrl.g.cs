#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Notes.Client;
using Microsoft.Graph.PowerShell.Beta.Notes.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Notes
{
    [GraphRoute("POST", "/groups/{group-id}/onenote/notebooks/getNotebookFromWebUrl")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaGroupOnenoteNotebookGetNotebookFromWebUrl", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Notes.Client.Models.CopyNotebookModel))]
    public class InvokeMgBetaGroupOnenoteNotebookGetNotebookFromWebUrlCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GroupId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? WebUrl { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(GroupId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Notes.Client.Groups.Item.Onenote.Notebooks.GetNotebookFromWebUrl.GetNotebookFromWebUrlPostRequestBody();

    if (this.IsParameterBound(nameof(WebUrl)))
        body.WebUrl = WebUrl;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Notes.Client.Models.CopyNotebookModel? result;
            try
            {
                result = client.Groups[GroupId].Onenote.Notebooks.GetNotebookFromWebUrl.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, GroupId);
                return;
            }

            WriteObject(result);
        }
    }
}
