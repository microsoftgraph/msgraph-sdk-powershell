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
    [GraphRoute("PATCH", "/servicePrincipals/{servicePrincipal-id}/delegatedPermissionClassifications/{delegatedPermissionClassification-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaServicePrincipalDelegatedPermissionClassification", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.DelegatedPermissionClassification))]
    public class UpdateMgBetaServicePrincipalDelegatedPermissionClassificationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ServicePrincipalId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string DelegatedPermissionClassificationId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? PermissionId { get; set; }

        [Parameter(Mandatory = false)]
        public string? PermissionName { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.PermissionClassificationType? Classification { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DelegatedPermissionClassificationId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.DelegatedPermissionClassification();

    if (this.IsParameterBound(nameof(PermissionId)))
        body.PermissionId = PermissionId;

    if (this.IsParameterBound(nameof(PermissionName)))
        body.PermissionName = PermissionName;

    if (this.IsParameterBound(nameof(Classification)))
        body.Classification = Classification;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.DelegatedPermissionClassification? result;
            try
            {
                result = client.ServicePrincipals[ServicePrincipalId].DelegatedPermissionClassifications[DelegatedPermissionClassificationId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, DelegatedPermissionClassificationId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
