#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.DeviceManagement
{
    [GraphRoute("POST", "/deviceManagement/microsoftTunnelHealthThresholds")]
    [Cmdlet(VerbsCommon.New, "MgBetaDeviceManagementMicrosoftTunnelHealthThreshold", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.MicrosoftTunnelHealthThreshold))]
    public class NewMgBetaDeviceManagementMicrosoftTunnelHealthThresholdCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public long? DefaultHealthyThreshold { get; set; }

        [Parameter(Mandatory = false)]
        public long? DefaultUnhealthyThreshold { get; set; }

        [Parameter(Mandatory = false)]
        public long? HealthyThreshold { get; set; }

        [Parameter(Mandatory = false)]
        public long? UnhealthyThreshold { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.MicrosoftTunnelHealthThreshold();

    if (this.IsParameterBound(nameof(DefaultHealthyThreshold)))
        body.DefaultHealthyThreshold = DefaultHealthyThreshold;

    if (this.IsParameterBound(nameof(DefaultUnhealthyThreshold)))
        body.DefaultUnhealthyThreshold = DefaultUnhealthyThreshold;

    if (this.IsParameterBound(nameof(HealthyThreshold)))
        body.HealthyThreshold = HealthyThreshold;

    if (this.IsParameterBound(nameof(UnhealthyThreshold)))
        body.UnhealthyThreshold = UnhealthyThreshold;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.MicrosoftTunnelHealthThreshold? result;
            try
            {
                result = client.DeviceManagement.MicrosoftTunnelHealthThresholds.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, body);
                return;
            }

            WriteObject(result);
        }
    }
}
