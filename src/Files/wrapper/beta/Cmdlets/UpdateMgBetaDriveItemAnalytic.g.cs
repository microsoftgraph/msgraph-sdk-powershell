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
    [GraphRoute("PATCH", "/drives/{drive-id}/items/{driveItem-id}/analytics")]
    [Cmdlet(VerbsData.Update, "MgBetaDriveItemAnalytic", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Files.Client.Models.ItemAnalytics))]
    public class UpdateMgBetaDriveItemAnalyticCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DriveId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DriveItemId { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DriveItemId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Files.Client.Models.ItemAnalytics();




        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Files.Client.Models.ItemAnalytics? result;
            try
            {
                result = client.Drives[DriveId].Items[DriveItemId].Analytics.PatchAsync(body, requestConfiguration =>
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
