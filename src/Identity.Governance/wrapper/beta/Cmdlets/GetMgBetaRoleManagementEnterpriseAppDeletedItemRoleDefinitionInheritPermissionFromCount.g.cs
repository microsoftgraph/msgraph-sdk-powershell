#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.Governance
{
    [GraphRoute("GET", "/roleManagement/enterpriseApps/{rbacApplication-id}/deletedItems/roleDefinitions/{unifiedRoleDefinition-id}/inheritsPermissionsFrom/$count")]
    [Cmdlet(VerbsCommon.Get, "MgBetaRoleManagementEnterpriseAppDeletedItemRoleDefinitionInheritPermissionFromCount")]
    [OutputType(typeof(int))]
    public class GetMgBetaRoleManagementEnterpriseAppDeletedItemRoleDefinitionInheritPermissionFromCountCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string RbacApplicationId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string UnifiedRoleDefinitionId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        public string? Filter { get; set; }

        [Parameter(Mandatory = false)]
        public string? Search { get; set; }



        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            int? result;
            try
            {
                result = client.RoleManagement.EnterpriseApps[RbacApplicationId].DeletedItems.RoleDefinitions[UnifiedRoleDefinitionId].InheritsPermissionsFrom.Count.GetAsync(requestConfiguration =>
                {
                    if (this.IsParameterBound(nameof(Filter)))
                        requestConfiguration.QueryParameters.Filter = Filter;

                    if (this.IsParameterBound(nameof(Search)))
                        requestConfiguration.QueryParameters.Search = Search;

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, UnifiedRoleDefinitionId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
