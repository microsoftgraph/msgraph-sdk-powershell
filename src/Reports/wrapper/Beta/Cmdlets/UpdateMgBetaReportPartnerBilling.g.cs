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
    [GraphRoute("PATCH", "/reports/partners/billing")]
    [Cmdlet(VerbsData.Update, "MgBetaReportPartnerBilling", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.Partners.Billing.Billing))]
    public class UpdateMgBetaReportPartnerBillingCommand : GraphClientCmdlet
    {



        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.Partners.Billing.AzureAggregatedUsage? AggregatedUsage { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.Partners.Billing.BillingReconciliation? Reconciliation { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.Partners.Billing.AzureUsage? Usage { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.Partners.Billing.Billing();


    if (this.IsParameterBound(nameof(AggregatedUsage)))
        body.AggregatedUsage = AggregatedUsage;

    if (this.IsParameterBound(nameof(Reconciliation)))
        body.Reconciliation = Reconciliation;

    if (this.IsParameterBound(nameof(Usage)))
        body.Usage = Usage;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.Partners.Billing.Billing? result;
            try
            {
                result = client.Reports.Partners.Billing.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, null);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
