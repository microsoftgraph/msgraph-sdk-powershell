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
    [GraphRoute("POST", "/drives/{drive-id}/items/{driveItem-id}/workbook/functions/oddFPrice")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDriveItemWorkbookFunctionOddFPrice", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Files.Client.Models.WorkbookFunctionResult))]
    public class InvokeMgBetaDriveItemWorkbookFunctionOddFPriceCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DriveId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DriveItemId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        public object? Settlement { get; set; }

        [Parameter(Mandatory = false)]
        public object? Maturity { get; set; }

        [Parameter(Mandatory = false)]
        public object? Issue { get; set; }

        [Parameter(Mandatory = false)]
        public object? FirstCoupon { get; set; }

        [Parameter(Mandatory = false)]
        public object? Rate { get; set; }

        [Parameter(Mandatory = false)]
        public object? Yld { get; set; }

        [Parameter(Mandatory = false)]
        public object? Redemption { get; set; }

        [Parameter(Mandatory = false)]
        public object? Frequency { get; set; }

        [Parameter(Mandatory = false)]
        public object? Basis { get; set; }





        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DriveItemId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Files.Client.Drives.Item.Items.Item.Workbook.Functions.OddFPrice.OddFPricePostRequestBody();

    if (this.IsParameterBound(nameof(Settlement)))
    {
        var untypedSettlement = UntypedValue.From(Settlement);
        if (untypedSettlement is not null)
            body.Settlement = untypedSettlement;
    }

    if (this.IsParameterBound(nameof(Maturity)))
    {
        var untypedMaturity = UntypedValue.From(Maturity);
        if (untypedMaturity is not null)
            body.Maturity = untypedMaturity;
    }

    if (this.IsParameterBound(nameof(Issue)))
    {
        var untypedIssue = UntypedValue.From(Issue);
        if (untypedIssue is not null)
            body.Issue = untypedIssue;
    }

    if (this.IsParameterBound(nameof(FirstCoupon)))
    {
        var untypedFirstCoupon = UntypedValue.From(FirstCoupon);
        if (untypedFirstCoupon is not null)
            body.FirstCoupon = untypedFirstCoupon;
    }

    if (this.IsParameterBound(nameof(Rate)))
    {
        var untypedRate = UntypedValue.From(Rate);
        if (untypedRate is not null)
            body.Rate = untypedRate;
    }

    if (this.IsParameterBound(nameof(Yld)))
    {
        var untypedYld = UntypedValue.From(Yld);
        if (untypedYld is not null)
            body.Yld = untypedYld;
    }

    if (this.IsParameterBound(nameof(Redemption)))
    {
        var untypedRedemption = UntypedValue.From(Redemption);
        if (untypedRedemption is not null)
            body.Redemption = untypedRedemption;
    }

    if (this.IsParameterBound(nameof(Frequency)))
    {
        var untypedFrequency = UntypedValue.From(Frequency);
        if (untypedFrequency is not null)
            body.Frequency = untypedFrequency;
    }

    if (this.IsParameterBound(nameof(Basis)))
    {
        var untypedBasis = UntypedValue.From(Basis);
        if (untypedBasis is not null)
            body.Basis = untypedBasis;
    }

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Files.Client.Models.WorkbookFunctionResult? result;
            try
            {
                result = client.Drives[DriveId].Items[DriveItemId].Workbook.Functions.OddFPrice.PostAsync(body, requestConfiguration =>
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
