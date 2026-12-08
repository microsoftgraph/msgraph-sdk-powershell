#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Sites.Client;
using Microsoft.Graph.PowerShell.Beta.Sites.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Sites
{
    [GraphRoute("PATCH", "/groups/{group-id}/sites/{site-id}/termStore/sets/{set-id}/parentGroup/sets/{set-id1}/children/{term-id}/children/{term-id1}/relations/{relation-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaGroupSiteTermStoreSetParentGroupSetNestedChildRelation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.TermStore.Relation))]
    public class UpdateMgBetaGroupSiteTermStoreSetParentGroupSetNestedChildRelationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GroupId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string SiteId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string SetId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 3)]
        public string SetId1 { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 4)]
        public string TermId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 5)]
        public string TermId1 { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 6)]
        public string RelationId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.TermStore.RelationType? Relationship { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(RelationId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.TermStore.Relation();


    if (this.IsParameterBound(nameof(Relationship)))
        body.Relationship = Relationship;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.TermStore.Relation? result;
            try
            {
                result = client.Groups[GroupId].Sites[SiteId].TermStore.Sets[SetId].ParentGroup.Sets[SetId1].Children[TermId].Children[TermId1].Relations[RelationId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, RelationId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
