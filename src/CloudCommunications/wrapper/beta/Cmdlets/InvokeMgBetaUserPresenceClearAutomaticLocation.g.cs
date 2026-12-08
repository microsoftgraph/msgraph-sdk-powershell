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
    [GraphRoute("POST", "/users/{user-id}/presence/clearAutomaticLocation")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaUserPresenceClearAutomaticLocation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]

    public class InvokeMgBetaUserPresenceClearAutomaticLocationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {
            if (!ShouldProcess(UserId, "Invoke"))
                return;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            try
            {
                client.Users[UserId].Presence.ClearAutomaticLocation.PostAsync(requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                })
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, UserId);
                return;
            }

        }
    }
}
