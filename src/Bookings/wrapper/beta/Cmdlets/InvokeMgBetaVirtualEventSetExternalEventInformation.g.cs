#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Bookings.Client;
using Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Bookings
{
    [GraphRoute("POST", "/solutions/virtualEvents/events/{virtualEvent-id}/setExternalEventInformation")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaVirtualEventSetExternalEventInformation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]

    public class InvokeMgBetaVirtualEventSetExternalEventInformationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string VirtualEventId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? ExternalEventId { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(VirtualEventId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Bookings.Client.Solutions.VirtualEvents.Events.Item.SetExternalEventInformation.SetExternalEventInformationPostRequestBody();

    if (this.IsParameterBound(nameof(ExternalEventId)))
        body.ExternalEventId = ExternalEventId;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            try
            {
                client.Solutions.VirtualEvents.Events[VirtualEventId].SetExternalEventInformation.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                })
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, VirtualEventId);
                return;
            }

        }
    }
}
