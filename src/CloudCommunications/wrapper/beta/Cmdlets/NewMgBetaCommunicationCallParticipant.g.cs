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
    [GraphRoute("POST", "/communications/calls/{call-id}/participants")]
    [Cmdlet(VerbsCommon.New, "MgBetaCommunicationCallParticipant", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.Participant))]
    public class NewMgBetaCommunicationCallParticipantCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string CallId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public bool? IsIdentityAnonymized { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsInLobby { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsMuted { get; set; }

        [Parameter(Mandatory = false)]
        public string? Metadata { get; set; }

        [Parameter(Mandatory = false)]
        public string? PreferredDisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public long? RosterSequenceNumber { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.ParticipantInfo? Info { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.MediaStream[]? MediaStreams { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.RecordingInfo? RecordingInfo { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.RemovedState? RemovedState { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.OnlineMeetingRestricted? RestrictedExperience { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.SyntheticMediaDetectionInfo? SyntheticMediaDetection { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(CallId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.Participant();

    if (this.IsParameterBound(nameof(IsIdentityAnonymized)))
        body.IsIdentityAnonymized = IsIdentityAnonymized;

    if (this.IsParameterBound(nameof(IsInLobby)))
        body.IsInLobby = IsInLobby;

    if (this.IsParameterBound(nameof(IsMuted)))
        body.IsMuted = IsMuted;

    if (this.IsParameterBound(nameof(Metadata)))
        body.Metadata = Metadata;

    if (this.IsParameterBound(nameof(PreferredDisplayName)))
        body.PreferredDisplayName = PreferredDisplayName;

    if (this.IsParameterBound(nameof(RosterSequenceNumber)))
        body.RosterSequenceNumber = RosterSequenceNumber;

    if (this.IsParameterBound(nameof(Info)))
        body.Info = Info;

    if (this.IsParameterBound(nameof(MediaStreams)))
        body.MediaStreams = MediaStreams!.ToList();

    if (this.IsParameterBound(nameof(RecordingInfo)))
        body.RecordingInfo = RecordingInfo;

    if (this.IsParameterBound(nameof(RemovedState)))
        body.RemovedState = RemovedState;

    if (this.IsParameterBound(nameof(RestrictedExperience)))
        body.RestrictedExperience = RestrictedExperience;

    if (this.IsParameterBound(nameof(SyntheticMediaDetection)))
        body.SyntheticMediaDetection = SyntheticMediaDetection;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.Participant? result;
            try
            {
                result = client.Communications.Calls[CallId].Participants.PostAsync(body, requestConfiguration =>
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
