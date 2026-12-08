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
    [GraphRoute("POST", "/deviceManagement/deviceCompliancePolicies/validateComplianceScript")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDeviceManagementDeviceCompliancePolicyValidateComplianceScript", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.DeviceComplianceScriptValidationResult))]
    public class InvokeMgBetaDeviceManagementDeviceCompliancePolicyValidateComplianceScriptCommand : GraphClientCmdlet
    {



        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.DeviceCompliancePolicyScript? DeviceCompliancePolicyScript { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.DeviceManagement.DeviceCompliancePolicies.ValidateComplianceScript.ValidateComplianceScriptPostRequestBody();

    if (this.IsParameterBound(nameof(DeviceCompliancePolicyScript)))
        body.DeviceCompliancePolicyScript = DeviceCompliancePolicyScript;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.DeviceComplianceScriptValidationResult? result;
            try
            {
                result = client.DeviceManagement.DeviceCompliancePolicies.ValidateComplianceScript.PostAsync(body, requestConfiguration =>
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
