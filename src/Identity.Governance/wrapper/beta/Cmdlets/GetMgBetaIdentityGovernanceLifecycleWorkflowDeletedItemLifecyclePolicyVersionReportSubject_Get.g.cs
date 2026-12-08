#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.Governance
{
    [GraphRoute("GET", "/identityGovernance/lifecycleWorkflows/deletedItems/lifecyclePolicies/{lifecyclePolicy-id}/versions/{lifecyclePolicy-id1}/report/subjects/{lifecyclePolicySubjectReport-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaIdentityGovernanceLifecycleWorkflowDeletedItemLifecyclePolicyVersionReportSubject_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.IdentityGovernance.LifecyclePolicySubjectReport))]
    public class GetMgBetaIdentityGovernanceLifecycleWorkflowDeletedItemLifecyclePolicyVersionReportSubject_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string LifecyclePolicyId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string LifecyclePolicyId1 { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string LifecyclePolicySubjectReportId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        [Alias("Select")]
        public string[]? Property { get; set; }
        [Parameter(Mandatory = false)]
        [Alias("Expand")]
        public string[]? ExpandProperty { get; set; }



        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.IdentityGovernance.LifecyclePolicySubjectReport? result;
            try
            {
                result = client.IdentityGovernance.LifecycleWorkflows.DeletedItems.LifecyclePolicies[LifecyclePolicyId].Versions[LifecyclePolicyId1].Report.Subjects[LifecyclePolicySubjectReportId].GetAsync(requestConfiguration =>
                {
                    if (this.IsParameterBound(nameof(Property)))
                        requestConfiguration.QueryParameters.Select = Property;

                    if (this.IsParameterBound(nameof(ExpandProperty)))
                        requestConfiguration.QueryParameters.Expand = ExpandProperty;




        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, LifecyclePolicySubjectReportId);
                return;
            }

            WriteObject(result);
        }
    }
}
