#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Reports.Client;
using Microsoft.Graph.PowerShell.Beta.Reports.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Reports
{
    [GraphRoute("PATCH", "/admin/reportSettings/sharePoint/apiUsageReportMetrics/{apiUsageReportEnablementStatus-metric}")]
    [Cmdlet(VerbsData.Update, "MgBetaAdminReportSettingSharePointApiUsageReportMetric", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.ApiUsageReportEnablementStatus))]
    public class UpdateMgBetaAdminReportSettingSharePointApiUsageReportMetricCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ApiUsageReportEnablementStatusMetric { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Metric { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.ApiUsageReportOnboardingStatus? OnboardingStatus { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ApiUsageReportEnablementStatusMetric, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.ApiUsageReportEnablementStatus();

    if (this.IsParameterBound(nameof(Metric)))
        body.Metric = Metric;

    if (this.IsParameterBound(nameof(OnboardingStatus)))
        body.OnboardingStatus = OnboardingStatus;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.ApiUsageReportEnablementStatus? result;
            try
            {
                result = client.Admin.ReportSettings.SharePoint.ApiUsageReportMetrics[ApiUsageReportEnablementStatusMetric].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ApiUsageReportEnablementStatusMetric);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
