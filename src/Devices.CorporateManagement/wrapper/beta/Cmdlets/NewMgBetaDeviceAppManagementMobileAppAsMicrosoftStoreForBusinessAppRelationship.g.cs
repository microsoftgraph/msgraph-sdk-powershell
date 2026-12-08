#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client;
using Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement
{
    [GraphRoute("POST", "/deviceAppManagement/mobileApps/{mobileApp-id}/graph.microsoftStoreForBusinessApp/relationships")]
    [Cmdlet(VerbsCommon.New, "MgBetaDeviceAppManagementMobileAppAsMicrosoftStoreForBusinessAppRelationship", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.MobileAppRelationship))]
    public class NewMgBetaDeviceAppManagementMobileAppAsMicrosoftStoreForBusinessAppRelationshipCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string MobileAppId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? TargetId { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.MobileAppRelationshipType? TargetType { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(MobileAppId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.MobileAppRelationship();

    if (this.IsParameterBound(nameof(TargetId)))
        body.TargetId = TargetId;

    if (this.IsParameterBound(nameof(TargetType)))
        body.TargetType = TargetType;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.MobileAppRelationship? result;
            try
            {
                result = client.DeviceAppManagement.MobileApps[MobileAppId].GraphMicrosoftStoreForBusinessApp.Relationships.PostAsync(body, requestConfiguration =>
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
