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
    [GraphRoute("POST", "/groups/{group-id}/onenote/notebooks/{notebook-id}/copyNotebook")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaGroupOnenoteNotebookCopyNotebook", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Notes.Client.Models.OnenoteOperation))]
    public class InvokeMgBetaGroupOnenoteNotebookCopyNotebookCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GroupId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string NotebookId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? GroupId1 { get; set; }

        [Parameter(Mandatory = false)]
        public string? RenameAs { get; set; }

        [Parameter(Mandatory = false)]
        public string? NotebookFolder { get; set; }

        [Parameter(Mandatory = false)]
        public string? SiteCollectionId { get; set; }

        [Parameter(Mandatory = false)]
        public string? SiteId { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(NotebookId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Notes.Client.Groups.Item.Onenote.Notebooks.Item.CopyNotebook.CopyNotebookPostRequestBody();

    if (this.IsParameterBound(nameof(GroupId1)))
        body.GroupId = GroupId1;

    if (this.IsParameterBound(nameof(RenameAs)))
        body.RenameAs = RenameAs;

    if (this.IsParameterBound(nameof(NotebookFolder)))
        body.NotebookFolder = NotebookFolder;

    if (this.IsParameterBound(nameof(SiteCollectionId)))
        body.SiteCollectionId = SiteCollectionId;

    if (this.IsParameterBound(nameof(SiteId)))
        body.SiteId = SiteId;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Notes.Client.Models.OnenoteOperation? result;
            try
            {
                result = client.Groups[GroupId].Onenote.Notebooks[NotebookId].CopyNotebook.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, NotebookId);
                return;
            }

            WriteObject(result);
        }
    }
}
