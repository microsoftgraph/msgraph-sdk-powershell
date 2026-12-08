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
    [GraphRoute("POST", "/directorySettingTemplates/{directorySettingTemplate-id}/checkMemberObjects")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDirectorySettingTemplateCheckMemberObjects", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.DirectorySettingTemplates.Item.CheckMemberObjects.CheckMemberObjectsPostResponse))]
    public class InvokeMgBetaDirectorySettingTemplateCheckMemberObjectsCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string DirectorySettingTemplateId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string[]? Ids { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(DirectorySettingTemplateId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.DirectorySettingTemplates.Item.CheckMemberObjects.CheckMemberObjectsPostRequestBody();

    if (this.IsParameterBound(nameof(Ids)))
        body.Ids = Ids!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            global::Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.DirectorySettingTemplates.Item.CheckMemberObjects.CheckMemberObjectsPostResponse? result;
            try
            {
                result = client.DirectorySettingTemplates[DirectorySettingTemplateId].CheckMemberObjects.PostAsCheckMemberObjectsPostResponseAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, DirectorySettingTemplateId);
                return;
            }

            WriteObject(result);
        }
    }
}
