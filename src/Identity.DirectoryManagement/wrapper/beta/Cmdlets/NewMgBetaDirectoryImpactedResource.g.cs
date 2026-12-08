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
    [GraphRoute("POST", "/directory/impactedResources")]
    [Cmdlet(VerbsCommon.New, "MgBetaDirectoryImpactedResource", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ImpactedResource))]
    public class NewMgBetaDirectoryImpactedResourceCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? AddedDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? ApiUrl { get; set; }

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public string? LastModifiedBy { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? LastModifiedDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? Owner { get; set; }

        [Parameter(Mandatory = false)]
        public string? PortalUrl { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? PostponeUntilDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public int? Rank { get; set; }

        [Parameter(Mandatory = false)]
        public string? RecommendationId { get; set; }

        [Parameter(Mandatory = false)]
        public string? ResourceType { get; set; }

        [Parameter(Mandatory = false)]
        public string? SubjectId { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.KeyValue[]? AdditionalDetails { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.RecommendationStatus? Status { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ImpactedResource();

    if (this.IsParameterBound(nameof(AddedDateTime)))
        body.AddedDateTime = AddedDateTime;

    if (this.IsParameterBound(nameof(ApiUrl)))
        body.ApiUrl = ApiUrl;

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(LastModifiedBy)))
        body.LastModifiedBy = LastModifiedBy;

    if (this.IsParameterBound(nameof(LastModifiedDateTime)))
        body.LastModifiedDateTime = LastModifiedDateTime;

    if (this.IsParameterBound(nameof(Owner)))
        body.Owner = Owner;

    if (this.IsParameterBound(nameof(PortalUrl)))
        body.PortalUrl = PortalUrl;

    if (this.IsParameterBound(nameof(PostponeUntilDateTime)))
        body.PostponeUntilDateTime = PostponeUntilDateTime;

    if (this.IsParameterBound(nameof(Rank)))
        body.Rank = Rank;

    if (this.IsParameterBound(nameof(RecommendationId)))
        body.RecommendationId = RecommendationId;

    if (this.IsParameterBound(nameof(ResourceType)))
        body.ResourceType = ResourceType;

    if (this.IsParameterBound(nameof(SubjectId)))
        body.SubjectId = SubjectId;

    if (this.IsParameterBound(nameof(AdditionalDetails)))
        body.AdditionalDetails = AdditionalDetails!.ToList();

    if (this.IsParameterBound(nameof(Status)))
        body.Status = Status;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.ImpactedResource? result;
            try
            {
                result = client.Directory.ImpactedResources.PostAsync(body, requestConfiguration =>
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
