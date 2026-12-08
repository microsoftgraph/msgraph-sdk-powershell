#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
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
    [GraphRoute("POST", "/directory/deletedItems/{directoryObject-id}/getMemberObjects")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDirectoryDeletedItemGetMemberObjects", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.DirectoryNamespace.DeletedItems.Item.GetMemberObjects.GetMemberObjectsPostResponse))]
    public class InvokeMgBetaDirectoryDeletedItemGetMemberObjectsCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DirectoryObjectId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public bool? SecurityEnabledOnly { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DirectoryObjectId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.DirectoryNamespace.DeletedItems.Item.GetMemberObjects.GetMemberObjectsPostRequestBody();

    if (this.IsParameterBound(nameof(SecurityEnabledOnly)))
        body.SecurityEnabledOnly = SecurityEnabledOnly;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            global::Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.DirectoryNamespace.DeletedItems.Item.GetMemberObjects.GetMemberObjectsPostResponse? result;
            try
            {
                result = client.Directory.DeletedItems[DirectoryObjectId].GetMemberObjects.PostAsGetMemberObjectsPostResponseAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, DirectoryObjectId);
                return;
            }

            WriteObject(result);
        }
    }
}
