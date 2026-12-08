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
    [GraphRoute("POST", "/communications/calls/{call-id}/redirect")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaCommunicationCallRedirect", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]

    public class InvokeMgBetaCommunicationCallRedirectCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string CallId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public int? Timeout { get; set; }

        [Parameter(Mandatory = false)]
        public bool? MaskCallee { get; set; }

        [Parameter(Mandatory = false)]
        public bool? MaskCaller { get; set; }

        [Parameter(Mandatory = false)]
        public string? CallbackUri { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.InvitationParticipantInfo[]? Targets { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.CallDisposition? TargetDisposition { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(CallId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Communications.Calls.Item.Redirect.RedirectPostRequestBody();

    if (this.IsParameterBound(nameof(Timeout)))
        body.Timeout = Timeout;

    if (this.IsParameterBound(nameof(MaskCallee)))
        body.MaskCallee = MaskCallee;

    if (this.IsParameterBound(nameof(MaskCaller)))
        body.MaskCaller = MaskCaller;

    if (this.IsParameterBound(nameof(CallbackUri)))
        body.CallbackUri = CallbackUri;
    if (this.IsParameterBound(nameof(Targets)))
        body.Targets = Targets!.ToList();

    if (this.IsParameterBound(nameof(TargetDisposition)))
        body.TargetDisposition = TargetDisposition;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            try
            {
                client.Communications.Calls[CallId].Redirect.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                })
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, CallId);
                return;
            }

        }
    }
}
