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
    [GraphRoute("POST", "/security/contentManagement/repositories/microsoft.graph.security.contentManagement.discoverAvailableRepositories")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaSecurityContentManagementRepositoryDiscoverAvailableRepositories", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.Security.Client.Security.ContentManagement.Repositories.MicrosoftGraphSecurityContentManagementDiscoverAvailableRepositories.DiscoverAvailableRepositoriesPostResponse))]
    public class InvokeMgBetaSecurityContentManagementRepositoryDiscoverAvailableRepositoriesCommand : GraphClientCmdlet
    {



        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.ContentManagement.RepositoryAccessCredential? AccessCredential { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Security.Client.Security.ContentManagement.Repositories.MicrosoftGraphSecurityContentManagementDiscoverAvailableRepositories.DiscoverAvailableRepositoriesPostRequestBody();

    if (this.IsParameterBound(nameof(AccessCredential)))
        body.AccessCredential = AccessCredential;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            global::Microsoft.Graph.PowerShell.Beta.Security.Client.Security.ContentManagement.Repositories.MicrosoftGraphSecurityContentManagementDiscoverAvailableRepositories.DiscoverAvailableRepositoriesPostResponse? result;
            try
            {
                result = client.Security.ContentManagement.Repositories.MicrosoftGraphSecurityContentManagementDiscoverAvailableRepositories.PostAsDiscoverAvailableRepositoriesPostResponseAsync(body, requestConfiguration =>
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
