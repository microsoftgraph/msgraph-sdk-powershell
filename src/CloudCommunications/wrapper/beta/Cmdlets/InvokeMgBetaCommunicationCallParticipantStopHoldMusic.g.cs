#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client;
using Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.CloudCommunications
{
    [GraphRoute("POST", "/communications/calls/{call-id}/participants/{participant-id}/stopHoldMusic")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaCommunicationCallParticipantStopHoldMusic", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.StopHoldMusicOperation))]
    public class InvokeMgBetaCommunicationCallParticipantStopHoldMusicCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string CallId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ParticipantId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? ClientContext { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ParticipantId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Communications.Calls.Item.Participants.Item.StopHoldMusic.StopHoldMusicPostRequestBody();

    if (this.IsParameterBound(nameof(ClientContext)))
        body.ClientContext = ClientContext;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.StopHoldMusicOperation? result;
            try
            {
                result = client.Communications.Calls[CallId].Participants[ParticipantId].StopHoldMusic.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ParticipantId);
                return;
            }

            WriteObject(result);
        }
    }
}
