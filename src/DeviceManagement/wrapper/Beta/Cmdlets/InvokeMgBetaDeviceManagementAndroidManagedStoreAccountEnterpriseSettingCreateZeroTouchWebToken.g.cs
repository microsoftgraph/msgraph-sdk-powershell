#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.DeviceManagement
{
    [GraphRoute("POST", "/deviceManagement/androidManagedStoreAccountEnterpriseSettings/createZeroTouchWebToken")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDeviceManagementAndroidManagedStoreAccountEnterpriseSettingCreateZeroTouchWebToken", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.DeviceManagement.AndroidManagedStoreAccountEnterpriseSettings.CreateZeroTouchWebToken.CreateZeroTouchWebTokenPostResponse))]
    public class InvokeMgBetaDeviceManagementAndroidManagedStoreAccountEnterpriseSettingCreateZeroTouchWebTokenCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public string? ParentUri { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.DeviceManagement.AndroidManagedStoreAccountEnterpriseSettings.CreateZeroTouchWebToken.CreateZeroTouchWebTokenPostRequestBody();

    if (this.IsParameterBound(nameof(ParentUri)))
        body.ParentUri = ParentUri;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.DeviceManagement.AndroidManagedStoreAccountEnterpriseSettings.CreateZeroTouchWebToken.CreateZeroTouchWebTokenPostResponse? result;
            try
            {
                result = client.DeviceManagement.AndroidManagedStoreAccountEnterpriseSettings.CreateZeroTouchWebToken.PostAsCreateZeroTouchWebTokenPostResponseAsync(body, requestConfiguration =>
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
