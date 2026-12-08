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
    [GraphRoute("GET", "/deviceManagement/getComanagementEligibleDevicesSummary()")]
    [Cmdlet(VerbsCommon.Get, "MgBetaDeviceManagementGetComanagementEligibleDevicesSummary")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions.Client.Models.ComanagementEligibleDevicesSummary))]
    public class GetMgBetaDeviceManagementGetComanagementEligibleDevicesSummaryCommand : GraphClientCmdlet
    {










        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions.Client.Models.ComanagementEligibleDevicesSummary? result;
            try
            {
                result = client.DeviceManagement.GetComanagementEligibleDevicesSummary.GetAsync(requestConfiguration =>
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
