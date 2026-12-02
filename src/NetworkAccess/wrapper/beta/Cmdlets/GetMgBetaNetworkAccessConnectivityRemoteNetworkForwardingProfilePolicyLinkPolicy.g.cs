#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client;
using Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.NetworkAccess
{
    [GraphRoute("GET", "/networkAccess/connectivity/remoteNetworks/{remoteNetwork-id}/forwardingProfiles/{forwardingProfile-id}/policies/{policyLink-id}/policy")]
    [Cmdlet(VerbsCommon.Get, "MgBetaNetworkAccessConnectivityRemoteNetworkForwardingProfilePolicyLinkPolicy")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.Policy))]
    public class GetMgBetaNetworkAccessConnectivityRemoteNetworkForwardingProfilePolicyLinkPolicyCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string RemoteNetworkId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ForwardingProfileId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string PolicyLinkId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        [Alias("Select")]
        public string[]? Property { get; set; }
        [Parameter(Mandatory = false)]
        [Alias("Expand")]
        public string[]? ExpandProperty { get; set; }



        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.Policy? result;
            try
            {
                result = client.NetworkAccess.Connectivity.RemoteNetworks[RemoteNetworkId].ForwardingProfiles[ForwardingProfileId].Policies[PolicyLinkId].Policy.GetAsync(requestConfiguration =>
                {
                    if (this.IsParameterBound(nameof(Property)))
                        requestConfiguration.QueryParameters.Select = Property;

                    if (this.IsParameterBound(nameof(ExpandProperty)))
                        requestConfiguration.QueryParameters.Expand = ExpandProperty;




        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, PolicyLinkId);
                return;
            }

            WriteObject(result);
        }
    }
}
