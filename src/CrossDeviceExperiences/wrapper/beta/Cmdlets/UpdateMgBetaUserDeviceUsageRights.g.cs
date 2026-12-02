#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.CrossDeviceExperiences.Client;
using Microsoft.Graph.PowerShell.Beta.CrossDeviceExperiences.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.CrossDeviceExperiences
{
    [GraphRoute("PATCH", "/users/{user-id}/devices/{device-id}/usageRights/{usageRight-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaUserDeviceUsageRights", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.CrossDeviceExperiences.Client.Models.UsageRight))]
    public class UpdateMgBetaUserDeviceUsageRightsCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DeviceId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string UsageRightId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? CatalogId { get; set; }

        [Parameter(Mandatory = false)]
        public string? ServiceIdentifier { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CrossDeviceExperiences.Client.Models.UsageRightState? State { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(UsageRightId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.CrossDeviceExperiences.Client.Models.UsageRight();

    if (this.IsParameterBound(nameof(CatalogId)))
        body.CatalogId = CatalogId;

    if (this.IsParameterBound(nameof(ServiceIdentifier)))
        body.ServiceIdentifier = ServiceIdentifier;

    if (this.IsParameterBound(nameof(State)))
        body.State = State;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.CrossDeviceExperiences.Client.Models.UsageRight? result;
            try
            {
                result = client.Users[UserId].Devices[DeviceId].UsageRights[UsageRightId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, UsageRightId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
