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
    [GraphRoute("PATCH", "/deviceManagement/androidForWorkSettings")]
    [Cmdlet(VerbsData.Update, "MgBetaDeviceManagementAndroidForWorkSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidForWorkSettings))]
    public class UpdateMgBetaDeviceManagementAndroidForWorkSettingCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public bool? DeviceOwnerManagementEnabled { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? LastAppSyncDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? LastModifiedDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? OwnerOrganizationName { get; set; }

        [Parameter(Mandatory = false)]
        public string? OwnerUserPrincipalName { get; set; }

        [Parameter(Mandatory = false)]
        public string[]? TargetGroupIds { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidForWorkBindStatus? BindStatus { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidForWorkEnrollmentTarget? EnrollmentTarget { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidForWorkSyncStatus? LastAppSyncStatus { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidForWorkSettings();

    if (this.IsParameterBound(nameof(DeviceOwnerManagementEnabled)))
        body.DeviceOwnerManagementEnabled = DeviceOwnerManagementEnabled;

    if (this.IsParameterBound(nameof(LastAppSyncDateTime)))
        body.LastAppSyncDateTime = LastAppSyncDateTime;

    if (this.IsParameterBound(nameof(LastModifiedDateTime)))
        body.LastModifiedDateTime = LastModifiedDateTime;

    if (this.IsParameterBound(nameof(OwnerOrganizationName)))
        body.OwnerOrganizationName = OwnerOrganizationName;

    if (this.IsParameterBound(nameof(OwnerUserPrincipalName)))
        body.OwnerUserPrincipalName = OwnerUserPrincipalName;

    if (this.IsParameterBound(nameof(TargetGroupIds)))
        body.TargetGroupIds = TargetGroupIds!.ToList();

    if (this.IsParameterBound(nameof(BindStatus)))
        body.BindStatus = BindStatus;

    if (this.IsParameterBound(nameof(EnrollmentTarget)))
        body.EnrollmentTarget = EnrollmentTarget;

    if (this.IsParameterBound(nameof(LastAppSyncStatus)))
        body.LastAppSyncStatus = LastAppSyncStatus;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidForWorkSettings? result;
            try
            {
                result = client.DeviceManagement.AndroidForWorkSettings.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, null);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
