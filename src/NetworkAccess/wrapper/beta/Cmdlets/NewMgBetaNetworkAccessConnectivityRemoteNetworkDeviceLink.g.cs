#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client;
using Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.NetworkAccess
{
    [GraphRoute("POST", "/networkAccess/connectivity/remoteNetworks/{remoteNetwork-id}/deviceLinks")]
    [Cmdlet(VerbsCommon.New, "MgBetaNetworkAccessConnectivityRemoteNetworkDeviceLink", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.DeviceLink))]
    public class NewMgBetaNetworkAccessConnectivityRemoteNetworkDeviceLinkCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string RemoteNetworkId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? IpAddress { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? LastModifiedDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? Name { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.BandwidthCapacityInMbps? BandwidthCapacityInMbps { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.BgpConfiguration? BgpConfiguration { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.DeviceVendor? DeviceVendor { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.RedundancyConfiguration? RedundancyConfiguration { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.TunnelConfiguration? TunnelConfiguration { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(RemoteNetworkId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.DeviceLink();

    if (this.IsParameterBound(nameof(IpAddress)))
        body.IpAddress = IpAddress;

    if (this.IsParameterBound(nameof(LastModifiedDateTime)))
        body.LastModifiedDateTime = LastModifiedDateTime;

    if (this.IsParameterBound(nameof(Name)))
        body.Name = Name;

    if (this.IsParameterBound(nameof(BandwidthCapacityInMbps)))
        body.BandwidthCapacityInMbps = BandwidthCapacityInMbps;

    if (this.IsParameterBound(nameof(BgpConfiguration)))
        body.BgpConfiguration = BgpConfiguration;

    if (this.IsParameterBound(nameof(DeviceVendor)))
        body.DeviceVendor = DeviceVendor;

    if (this.IsParameterBound(nameof(RedundancyConfiguration)))
        body.RedundancyConfiguration = RedundancyConfiguration;

    if (this.IsParameterBound(nameof(TunnelConfiguration)))
        body.TunnelConfiguration = TunnelConfiguration;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.DeviceLink? result;
            try
            {
                result = client.NetworkAccess.Connectivity.RemoteNetworks[RemoteNetworkId].DeviceLinks.PostAsync(body, requestConfiguration =>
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
