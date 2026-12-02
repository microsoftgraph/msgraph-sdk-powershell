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
    [GraphRoute("POST", "/drives/{drive-id}/items/{driveItem-id}/workbook/tables/{workbookTable-id}/rows/{workbookTableRow-id}/range()/delete")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDriveItemWorkbookTableRowRangeDelete", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]

    public class InvokeMgBetaDriveItemWorkbookTableRowRangeDeleteCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DriveId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DriveItemId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string WorkbookTableId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 3)]
        public string WorkbookTableRowId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Shift { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(WorkbookTableRowId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Files.Client.Drives.Item.Items.Item.Workbook.Tables.Item.Rows.Item.RangeNamespace.Delete.DeletePostRequestBody();

    if (this.IsParameterBound(nameof(Shift)))
        body.Shift = Shift;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            try
            {
                client.Drives[DriveId].Items[DriveItemId].Workbook.Tables[WorkbookTableId].Rows[WorkbookTableRowId].Range.DeletePath.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                })
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, WorkbookTableRowId);
                return;
            }

        }
    }
}
