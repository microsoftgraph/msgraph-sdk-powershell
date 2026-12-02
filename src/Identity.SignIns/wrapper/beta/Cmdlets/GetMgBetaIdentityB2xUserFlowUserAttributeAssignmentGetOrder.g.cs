#nullable enable

using System;
using System.Collections.Generic;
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
    [GraphRoute("GET", "/identity/b2xUserFlows/{b2xIdentityUserFlow-id}/userAttributeAssignments/getOrder()")]
    [Cmdlet(VerbsCommon.Get, "MgBetaIdentityB2xUserFlowUserAttributeAssignmentGetOrder")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.AssignmentOrder))]
    public class GetMgBetaIdentityB2xUserFlowUserAttributeAssignmentGetOrderCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string B2xIdentityUserFlowId { get; set; } = string.Empty;









        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.AssignmentOrder? result;
            try
            {
                result = client.Identity.B2xUserFlows[B2xIdentityUserFlowId].UserAttributeAssignments.GetOrder.GetAsync(requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, B2xIdentityUserFlowId);
                return;
            }

            WriteObject(result);
        }
    }
}
