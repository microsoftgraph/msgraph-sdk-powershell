#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Security.Client;
using Microsoft.Graph.PowerShell.Beta.Security.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Security
{
    [GraphRoute("POST", "/security/alerts_v2/microsoft.graph.security.moveAlerts")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaSecurityAlertV2MoveAlerts", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.MergeResponse))]
    public class InvokeMgBetaSecurityAlertV2MoveAlertsCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public string[]? AlertIds { get; set; }

        [Parameter(Mandatory = false)]
        public string? IncidentId { get; set; }

        [Parameter(Mandatory = false)]
        public string? AlertComment { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.CorrelationReason? NewCorrelationReasons { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Security.Client.Security.Alerts_v2.MicrosoftGraphSecurityMoveAlerts.MoveAlertsPostRequestBody();

    if (this.IsParameterBound(nameof(AlertIds)))
        body.AlertIds = AlertIds!.ToList();

    if (this.IsParameterBound(nameof(IncidentId)))
        body.IncidentId = IncidentId;

    if (this.IsParameterBound(nameof(AlertComment)))
        body.AlertComment = AlertComment;
    if (this.IsParameterBound(nameof(NewCorrelationReasons)))
        body.NewCorrelationReasons = NewCorrelationReasons;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.MergeResponse? result;
            try
            {
                result = client.Security.Alerts_v2.MicrosoftGraphSecurityMoveAlerts.PostAsync(body, requestConfiguration =>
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
