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
    [GraphRoute("GET", "/deviceManagement/scopedForResource(resource='{resource}')")]
    [Cmdlet(VerbsCommon.Get, "MgBetaDeviceManagementScopedForResourceWithResource")]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions.Client.DeviceManagement.ScopedForResourceWithResource.ScopedForResourceWithResourceGetResponse))]
    public class GetMgBetaDeviceManagementScopedForResourceWithResourceCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = true, Position = 0,
            HelpMessage = "Value for the 'resource' parameter of this OData function.")]
        public string Resource { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", requestAdapter.BaseUrl! },
            { "resource", Resource },
        };
        var requestBuilder = new global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions.Client.DeviceManagement.ScopedForResourceWithResource.ScopedForResourceWithResourceRequestBuilder(pathParameters, requestAdapter);

            global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Functions.Client.DeviceManagement.ScopedForResourceWithResource.ScopedForResourceWithResourceGetResponse? result;
            try
            {
                result = requestBuilder.GetAsScopedForResourceWithResourceGetResponseAsync(requestConfiguration =>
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
