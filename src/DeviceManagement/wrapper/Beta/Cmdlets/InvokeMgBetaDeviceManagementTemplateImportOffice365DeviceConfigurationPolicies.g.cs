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
    [GraphRoute("POST", "/deviceManagement/templates/importOffice365DeviceConfigurationPolicies")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDeviceManagementTemplateImportOffice365DeviceConfigurationPolicies", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.DeviceManagement.Templates.ImportOffice365DeviceConfigurationPolicies.ImportOffice365DeviceConfigurationPoliciesPostResponse))]
    public class InvokeMgBetaDeviceManagementTemplateImportOffice365DeviceConfigurationPoliciesCommand : GraphClientCmdlet
    {









        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.DeviceManagement.Templates.ImportOffice365DeviceConfigurationPolicies.ImportOffice365DeviceConfigurationPoliciesPostResponse? result;
            try
            {
                result = client.DeviceManagement.Templates.ImportOffice365DeviceConfigurationPolicies.PostAsImportOffice365DeviceConfigurationPoliciesPostResponseAsync(requestConfiguration =>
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
