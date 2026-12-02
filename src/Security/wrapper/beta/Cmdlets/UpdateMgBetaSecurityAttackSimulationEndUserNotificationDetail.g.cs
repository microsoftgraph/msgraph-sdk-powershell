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
    [GraphRoute("PATCH", "/security/attackSimulation/endUserNotifications/{endUserNotification-id}/details/{endUserNotificationDetail-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaSecurityAttackSimulationEndUserNotificationDetail", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.EndUserNotificationDetail))]
    public class UpdateMgBetaSecurityAttackSimulationEndUserNotificationDetailCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string EndUserNotificationId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string EndUserNotificationDetailId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? EmailContent { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsDefaultLangauge { get; set; }

        [Parameter(Mandatory = false)]
        public string? Language { get; set; }

        [Parameter(Mandatory = false)]
        public string? Locale { get; set; }

        [Parameter(Mandatory = false)]
        public string? Subject { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.EmailIdentity? SentFrom { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(EndUserNotificationDetailId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Security.Client.Models.EndUserNotificationDetail();

    if (this.IsParameterBound(nameof(EmailContent)))
        body.EmailContent = EmailContent;

    if (this.IsParameterBound(nameof(IsDefaultLangauge)))
        body.IsDefaultLangauge = IsDefaultLangauge;

    if (this.IsParameterBound(nameof(Language)))
        body.Language = Language;

    if (this.IsParameterBound(nameof(Locale)))
        body.Locale = Locale;

    if (this.IsParameterBound(nameof(Subject)))
        body.Subject = Subject;

    if (this.IsParameterBound(nameof(SentFrom)))
        body.SentFrom = SentFrom;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.EndUserNotificationDetail? result;
            try
            {
                result = client.Security.AttackSimulation.EndUserNotifications[EndUserNotificationId].Details[EndUserNotificationDetailId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, EndUserNotificationDetailId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
