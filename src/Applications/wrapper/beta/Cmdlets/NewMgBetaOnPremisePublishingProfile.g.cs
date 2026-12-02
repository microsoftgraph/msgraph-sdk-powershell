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
    [GraphRoute("POST", "/onPremisesPublishingProfiles")]
    [Cmdlet(VerbsCommon.New, "MgBetaOnPremisePublishingProfile", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.OnPremisesPublishingProfile))]
    public class NewMgBetaOnPremisePublishingProfileCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public bool? IsDefaultAccessEnabled { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsEnabled { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.HybridAgentUpdaterConfiguration? HybridAgentUpdaterConfiguration { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.OnPremisesPublishingProfile();

    if (this.IsParameterBound(nameof(IsDefaultAccessEnabled)))
        body.IsDefaultAccessEnabled = IsDefaultAccessEnabled;

    if (this.IsParameterBound(nameof(IsEnabled)))
        body.IsEnabled = IsEnabled;

    if (this.IsParameterBound(nameof(HybridAgentUpdaterConfiguration)))
        body.HybridAgentUpdaterConfiguration = HybridAgentUpdaterConfiguration;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Applications.Client.Models.OnPremisesPublishingProfile? result;
            try
            {
                result = client.OnPremisesPublishingProfiles.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, body);
                return;
            }

            WriteObject(result);
        }
    }
}
