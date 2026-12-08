#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Teams.Client;
using Microsoft.Graph.PowerShell.Beta.Teams.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Teams
{
    [GraphRoute("PATCH", "/users/{user-id}/chats/{chat-id}/pinnedMessages/{pinnedChatMessageInfo-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaUserChatPinnedMessage", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.PinnedChatMessageInfo))]
    public class UpdateMgBetaUserChatPinnedMessageCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ChatId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string PinnedChatMessageInfoId { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {
            if (!ShouldProcess(PinnedChatMessageInfoId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.PinnedChatMessageInfo();




        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.PinnedChatMessageInfo? result;
            try
            {
                result = client.Users[UserId].Chats[ChatId].PinnedMessages[PinnedChatMessageInfoId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, PinnedChatMessageInfoId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
