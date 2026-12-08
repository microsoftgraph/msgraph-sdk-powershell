#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Groups.Client;
using Microsoft.Graph.PowerShell.Beta.Groups.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Groups
{
    [GraphRoute("PATCH", "/groups/{group-id}/onPremisesSyncBehavior")]
    [Cmdlet(VerbsData.Update, "MgBetaGroupOnPremiseSyncBehavior", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Groups.Client.Models.OnPremisesSyncBehavior))]
    public class UpdateMgBetaGroupOnPremiseSyncBehaviorCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GroupId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public bool? IsCloudManaged { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(GroupId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Groups.Client.Models.OnPremisesSyncBehavior();

    if (this.IsParameterBound(nameof(IsCloudManaged)))
        body.IsCloudManaged = IsCloudManaged;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Groups.Client.Models.OnPremisesSyncBehavior? result;
            try
            {
                result = client.Groups[GroupId].OnPremisesSyncBehavior.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, GroupId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
