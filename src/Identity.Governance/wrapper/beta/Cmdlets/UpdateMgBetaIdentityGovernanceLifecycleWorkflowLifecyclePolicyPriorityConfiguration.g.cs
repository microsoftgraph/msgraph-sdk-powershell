#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.Governance
{
    [GraphRoute("PATCH", "/identityGovernance/lifecycleWorkflows/lifecyclePolicyPriorityConfigurations/{lifecyclePolicyPriorityConfiguration-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaIdentityGovernanceLifecycleWorkflowLifecyclePolicyPriorityConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.IdentityGovernance.LifecyclePolicyPriorityConfiguration))]
    public class UpdateMgBetaIdentityGovernanceLifecycleWorkflowLifecyclePolicyPriorityConfigurationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string LifecyclePolicyPriorityConfigurationId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string[]? OrderedPolicyIds { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.IdentityGovernance.SubjectType? SubjectType { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(LifecyclePolicyPriorityConfigurationId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.IdentityGovernance.LifecyclePolicyPriorityConfiguration();

    if (this.IsParameterBound(nameof(OrderedPolicyIds)))
        body.OrderedPolicyIds = OrderedPolicyIds!.ToList();

    if (this.IsParameterBound(nameof(SubjectType)))
        body.SubjectType = SubjectType;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.IdentityGovernance.LifecyclePolicyPriorityConfiguration? result;
            try
            {
                result = client.IdentityGovernance.LifecycleWorkflows.LifecyclePolicyPriorityConfigurations[LifecyclePolicyPriorityConfigurationId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, LifecyclePolicyPriorityConfigurationId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
