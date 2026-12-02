#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Files.Client;
using Microsoft.Graph.PowerShell.Beta.Files.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Files
{
    [GraphRoute("PATCH", "/drives/{drive-id}/items/{driveItem-id}/retentionLabel")]
    [Cmdlet(VerbsData.Update, "MgBetaDriveItemRetentionLabel", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Files.Client.Models.ItemRetentionLabel))]
    public class UpdateMgBetaDriveItemRetentionLabelCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DriveId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DriveItemId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public bool? IsLabelAppliedExplicitly { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? LabelAppliedDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? Name { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Files.Client.Models.IdentitySet? LabelAppliedBy { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Files.Client.Models.RetentionLabelSettings? RetentionSettings { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DriveItemId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Files.Client.Models.ItemRetentionLabel();

    if (this.IsParameterBound(nameof(IsLabelAppliedExplicitly)))
        body.IsLabelAppliedExplicitly = IsLabelAppliedExplicitly;

    if (this.IsParameterBound(nameof(LabelAppliedDateTime)))
        body.LabelAppliedDateTime = LabelAppliedDateTime;

    if (this.IsParameterBound(nameof(Name)))
        body.Name = Name;

    if (this.IsParameterBound(nameof(LabelAppliedBy)))
        body.LabelAppliedBy = LabelAppliedBy;

    if (this.IsParameterBound(nameof(RetentionSettings)))
        body.RetentionSettings = RetentionSettings;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Files.Client.Models.ItemRetentionLabel? result;
            try
            {
                result = client.Drives[DriveId].Items[DriveItemId].RetentionLabel.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, DriveItemId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
