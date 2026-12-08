#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Security.Client;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Security
{
    [GraphRoute("GET", "/security/agenticSecurity/sessions/{investigationSession-id}/agentRuns/{agentRun-id}/messages/$count")]
    [Cmdlet(VerbsCommon.Get, "MgBetaSecurityAgenticSecuritySessionAgentRunMessageCount")]
    [OutputType(typeof(int))]
    public class GetMgBetaSecurityAgenticSecuritySessionAgentRunMessageCountCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string InvestigationSessionId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string AgentRunId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        public string? Filter { get; set; }

        [Parameter(Mandatory = false)]
        public string? Search { get; set; }



        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            int? result;
            try
            {
                result = client.Security.AgenticSecurity.Sessions[InvestigationSessionId].AgentRuns[AgentRunId].Messages.Count.GetAsync(requestConfiguration =>
                {
                    if (this.IsParameterBound(nameof(Filter)))
                        requestConfiguration.QueryParameters.Filter = Filter;

                    if (this.IsParameterBound(nameof(Search)))
                        requestConfiguration.QueryParameters.Search = Search;

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, AgentRunId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
