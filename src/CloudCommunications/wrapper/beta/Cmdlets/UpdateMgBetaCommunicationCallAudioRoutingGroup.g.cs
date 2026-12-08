#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client;
using Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.CloudCommunications
{
    [GraphRoute("PATCH", "/communications/calls/{call-id}/audioRoutingGroups/{audioRoutingGroup-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaCommunicationCallAudioRoutingGroup", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.AudioRoutingGroup))]
    public class UpdateMgBetaCommunicationCallAudioRoutingGroupCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string CallId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string AudioRoutingGroupId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string[]? Receivers { get; set; }

        [Parameter(Mandatory = false)]
        public string[]? Sources { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.RoutingMode? RoutingMode { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(AudioRoutingGroupId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.AudioRoutingGroup();

    if (this.IsParameterBound(nameof(Receivers)))
        body.Receivers = Receivers!.ToList();

    if (this.IsParameterBound(nameof(Sources)))
        body.Sources = Sources!.ToList();

    if (this.IsParameterBound(nameof(RoutingMode)))
        body.RoutingMode = RoutingMode;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.AudioRoutingGroup? result;
            try
            {
                result = client.Communications.Calls[CallId].AudioRoutingGroups[AudioRoutingGroupId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, AudioRoutingGroupId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
