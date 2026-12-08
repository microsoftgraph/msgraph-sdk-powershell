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
    [GraphRoute("POST", "/drives/{drive-id}/items/{driveItem-id}/workbook/functions/averageIf")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDriveItemWorkbookFunctionAverageIf", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Files.Client.Models.WorkbookFunctionResult))]
    public class InvokeMgBetaDriveItemWorkbookFunctionAverageIfCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DriveId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DriveItemId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        public object? Range { get; set; }

        [Parameter(Mandatory = false)]
        public object? Criteria { get; set; }

        [Parameter(Mandatory = false)]
        public object? AverageRange { get; set; }





        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DriveItemId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Files.Client.Drives.Item.Items.Item.Workbook.Functions.AverageIf.AverageIfPostRequestBody();

    if (this.IsParameterBound(nameof(Range)))
    {
        var untypedRange = UntypedValue.From(Range);
        if (untypedRange is not null)
            body.Range = untypedRange;
    }

    if (this.IsParameterBound(nameof(Criteria)))
    {
        var untypedCriteria = UntypedValue.From(Criteria);
        if (untypedCriteria is not null)
            body.Criteria = untypedCriteria;
    }

    if (this.IsParameterBound(nameof(AverageRange)))
    {
        var untypedAverageRange = UntypedValue.From(AverageRange);
        if (untypedAverageRange is not null)
            body.AverageRange = untypedAverageRange;
    }

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Files.Client.Models.WorkbookFunctionResult? result;
            try
            {
                result = client.Drives[DriveId].Items[DriveItemId].Workbook.Functions.AverageIf.PostAsync(body, requestConfiguration =>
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
