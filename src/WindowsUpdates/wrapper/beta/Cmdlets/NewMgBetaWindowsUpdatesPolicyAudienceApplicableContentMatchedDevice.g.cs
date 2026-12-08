#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client;
using Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.WindowsUpdates
{
    [GraphRoute("POST", "/admin/windows/updates/updatePolicies/{updatePolicy-id}/audience/applicableContent/{applicableContent-catalogEntryId}/matchedDevices")]
    [Cmdlet(VerbsCommon.New, "MgBetaWindowsUpdatesPolicyAudienceApplicableContentMatchedDevice", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.ApplicableContentDeviceMatch))]
    public class NewMgBetaWindowsUpdatesPolicyAudienceApplicableContentMatchedDeviceCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UpdatePolicyId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ApplicableContentCatalogEntryId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DeviceId { get; set; }

        [Parameter(Mandatory = false)]
        public string[]? RecommendedBy { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ApplicableContentCatalogEntryId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.ApplicableContentDeviceMatch();

    if (this.IsParameterBound(nameof(DeviceId)))
        body.DeviceId = DeviceId;

    if (this.IsParameterBound(nameof(RecommendedBy)))
        body.RecommendedBy = RecommendedBy!.ToList();



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.ApplicableContentDeviceMatch? result;
            try
            {
                result = client.Admin.Windows.Updates.UpdatePolicies[UpdatePolicyId].Audience.ApplicableContent[ApplicableContentCatalogEntryId].MatchedDevices.PostAsync(body, requestConfiguration =>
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
