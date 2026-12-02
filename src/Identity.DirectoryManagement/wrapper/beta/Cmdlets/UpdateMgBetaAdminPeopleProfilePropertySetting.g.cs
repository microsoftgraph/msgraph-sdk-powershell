#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement
{
    [GraphRoute("PATCH", "/admin/people/profilePropertySettings/{profilePropertySetting-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaAdminPeopleProfilePropertySetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ProfilePropertySetting))]
    public class UpdateMgBetaAdminPeopleProfilePropertySettingCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ProfilePropertySettingId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public string? Name { get; set; }

        [Parameter(Mandatory = false)]
        public string[]? PrioritizedSourceUrls { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ProfilePropertySettingId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ProfilePropertySetting();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(Name)))
        body.Name = Name;

    if (this.IsParameterBound(nameof(PrioritizedSourceUrls)))
        body.PrioritizedSourceUrls = PrioritizedSourceUrls!.ToList();



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ProfilePropertySetting? result;
            try
            {
                result = client.Admin.People.ProfilePropertySettings[ProfilePropertySettingId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ProfilePropertySettingId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
