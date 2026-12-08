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
    [GraphRoute("PATCH", "/groups/{group-id}/team/primaryChannel/tags/{teamworkChannelTag-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaGroupTeamPrimaryChannelTag", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.TeamworkChannelTag))]
    public class UpdateMgBetaGroupTeamPrimaryChannelTagCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GroupId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string TeamworkChannelTagId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Description { get; set; }

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public int? MemberCount { get; set; }

        [Parameter(Mandatory = false)]
        public string? TeamId { get; set; }

        [Parameter(Mandatory = false)]
        public string? ChannelId { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.TeamworkTagType? TagType { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(TeamworkChannelTagId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.TeamworkChannelTag();

    if (this.IsParameterBound(nameof(Description)))
        body.Description = Description;

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(MemberCount)))
        body.MemberCount = MemberCount;

    if (this.IsParameterBound(nameof(TeamId)))
        body.TeamId = TeamId;

    if (this.IsParameterBound(nameof(ChannelId)))
        body.ChannelId = ChannelId;

    if (this.IsParameterBound(nameof(TagType)))
        body.TagType = TagType;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Teams.Client.Models.TeamworkChannelTag? result;
            try
            {
                result = client.Groups[GroupId].Team.PrimaryChannel.Tags[TeamworkChannelTagId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, TeamworkChannelTagId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
