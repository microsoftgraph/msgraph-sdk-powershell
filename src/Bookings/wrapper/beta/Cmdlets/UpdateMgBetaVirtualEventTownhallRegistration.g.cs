#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Bookings.Client;
using Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Bookings
{
    [GraphRoute("PATCH", "/solutions/virtualEvents/townhalls/{virtualEventTownhall-id}/registrations/{virtualEventRegistration-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaVirtualEventTownhallRegistration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventRegistration))]
    public class UpdateMgBetaVirtualEventTownhallRegistrationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string VirtualEventTownhallId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string VirtualEventRegistrationId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? CancelationDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? Email { get; set; }

        [Parameter(Mandatory = false)]
        public string? FirstName { get; set; }

        [Parameter(Mandatory = false)]
        public string? LastName { get; set; }

        [Parameter(Mandatory = false)]
        public string? PreferredLanguage { get; set; }

        [Parameter(Mandatory = false)]
        public string? PreferredTimezone { get; set; }

        [Parameter(Mandatory = false)]
        public string? RegistrantVideoOnDemandWebUrl { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? RegistrationDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? UserId { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventExternalRegistrationInformation? ExternalRegistrationInformation { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventRegistrationQuestionAnswer[]? RegistrationQuestionAnswers { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventAttendeeRegistrationStatus? Status { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(VirtualEventRegistrationId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventRegistration();

    if (this.IsParameterBound(nameof(CancelationDateTime)))
        body.CancelationDateTime = CancelationDateTime;

    if (this.IsParameterBound(nameof(Email)))
        body.Email = Email;

    if (this.IsParameterBound(nameof(FirstName)))
        body.FirstName = FirstName;

    if (this.IsParameterBound(nameof(LastName)))
        body.LastName = LastName;

    if (this.IsParameterBound(nameof(PreferredLanguage)))
        body.PreferredLanguage = PreferredLanguage;

    if (this.IsParameterBound(nameof(PreferredTimezone)))
        body.PreferredTimezone = PreferredTimezone;

    if (this.IsParameterBound(nameof(RegistrantVideoOnDemandWebUrl)))
        body.RegistrantVideoOnDemandWebUrl = RegistrantVideoOnDemandWebUrl;

    if (this.IsParameterBound(nameof(RegistrationDateTime)))
        body.RegistrationDateTime = RegistrationDateTime;

    if (this.IsParameterBound(nameof(UserId)))
        body.UserId = UserId;

    if (this.IsParameterBound(nameof(ExternalRegistrationInformation)))
        body.ExternalRegistrationInformation = ExternalRegistrationInformation;

    if (this.IsParameterBound(nameof(RegistrationQuestionAnswers)))
        body.RegistrationQuestionAnswers = RegistrationQuestionAnswers!.ToList();

    if (this.IsParameterBound(nameof(Status)))
        body.Status = Status;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventRegistration? result;
            try
            {
                result = client.Solutions.VirtualEvents.Townhalls[VirtualEventTownhallId].Registrations[VirtualEventRegistrationId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, VirtualEventRegistrationId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
