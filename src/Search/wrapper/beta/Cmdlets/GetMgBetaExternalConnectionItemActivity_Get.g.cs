#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Search.Client;
using Microsoft.Graph.PowerShell.Beta.Search.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Search
{
    [GraphRoute("GET", "/external/connections/{externalConnection-id}/items/{externalItem-id}/activities/{externalActivity-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaExternalConnectionItemActivity_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.ExternalActivity))]
    public class GetMgBetaExternalConnectionItemActivity_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ExternalConnectionId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ExternalItemId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string ExternalActivityId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.ExternalActivity? result;
            try
            {
                result = client.External.Connections[ExternalConnectionId].Items[ExternalItemId].Activities[ExternalActivityId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, ExternalActivityId);
                return;
            }

            WriteObject(result);
        }
    }
}
