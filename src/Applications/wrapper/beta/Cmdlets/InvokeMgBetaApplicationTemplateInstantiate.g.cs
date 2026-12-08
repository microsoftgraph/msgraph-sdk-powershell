#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Applications.Client;
using Microsoft.Graph.PowerShell.Beta.Applications.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Applications
{
    [GraphRoute("POST", "/applicationTemplates/{applicationTemplate-id}/instantiate")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaApplicationTemplateInstantiate", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.ApplicationServicePrincipal))]
    public class InvokeMgBetaApplicationTemplateInstantiateCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ApplicationTemplateId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public string? ServiceManagementReference { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ApplicationTemplateId, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Applications.Client.ApplicationTemplates.Item.Instantiate.InstantiatePostRequestBody();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(ServiceManagementReference)))
        body.ServiceManagementReference = ServiceManagementReference;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.ApplicationServicePrincipal? result;
            try
            {
                result = client.ApplicationTemplates[ApplicationTemplateId].Instantiate.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ApplicationTemplateId);
                return;
            }

            WriteObject(result);
        }
    }
}
