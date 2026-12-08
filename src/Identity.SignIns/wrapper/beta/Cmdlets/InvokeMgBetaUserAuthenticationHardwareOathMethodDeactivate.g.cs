#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.SignIns
{
    [GraphRoute("POST", "/users/{user-id}/authentication/hardwareOathMethods/{hardwareOathAuthenticationMethod-id}/deactivate")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaUserAuthenticationHardwareOathMethodDeactivate", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]

    public class InvokeMgBetaUserAuthenticationHardwareOathMethodDeactivateCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string HardwareOathAuthenticationMethodId { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {
            if (!ShouldProcess(HardwareOathAuthenticationMethodId, "Invoke"))
                return;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            try
            {
                client.Users[UserId].Authentication.HardwareOathMethods[HardwareOathAuthenticationMethodId].Deactivate.PostAsync(requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                })
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, HardwareOathAuthenticationMethodId);
                return;
            }

        }
    }
}
