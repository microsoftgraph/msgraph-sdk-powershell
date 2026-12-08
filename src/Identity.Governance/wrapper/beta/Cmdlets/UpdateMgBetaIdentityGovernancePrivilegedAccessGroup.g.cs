#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.Governance
{
    [GraphRoute("PATCH", "/identityGovernance/privilegedAccess/group")]
    [Cmdlet(VerbsData.Update, "MgBetaIdentityGovernancePrivilegedAccessGroup", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.PrivilegedAccessGroup))]
    public class UpdateMgBetaIdentityGovernancePrivilegedAccessGroupCommand : GraphClientCmdlet
    {









        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.PrivilegedAccessGroup();




        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.Governance.Client.Models.PrivilegedAccessGroup? result;
            try
            {
                result = client.IdentityGovernance.PrivilegedAccess.Group.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, null);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
