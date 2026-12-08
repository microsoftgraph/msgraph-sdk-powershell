#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Groups.Client;
using Microsoft.Graph.PowerShell.Beta.Groups.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Groups
{
    [GraphRoute("POST", "/groups/{group-id}/assignLicense")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaGroupAssignLicense", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Groups.Client.Models.Group))]
    public class InvokeMgBetaGroupAssignLicenseCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GroupId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public global::System.Guid?[]? RemoveLicenses { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Groups.Client.Models.AssignedLicense[]? AddLicenses { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(GroupId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Groups.Client.Groups.Item.AssignLicense.AssignLicensePostRequestBody();

    if (this.IsParameterBound(nameof(RemoveLicenses)))
        body.RemoveLicenses = RemoveLicenses!.ToList();
    if (this.IsParameterBound(nameof(AddLicenses)))
        body.AddLicenses = AddLicenses!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Groups.Client.Models.Group? result;
            try
            {
                result = client.Groups[GroupId].AssignLicense.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, GroupId);
                return;
            }

            WriteObject(result);
        }
    }
}
