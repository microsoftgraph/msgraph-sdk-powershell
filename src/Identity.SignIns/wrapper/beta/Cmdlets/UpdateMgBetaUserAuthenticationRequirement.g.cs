#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.SignIns
{
    [GraphRoute("PATCH", "/users/{user-id}/authentication/requirements")]
    [Cmdlet(VerbsData.Update, "MgBetaUserAuthenticationRequirement", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.StrongAuthenticationRequirements))]
    public class UpdateMgBetaUserAuthenticationRequirementCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.PerUserMfaState? PerUserMfaState { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(UserId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.StrongAuthenticationRequirements();


    if (this.IsParameterBound(nameof(PerUserMfaState)))
        body.PerUserMfaState = PerUserMfaState;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.StrongAuthenticationRequirements? result;
            try
            {
                result = client.Users[UserId].Authentication.Requirements.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, UserId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
