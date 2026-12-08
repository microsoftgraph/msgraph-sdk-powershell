#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Teams.Client;
using Microsoft.Graph.PowerShell.Beta.Teams.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Teams
{
    [GraphRoute("POST", "/chats/{chat-id}/startMigration")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaChatStartMigration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]

    public class InvokeMgBetaChatStartMigrationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ChatId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? ConversationCreationDateTime { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ChatId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Teams.Client.Chats.Item.StartMigration.StartMigrationPostRequestBody();

    if (this.IsParameterBound(nameof(ConversationCreationDateTime)))
        body.ConversationCreationDateTime = ConversationCreationDateTime;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            try
            {
                client.Chats[ChatId].StartMigration.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                })
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ChatId);
                return;
            }

        }
    }
}
