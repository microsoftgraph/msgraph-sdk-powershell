#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.DeviceManagement
{
    [GraphRoute("POST", "/deviceManagement/deviceCompliancePolicies/{deviceCompliancePolicy-id}/scheduledActionsForRule")]
    [Cmdlet(VerbsCommon.New, "MgBetaDeviceManagementDeviceCompliancePolicyScheduledActionForRule", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.DeviceComplianceScheduledActionForRule))]
    public class NewMgBetaDeviceManagementDeviceCompliancePolicyScheduledActionForRuleCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DeviceCompliancePolicyId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? RuleName { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DeviceCompliancePolicyId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.DeviceComplianceScheduledActionForRule();

    if (this.IsParameterBound(nameof(RuleName)))
        body.RuleName = RuleName;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.DeviceComplianceScheduledActionForRule? result;
            try
            {
                result = client.DeviceManagement.DeviceCompliancePolicies[DeviceCompliancePolicyId].ScheduledActionsForRule.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, body);
                return;
            }

            WriteObject(result);
        }
    }
}
