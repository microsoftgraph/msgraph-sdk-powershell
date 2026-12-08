#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Applications.Client;
using Microsoft.Graph.PowerShell.Beta.Applications.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Applications
{
    [GraphRoute("PUT", "/applications/{application-id}/synchronization")]
    [Cmdlet(VerbsCommon.Set, "MgBetaApplicationSynchronization", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.Synchronization))]
    public class SetMgBetaApplicationSynchronizationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ApplicationId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.SynchronizationSecretKeyStringValuePair[]? Secrets { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ApplicationId, "Set"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.Synchronization();


    if (this.IsParameterBound(nameof(Secrets)))
        body.Secrets = Secrets!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.Synchronization? result;
            try
            {
                result = client.Applications[ApplicationId].Synchronization.PutAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ApplicationId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
