#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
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
    [GraphRoute("POST", "/security/microsoft.graph.security.runHuntingQuery")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaSecurityRunHuntingQuery", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.HuntingQueryResults))]
    public class InvokeMgBetaSecurityRunHuntingQueryCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public string? Query { get; set; }

        [Parameter(Mandatory = false)]
        public string? Timespan { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.Guid? WorkspaceId { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Security.Client.Security.MicrosoftGraphSecurityRunHuntingQuery.RunHuntingQueryPostRequestBody();

    if (this.IsParameterBound(nameof(Query)))
        body.Query = Query;

    if (this.IsParameterBound(nameof(Timespan)))
        body.Timespan = Timespan;

    if (this.IsParameterBound(nameof(WorkspaceId)))
        body.WorkspaceId = WorkspaceId;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.HuntingQueryResults? result;
            try
            {
                result = client.Security.MicrosoftGraphSecurityRunHuntingQuery.PostAsync(body, requestConfiguration =>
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
