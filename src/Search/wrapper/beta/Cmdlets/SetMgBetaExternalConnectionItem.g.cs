#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Search.Client;
using Microsoft.Graph.PowerShell.Beta.Search.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Search
{
    [GraphRoute("PUT", "/external/connections/{externalConnection-id}/items/{externalItem-id}")]
    [Cmdlet(VerbsCommon.Set, "MgBetaExternalConnectionItem", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.ExternalItem))]
    public class SetMgBetaExternalConnectionItemCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ExternalConnectionId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ExternalItemId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.Acl[]? Acl { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.ExternalItemContent? Content { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.ExternalItemInformationProtectionLabel? InformationProtectionLabel { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.Properties? Properties { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ExternalItemId, "Set"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.ExternalItem();


    if (this.IsParameterBound(nameof(Acl)))
        body.Acl = Acl!.ToList();

    if (this.IsParameterBound(nameof(Content)))
        body.Content = Content;

    if (this.IsParameterBound(nameof(InformationProtectionLabel)))
        body.InformationProtectionLabel = InformationProtectionLabel;

    if (this.IsParameterBound(nameof(Properties)))
        body.Properties = Properties;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.ExternalItem? result;
            try
            {
                result = client.External.Connections[ExternalConnectionId].Items[ExternalItemId].PutAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ExternalItemId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
