#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Security.Client;
using Microsoft.Graph.PowerShell.Beta.Security.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Security
{
    [GraphRoute("GET", "/security/agenticSecurity/sessions/{investigationSession-id}/agentRuns/{agentRun-id}/messages/{investigationMessage-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaSecurityAgenticSecuritySessionAgentRunMessage_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.InvestigationMessage))]
    public class GetMgBetaSecurityAgenticSecuritySessionAgentRunMessage_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string InvestigationSessionId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string AgentRunId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string InvestigationMessageId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.InvestigationMessage? result;
            try
            {
                result = client.Security.AgenticSecurity.Sessions[InvestigationSessionId].AgentRuns[AgentRunId].Messages[InvestigationMessageId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, InvestigationMessageId);
                return;
            }

            WriteObject(result);
        }
    }
}
