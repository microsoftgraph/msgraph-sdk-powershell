#nullable enable

using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement
{
    [GraphRoute("GET", "/directory/tenantGovernance/relatedTenants/refreshStatus()")]
    [Cmdlet(VerbsCommon.Get, "MgBetaDirectoryTenantGovernanceRelatedTenantRefreshStatus")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.RelatedTenantsRefreshStatus))]
    public class GetMgBetaDirectoryTenantGovernanceRelatedTenantRefreshStatusCommand : GraphClientCmdlet
    {










        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.RelatedTenantsRefreshStatus? result;
            try
            {
                result = client.Directory.TenantGovernance.RelatedTenants.RefreshStatus.GetAsync(requestConfiguration =>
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
