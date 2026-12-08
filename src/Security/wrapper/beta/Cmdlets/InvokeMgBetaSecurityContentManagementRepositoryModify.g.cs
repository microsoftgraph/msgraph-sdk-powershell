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
    [GraphRoute("POST", "/security/contentManagement/repositories/{contentManagementRepository-id}/microsoft.graph.security.contentManagement.modify")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaSecurityContentManagementRepositoryModify", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.ContentManagement.ContentManagementRepository))]
    public class InvokeMgBetaSecurityContentManagementRepositoryModifyCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ContentManagementRepositoryId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public string? Description { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.ContentManagement.RepositoryContentType?[]? ContentTypes { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.ContentManagement.RepositoryAccessCredential? AccessCredential { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.ContentManagement.RepositorySettings? SourceLocation { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.ContentManagement.RepositoryType? RepoType { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.ContentManagement.DeploymentScope? DeploymentScope { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.ContentManagement.DeploymentIdentity? DeploymentIdentity { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ContentManagementRepositoryId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Security.Client.Security.ContentManagement.Repositories.Item.MicrosoftGraphSecurityContentManagementModify.ModifyPostRequestBody();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(Description)))
        body.Description = Description;
    if (this.IsParameterBound(nameof(ContentTypes)))
        body.ContentTypes = ContentTypes!.ToList();

    if (this.IsParameterBound(nameof(AccessCredential)))
        body.AccessCredential = AccessCredential;

    if (this.IsParameterBound(nameof(SourceLocation)))
        body.SourceLocation = SourceLocation;

    if (this.IsParameterBound(nameof(RepoType)))
        body.RepoType = RepoType;

    if (this.IsParameterBound(nameof(DeploymentScope)))
        body.DeploymentScope = DeploymentScope;

    if (this.IsParameterBound(nameof(DeploymentIdentity)))
        body.DeploymentIdentity = DeploymentIdentity;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.ContentManagement.ContentManagementRepository? result;
            try
            {
                result = client.Security.ContentManagement.Repositories[ContentManagementRepositoryId].MicrosoftGraphSecurityContentManagementModify.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ContentManagementRepositoryId);
                return;
            }

            WriteObject(result);
        }
    }
}
