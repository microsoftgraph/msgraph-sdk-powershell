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
    [GraphRoute("PATCH", "/external/connections/{externalConnection-id}/groups/{externalGroup-id}/members/{identity-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaExternalConnectionGroupMember", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.Identity))]
    public class UpdateMgBetaExternalConnectionGroupMemberCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ExternalConnectionId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ExternalGroupId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string IdentityId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.IdentityType? Type { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(IdentityId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.Identity();


    if (this.IsParameterBound(nameof(Type)))
        body.Type = Type;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Search.Client.Models.ExternalConnectors.Identity? result;
            try
            {
                result = client.External.Connections[ExternalConnectionId].Groups[ExternalGroupId].Members[IdentityId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, IdentityId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
