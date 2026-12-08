#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.CloudCommunications
{
    [GraphRoute("PUT", "/communications/adhocCalls/{adhocCall-id}/recordings/{callRecording-id}/content")]
    [Cmdlet(VerbsCommon.Set, "MgBetaCommunicationAdhocCallRecordingContent", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.CallRecording))]
    public class SetMgBetaCommunicationAdhocCallRecordingContentCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string AdhocCallId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string CallRecordingId { get; set; } = string.Empty;

                [Parameter(Mandatory = true,
                    HelpMessage = "Path to the file whose contents are uploaded.")]
                public string InFile { get; set; } = string.Empty;






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(CallRecordingId, "Set"))
                return;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.CallRecording? result;
            try
            {
                using var content = System.IO.File.OpenRead(InFile);
                result = client.Communications.AdhocCalls[AdhocCallId].Recordings[CallRecordingId].Content.PutAsync(content, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, CallRecordingId);
                return;
            }

            WriteObject(result);
        }
    }
}
