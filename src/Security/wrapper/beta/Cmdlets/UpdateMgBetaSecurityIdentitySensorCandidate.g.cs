#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Security.Client;
using Microsoft.Graph.PowerShell.Beta.Security.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Security
{
    [GraphRoute("PATCH", "/security/identities/sensorCandidates/{sensorCandidate-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaSecurityIdentitySensorCandidate", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.SensorCandidate))]
    public class UpdateMgBetaSecurityIdentitySensorCandidateCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string SensorCandidateId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? ComputerDnsName { get; set; }

        [Parameter(Mandatory = false)]
        public string? DomainName { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? LastSeenDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? SenseClientVersion { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.DeviceType?[]? SensorTypes { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(SensorCandidateId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.SensorCandidate();

    if (this.IsParameterBound(nameof(ComputerDnsName)))
        body.ComputerDnsName = ComputerDnsName;

    if (this.IsParameterBound(nameof(DomainName)))
        body.DomainName = DomainName;

    if (this.IsParameterBound(nameof(LastSeenDateTime)))
        body.LastSeenDateTime = LastSeenDateTime;

    if (this.IsParameterBound(nameof(SenseClientVersion)))
        body.SenseClientVersion = SenseClientVersion;

    if (this.IsParameterBound(nameof(SensorTypes)))
        body.SensorTypes = SensorTypes!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.SensorCandidate? result;
            try
            {
                result = client.Security.Identities.SensorCandidates[SensorCandidateId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, SensorCandidateId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
