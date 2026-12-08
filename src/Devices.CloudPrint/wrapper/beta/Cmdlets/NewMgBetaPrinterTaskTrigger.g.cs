#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Devices.CloudPrint.Client;
using Microsoft.Graph.PowerShell.Beta.Devices.CloudPrint.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Devices.CloudPrint
{
    [GraphRoute("POST", "/print/printers/{printer-id}/taskTriggers")]
    [Cmdlet(VerbsCommon.New, "MgBetaPrinterTaskTrigger", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Devices.CloudPrint.Client.Models.PrintTaskTrigger))]
    public class NewMgBetaPrinterTaskTriggerCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string PrinterId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Devices.CloudPrint.Client.Models.PrintEvent? Event { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Devices.CloudPrint.Client.Models.PrintTaskDefinition? Definition { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(PrinterId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Devices.CloudPrint.Client.Models.PrintTaskTrigger();


    if (this.IsParameterBound(nameof(Event)))
        body.Event = Event;

    if (this.IsParameterBound(nameof(Definition)))
        body.Definition = Definition;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Devices.CloudPrint.Client.Models.PrintTaskTrigger? result;
            try
            {
                result = client.Print.Printers[PrinterId].TaskTriggers.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, body);
                return;
            }

            WriteObject(result);
        }
    }
}
