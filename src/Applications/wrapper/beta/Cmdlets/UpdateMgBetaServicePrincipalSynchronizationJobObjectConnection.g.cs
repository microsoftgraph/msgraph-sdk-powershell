#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Applications.Client;
using Microsoft.Graph.PowerShell.Beta.Applications.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Applications
{
    [GraphRoute("PATCH", "/servicePrincipals/{servicePrincipal-id}/synchronization/jobs/{synchronizationJob-id}/objectConnections/{objectConnection-objectId}")]
    [Cmdlet(VerbsData.Update, "MgBetaServicePrincipalSynchronizationJobObjectConnection", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.ObjectConnection))]
    public class UpdateMgBetaServicePrincipalSynchronizationJobObjectConnectionCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ServicePrincipalId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string SynchronizationJobId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string ObjectConnectionObjectId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public string? ObjectId { get; set; }

        [Parameter(Mandatory = false)]
        public string? ObjectTypeName { get; set; }

        [Parameter(Mandatory = false)]
        public string? SourceAnchor { get; set; }

        [Parameter(Mandatory = false)]
        public string? TargetAnchor { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ObjectConnectionObjectId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.ObjectConnection();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(ObjectId)))
        body.ObjectId = ObjectId;

    if (this.IsParameterBound(nameof(ObjectTypeName)))
        body.ObjectTypeName = ObjectTypeName;

    if (this.IsParameterBound(nameof(SourceAnchor)))
        body.SourceAnchor = SourceAnchor;

    if (this.IsParameterBound(nameof(TargetAnchor)))
        body.TargetAnchor = TargetAnchor;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.ObjectConnection? result;
            try
            {
                result = client.ServicePrincipals[ServicePrincipalId].Synchronization.Jobs[SynchronizationJobId].ObjectConnections[ObjectConnectionObjectId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ObjectConnectionObjectId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
