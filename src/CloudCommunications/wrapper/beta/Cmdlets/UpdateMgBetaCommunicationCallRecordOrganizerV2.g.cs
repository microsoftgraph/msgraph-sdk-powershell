#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client;
using Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.CloudCommunications
{
    [GraphRoute("PATCH", "/communications/callRecords/{callRecord-id}/organizer_v2")]
    [Cmdlet(VerbsData.Update, "MgBetaCommunicationCallRecordOrganizerV2", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.CallRecords.Organizer))]
    public class UpdateMgBetaCommunicationCallRecordOrganizerV2Command : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string CallRecordId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.CallRecords.AdministrativeUnitInfo[]? AdministrativeUnitInfos { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.CommunicationsIdentitySet? Identity { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(CallRecordId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.CallRecords.Organizer();


    if (this.IsParameterBound(nameof(AdministrativeUnitInfos)))
        body.AdministrativeUnitInfos = AdministrativeUnitInfos!.ToList();

    if (this.IsParameterBound(nameof(Identity)))
        body.Identity = Identity;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.CloudCommunications.Client.Models.CallRecords.Organizer? result;
            try
            {
                result = client.Communications.CallRecords[CallRecordId].Organizer_v2.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, CallRecordId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
