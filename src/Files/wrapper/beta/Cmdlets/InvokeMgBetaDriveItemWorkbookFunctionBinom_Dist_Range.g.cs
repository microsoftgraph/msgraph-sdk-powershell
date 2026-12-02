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
    [GraphRoute("POST", "/drives/{drive-id}/items/{driveItem-id}/workbook/functions/binom_Dist_Range")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDriveItemWorkbookFunctionBinom_Dist_Range", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Files.Client.Models.WorkbookFunctionResult))]
    public class InvokeMgBetaDriveItemWorkbookFunctionBinom_Dist_RangeCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DriveId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DriveItemId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        public object? Trials { get; set; }

        [Parameter(Mandatory = false)]
        public object? ProbabilityS { get; set; }

        [Parameter(Mandatory = false)]
        public object? NumberS { get; set; }

        [Parameter(Mandatory = false)]
        public object? NumberS2 { get; set; }





        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DriveItemId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Files.Client.Drives.Item.Items.Item.Workbook.Functions.Binom_Dist_Range.Binom_Dist_RangePostRequestBody();

    if (this.IsParameterBound(nameof(Trials)))
    {
        var untypedTrials = UntypedValue.From(Trials);
        if (untypedTrials is not null)
            body.Trials = untypedTrials;
    }

    if (this.IsParameterBound(nameof(ProbabilityS)))
    {
        var untypedProbabilityS = UntypedValue.From(ProbabilityS);
        if (untypedProbabilityS is not null)
            body.ProbabilityS = untypedProbabilityS;
    }

    if (this.IsParameterBound(nameof(NumberS)))
    {
        var untypedNumberS = UntypedValue.From(NumberS);
        if (untypedNumberS is not null)
            body.NumberS = untypedNumberS;
    }

    if (this.IsParameterBound(nameof(NumberS2)))
    {
        var untypedNumberS2 = UntypedValue.From(NumberS2);
        if (untypedNumberS2 is not null)
            body.NumberS2 = untypedNumberS2;
    }

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Files.Client.Models.WorkbookFunctionResult? result;
            try
            {
                result = client.Drives[DriveId].Items[DriveItemId].Workbook.Functions.Binom_Dist_Range.PostAsync(body, requestConfiguration =>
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
