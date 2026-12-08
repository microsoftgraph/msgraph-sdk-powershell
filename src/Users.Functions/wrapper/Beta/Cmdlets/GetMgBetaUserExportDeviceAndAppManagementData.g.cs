#nullable enable

using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Users.Functions.Client;
using Microsoft.Graph.PowerShell.Beta.Users.Functions.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Users.Functions
{
    [GraphRoute("GET", "/users/{user-id}/exportDeviceAndAppManagementData()")]
    [Cmdlet(VerbsCommon.Get, "MgBetaUserExportDeviceAndAppManagementData")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Users.Functions.Client.Models.DeviceAndAppManagementData))]
    public class GetMgBetaUserExportDeviceAndAppManagementDataCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;









        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            Microsoft.Graph.PowerShell.Beta.Users.Functions.Client.Models.DeviceAndAppManagementData? result;
            try
            {
                result = client.Users[UserId].ExportDeviceAndAppManagementData.GetAsync(requestConfiguration =>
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
