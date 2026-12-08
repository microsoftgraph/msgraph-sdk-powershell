#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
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
    [GraphRoute("POST", "/deviceAppManagement/wdacSupplementalPolicies/{windowsDefenderApplicationControlSupplementalPolicy-id}/assign")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDeviceAppManagementWdacSupplementalPolicyAssign", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]

    public class InvokeMgBetaDeviceAppManagementWdacSupplementalPolicyAssignCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string WindowsDefenderApplicationControlSupplementalPolicyId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.Models.WindowsDefenderApplicationControlSupplementalPolicyAssignment[]? WdacPolicyAssignments { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(WindowsDefenderApplicationControlSupplementalPolicyId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Devices.CorporateManagement.Client.DeviceAppManagement.WdacSupplementalPolicies.Item.Assign.AssignPostRequestBody();

    if (this.IsParameterBound(nameof(WdacPolicyAssignments)))
        body.WdacPolicyAssignments = WdacPolicyAssignments!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            try
            {
                client.DeviceAppManagement.WdacSupplementalPolicies[WindowsDefenderApplicationControlSupplementalPolicyId].Assign.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                })
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, WindowsDefenderApplicationControlSupplementalPolicyId);
                return;
            }

        }
    }
}
