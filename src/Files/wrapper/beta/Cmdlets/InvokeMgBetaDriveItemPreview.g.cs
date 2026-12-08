#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Files.Client;
using Microsoft.Graph.PowerShell.Beta.Files.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Files
{
    [GraphRoute("POST", "/drives/{drive-id}/items/{driveItem-id}/preview")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDriveItemPreview", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Files.Client.Models.ItemPreviewInfo))]
    public class InvokeMgBetaDriveItemPreviewCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DriveId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DriveItemId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Viewer { get; set; }

        [Parameter(Mandatory = false)]
        public bool? Chromeless { get; set; }

        [Parameter(Mandatory = false)]
        public bool? AllowEdit { get; set; }

        [Parameter(Mandatory = false)]
        public string? Page { get; set; }

        [Parameter(Mandatory = false)]
        public double? Zoom { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DriveItemId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Files.Client.Drives.Item.Items.Item.Preview.PreviewPostRequestBody();

    if (this.IsParameterBound(nameof(Viewer)))
        body.Viewer = Viewer;

    if (this.IsParameterBound(nameof(Chromeless)))
        body.Chromeless = Chromeless;

    if (this.IsParameterBound(nameof(AllowEdit)))
        body.AllowEdit = AllowEdit;

    if (this.IsParameterBound(nameof(Page)))
        body.Page = Page;

    if (this.IsParameterBound(nameof(Zoom)))
        body.Zoom = Zoom;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Files.Client.Models.ItemPreviewInfo? result;
            try
            {
                result = client.Drives[DriveId].Items[DriveItemId].Preview.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, DriveItemId);
                return;
            }

            WriteObject(result);
        }
    }
}
