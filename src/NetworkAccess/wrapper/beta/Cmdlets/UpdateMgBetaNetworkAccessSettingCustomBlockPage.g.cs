#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client;
using Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.NetworkAccess
{
    [GraphRoute("PATCH", "/networkAccess/settings/customBlockPage")]
    [Cmdlet(VerbsData.Update, "MgBetaNetworkAccessSettingCustomBlockPage", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.CustomBlockPage))]
    public class UpdateMgBetaNetworkAccessSettingCustomBlockPageCommand : GraphClientCmdlet
    {



        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.BlockPageConfigurationBase? Configuration { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.Status? State { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.CustomBlockPage();


    if (this.IsParameterBound(nameof(Configuration)))
        body.Configuration = Configuration;

    if (this.IsParameterBound(nameof(State)))
        body.State = State;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.CustomBlockPage? result;
            try
            {
                result = client.NetworkAccess.Settings.CustomBlockPage.PatchAsync(body, requestConfiguration =>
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
