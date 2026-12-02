#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Users.Client;
using Microsoft.Graph.PowerShell.Beta.Users.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Users
{
    [GraphRoute("PATCH", "/users/{user-id}/settings")]
    [Cmdlet(VerbsData.Update, "MgBetaUserSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Users.Client.Models.UserSettings))]
    public class UpdateMgBetaUserSettingCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public bool? ContributionToContentDiscoveryAsOrganizationDisabled { get; set; }

        [Parameter(Mandatory = false)]
        public bool? ContributionToContentDiscoveryDisabled { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(UserId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Users.Client.Models.UserSettings();

    if (this.IsParameterBound(nameof(ContributionToContentDiscoveryAsOrganizationDisabled)))
        body.ContributionToContentDiscoveryAsOrganizationDisabled = ContributionToContentDiscoveryAsOrganizationDisabled;

    if (this.IsParameterBound(nameof(ContributionToContentDiscoveryDisabled)))
        body.ContributionToContentDiscoveryDisabled = ContributionToContentDiscoveryDisabled;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Users.Client.Models.UserSettings? result;
            try
            {
                result = client.Users[UserId].Settings.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, UserId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
