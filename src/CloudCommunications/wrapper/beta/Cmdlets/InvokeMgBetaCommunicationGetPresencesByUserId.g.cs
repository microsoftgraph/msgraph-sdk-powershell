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
    [GraphRoute("POST", "/communications/getPresencesByUserId")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaCommunicationGetPresencesByUserId", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Communications.GetPresencesByUserId.GetPresencesByUserIdPostResponse))]
    public class InvokeMgBetaCommunicationGetPresencesByUserIdCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public string[]? Ids { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Communications.GetPresencesByUserId.GetPresencesByUserIdPostRequestBody();

    if (this.IsParameterBound(nameof(Ids)))
        body.Ids = Ids!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            global::Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Communications.GetPresencesByUserId.GetPresencesByUserIdPostResponse? result;
            try
            {
                result = client.Communications.GetPresencesByUserId.PostAsGetPresencesByUserIdPostResponseAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, null);
                return;
            }

            WriteObject(result);
        }
    }
}
