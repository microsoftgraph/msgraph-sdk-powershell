#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Users.Actions.Client;
using Microsoft.Graph.PowerShell.Beta.Users.Actions.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Users.Actions
{
    [GraphRoute("POST", "/users/{user-id}/assignLicense")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaUserAssignLicense", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Users.Actions.Client.Models.User))]
    public class InvokeMgBetaUserAssignLicenseCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public global::System.Guid?[]? RemoveLicenses { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Users.Actions.Client.Models.AssignedLicense[]? AddLicenses { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(UserId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Users.Actions.Client.Users.Item.AssignLicense.AssignLicensePostRequestBody();

    if (this.IsParameterBound(nameof(RemoveLicenses)))
        body.RemoveLicenses = RemoveLicenses!.ToList();
    if (this.IsParameterBound(nameof(AddLicenses)))
        body.AddLicenses = AddLicenses!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Users.Actions.Client.Models.User? result;
            try
            {
                result = client.Users[UserId].AssignLicense.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, UserId);
                return;
            }

            WriteObject(result);
        }
    }
}
