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
    [GraphRoute("POST", "/drives/{drive-id}/items/{driveItem-id}/workbook/functions/rate")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDriveItemWorkbookFunctionRate", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Files.Client.Models.WorkbookFunctionResult))]
    public class InvokeMgBetaDriveItemWorkbookFunctionRateCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DriveId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DriveItemId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        public object? Nper { get; set; }

        [Parameter(Mandatory = false)]
        public object? Pmt { get; set; }

        [Parameter(Mandatory = false)]
        public object? Pv { get; set; }

        [Parameter(Mandatory = false)]
        public object? Fv { get; set; }

        [Parameter(Mandatory = false)]
        public object? Type { get; set; }

        [Parameter(Mandatory = false)]
        public object? Guess { get; set; }





        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DriveItemId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Files.Client.Drives.Item.Items.Item.Workbook.Functions.Rate.RatePostRequestBody();

    if (this.IsParameterBound(nameof(Nper)))
    {
        var untypedNper = UntypedValue.From(Nper);
        if (untypedNper is not null)
            body.Nper = untypedNper;
    }

    if (this.IsParameterBound(nameof(Pmt)))
    {
        var untypedPmt = UntypedValue.From(Pmt);
        if (untypedPmt is not null)
            body.Pmt = untypedPmt;
    }

    if (this.IsParameterBound(nameof(Pv)))
    {
        var untypedPv = UntypedValue.From(Pv);
        if (untypedPv is not null)
            body.Pv = untypedPv;
    }

    if (this.IsParameterBound(nameof(Fv)))
    {
        var untypedFv = UntypedValue.From(Fv);
        if (untypedFv is not null)
            body.Fv = untypedFv;
    }

    if (this.IsParameterBound(nameof(Type)))
    {
        var untypedType = UntypedValue.From(Type);
        if (untypedType is not null)
            body.Type = untypedType;
    }

    if (this.IsParameterBound(nameof(Guess)))
    {
        var untypedGuess = UntypedValue.From(Guess);
        if (untypedGuess is not null)
            body.Guess = untypedGuess;
    }

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Files.Client.Models.WorkbookFunctionResult? result;
            try
            {
                result = client.Drives[DriveId].Items[DriveItemId].Workbook.Functions.Rate.PostAsync(body, requestConfiguration =>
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
