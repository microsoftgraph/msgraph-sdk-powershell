#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.SignIns
{
    [GraphRoute("POST", "/users/{user-id}/authentication/methods/{authenticationMethod-id}/resetPassword")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaUserAuthenticationMethodResetPassword", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.PasswordResetResponse))]
    public class InvokeMgBetaUserAuthenticationMethodResetPasswordCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string AuthenticationMethodId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? NewPassword { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(AuthenticationMethodId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Users.Item.Authentication.Methods.Item.ResetPassword.ResetPasswordPostRequestBody();

    if (this.IsParameterBound(nameof(NewPassword)))
        body.NewPassword = NewPassword;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.PasswordResetResponse? result;
            try
            {
                result = client.Users[UserId].Authentication.Methods[AuthenticationMethodId].ResetPassword.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, AuthenticationMethodId);
                return;
            }

            WriteObject(result);
        }
    }
}
