#nullable enable

using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions.Client;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions
{
    [GraphRoute("GET", "/deviceManagement/getAssignedRoleDetails()")]
    [Cmdlet(VerbsCommon.Get, "MgBetaDeviceManagementGetAssignedRoleDetails")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions.Client.Models.DeviceAndAppManagementAssignedRoleDetails))]
    public class GetMgBetaDeviceManagementGetAssignedRoleDetailsCommand : GraphClientCmdlet
    {










        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions.Client.Models.DeviceAndAppManagementAssignedRoleDetails? result;
            try
            {
                result = client.DeviceManagement.GetAssignedRoleDetails.GetAsync(requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, null);
                return;
            }

            WriteObject(result);
        }
    }
}
