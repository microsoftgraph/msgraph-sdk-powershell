#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Reports.Client;
using Microsoft.Graph.PowerShell.Beta.Reports.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Reports
{
    [GraphRoute("POST", "/auditLogs/signIns/confirmCompromised")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaAuditLogSignInConfirmCompromised", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]

    public class InvokeMgBetaAuditLogSignInConfirmCompromisedCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public string[]? RequestIds { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Reports.Client.AuditLogs.SignIns.ConfirmCompromised.ConfirmCompromisedPostRequestBody();

    if (this.IsParameterBound(nameof(RequestIds)))
        body.RequestIds = RequestIds!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            try
            {
                client.AuditLogs.SignIns.ConfirmCompromised.PostAsync(body, requestConfiguration =>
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
