#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Teams.Client;
using Microsoft.Graph.PowerShell.Beta.Teams.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Teams
{
    [GraphRoute("PATCH", "/teamwork/teamsAppSettings")]
    [Cmdlet(VerbsData.Update, "MgBetaTeamworkTeamAppSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.TeamsAppSettings))]
    public class UpdateMgBetaTeamworkTeamAppSettingCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public bool? AllowUserRequestsForAppAccess { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsChatResourceSpecificConsentEnabled { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsUserPersonalScopeResourceSpecificConsentEnabled { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.CustomAppSettings? CustomAppSettings { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.TeamsAppSettings();

    if (this.IsParameterBound(nameof(AllowUserRequestsForAppAccess)))
        body.AllowUserRequestsForAppAccess = AllowUserRequestsForAppAccess;

    if (this.IsParameterBound(nameof(IsChatResourceSpecificConsentEnabled)))
        body.IsChatResourceSpecificConsentEnabled = IsChatResourceSpecificConsentEnabled;

    if (this.IsParameterBound(nameof(IsUserPersonalScopeResourceSpecificConsentEnabled)))
        body.IsUserPersonalScopeResourceSpecificConsentEnabled = IsUserPersonalScopeResourceSpecificConsentEnabled;

    if (this.IsParameterBound(nameof(CustomAppSettings)))
        body.CustomAppSettings = CustomAppSettings;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.TeamsAppSettings? result;
            try
            {
                result = client.Teamwork.TeamsAppSettings.PatchAsync(body, requestConfiguration =>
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
