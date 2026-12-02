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
    [GraphRoute("PATCH", "/admin/people/profileCardProperties/{profileCardProperty-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaAdminPeopleProfileCardProperty", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ProfileCardProperty))]
    public class UpdateMgBetaAdminPeopleProfileCardPropertyCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ProfileCardPropertyId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DirectoryPropertyName { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsVisible { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ProfileCardAnnotation[]? Annotations { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ProfileCardPropertyId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ProfileCardProperty();

    if (this.IsParameterBound(nameof(DirectoryPropertyName)))
        body.DirectoryPropertyName = DirectoryPropertyName;

    if (this.IsParameterBound(nameof(IsVisible)))
        body.IsVisible = IsVisible;

    if (this.IsParameterBound(nameof(Annotations)))
        body.Annotations = Annotations!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ProfileCardProperty? result;
            try
            {
                result = client.Admin.People.ProfileCardProperties[ProfileCardPropertyId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ProfileCardPropertyId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
