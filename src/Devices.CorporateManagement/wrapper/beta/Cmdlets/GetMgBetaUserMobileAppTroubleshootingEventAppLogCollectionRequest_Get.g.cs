#nullable enable

using System;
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
    [GraphRoute("GET", "/users/{user-id}/mobileAppTroubleshootingEvents/{mobileAppTroubleshootingEvent-id}/appLogCollectionRequests/{appLogCollectionRequest-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaUserMobileAppTroubleshootingEventAppLogCollectionRequest_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.AppLogCollectionRequest))]
    public class GetMgBetaUserMobileAppTroubleshootingEventAppLogCollectionRequest_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string MobileAppTroubleshootingEventId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string AppLogCollectionRequestId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.AppLogCollectionRequest? result;
            try
            {
                result = client.Users[UserId].MobileAppTroubleshootingEvents[MobileAppTroubleshootingEventId].AppLogCollectionRequests[AppLogCollectionRequestId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, AppLogCollectionRequestId);
                return;
            }

            WriteObject(result);
        }
    }
}
