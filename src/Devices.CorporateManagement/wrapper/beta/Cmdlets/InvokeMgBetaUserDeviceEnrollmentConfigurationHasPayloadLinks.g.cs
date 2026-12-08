#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client;
using Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement
{
    [GraphRoute("POST", "/users/{user-id}/deviceEnrollmentConfigurations/hasPayloadLinks")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaUserDeviceEnrollmentConfigurationHasPayloadLinks", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Users.Item.DeviceEnrollmentConfigurations.HasPayloadLinks.HasPayloadLinksPostResponse))]
    public class InvokeMgBetaUserDeviceEnrollmentConfigurationHasPayloadLinksCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string[]? PayloadIds { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(UserId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Users.Item.DeviceEnrollmentConfigurations.HasPayloadLinks.HasPayloadLinksPostRequestBody();

    if (this.IsParameterBound(nameof(PayloadIds)))
        body.PayloadIds = PayloadIds!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            global::Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Users.Item.DeviceEnrollmentConfigurations.HasPayloadLinks.HasPayloadLinksPostResponse? result;
            try
            {
                result = client.Users[UserId].DeviceEnrollmentConfigurations.HasPayloadLinks.PostAsHasPayloadLinksPostResponseAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, UserId);
                return;
            }

            WriteObject(result);
        }
    }
}
