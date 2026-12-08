#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.SignIns
{
    [GraphRoute("GET", "/policies/b2bManagementPolicies/{b2bManagementPolicy-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaPolicyB2bManagementPolicy_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.B2bManagementPolicy))]
    public class GetMgBetaPolicyB2bManagementPolicy_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string B2bManagementPolicyId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.B2bManagementPolicy? result;
            try
            {
                result = client.Policies.B2bManagementPolicies[B2bManagementPolicyId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, B2bManagementPolicyId);
                return;
            }

            WriteObject(result);
        }
    }
}
