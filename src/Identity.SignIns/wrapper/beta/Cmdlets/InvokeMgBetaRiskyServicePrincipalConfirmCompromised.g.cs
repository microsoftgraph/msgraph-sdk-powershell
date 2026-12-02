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
    [GraphRoute("POST", "/identityProtection/riskyServicePrincipals/confirmCompromised")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaRiskyServicePrincipalConfirmCompromised", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]

    public class InvokeMgBetaRiskyServicePrincipalConfirmCompromisedCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public string[]? ServicePrincipalIds { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.IdentityProtection.RiskyServicePrincipals.ConfirmCompromised.ConfirmCompromisedPostRequestBody();

    if (this.IsParameterBound(nameof(ServicePrincipalIds)))
        body.ServicePrincipalIds = ServicePrincipalIds!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            try
            {
                client.IdentityProtection.RiskyServicePrincipals.ConfirmCompromised.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                })
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, null);
                return;
            }

        }
    }
}
