#nullable enable

using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Sites.Client;
using Microsoft.Graph.PowerShell.Beta.Sites.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Sites
{
    [GraphRoute("GET", "/sites/getOperationStatus(operationId='{operationId}')")]
    [Cmdlet(VerbsCommon.Get, "MgBetaSiteGetOperationStatusWithOperationId")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.RichLongRunningOperation))]
    public class GetMgBetaSiteGetOperationStatusWithOperationIdCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = true, Position = 0,
            HelpMessage = "Value for the 'operationId' parameter of this OData function.")]
        public string OperationId { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", requestAdapter.BaseUrl! },
            { "operationId", OperationId },
        };
        var requestBuilder = new global::Microsoft.Graph.PowerShell.Beta.Sites.Client.Sites.GetOperationStatusWithOperationId.GetOperationStatusWithOperationIdRequestBuilder(pathParameters, requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.RichLongRunningOperation? result;
            try
            {
                result = requestBuilder.GetAsync(requestConfiguration =>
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
