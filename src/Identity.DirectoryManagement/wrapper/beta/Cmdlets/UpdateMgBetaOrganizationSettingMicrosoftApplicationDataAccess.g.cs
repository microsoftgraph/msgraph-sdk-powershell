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
    [GraphRoute("PATCH", "/organization/{organization-id}/settings/microsoftApplicationDataAccess")]
    [Cmdlet(VerbsData.Update, "MgBetaOrganizationSettingMicrosoftApplicationDataAccess", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.MicrosoftApplicationDataAccessSettings))]
    public class UpdateMgBetaOrganizationSettingMicrosoftApplicationDataAccessCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string OrganizationId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisabledForGroup { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsEnabledForAllMicrosoftApplications { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(OrganizationId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.MicrosoftApplicationDataAccessSettings();

    if (this.IsParameterBound(nameof(DisabledForGroup)))
        body.DisabledForGroup = DisabledForGroup;

    if (this.IsParameterBound(nameof(IsEnabledForAllMicrosoftApplications)))
        body.IsEnabledForAllMicrosoftApplications = IsEnabledForAllMicrosoftApplications;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.MicrosoftApplicationDataAccessSettings? result;
            try
            {
                result = client.Organization[OrganizationId].Settings.MicrosoftApplicationDataAccess.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, OrganizationId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
