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
    [GraphRoute("PATCH", "/deviceAppManagement/mobileAppCategories/{mobileAppCategory-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaDeviceAppManagementMobileAppCategory", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.MobileAppCategory))]
    public class UpdateMgBetaDeviceAppManagementMobileAppCategoryCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string MobileAppCategoryId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(MobileAppCategoryId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.MobileAppCategory();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.MobileAppCategory? result;
            try
            {
                result = client.DeviceAppManagement.MobileAppCategories[MobileAppCategoryId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, MobileAppCategoryId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
