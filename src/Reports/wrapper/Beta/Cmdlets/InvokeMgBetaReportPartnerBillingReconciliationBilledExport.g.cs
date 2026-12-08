#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Reports.Client;
using Microsoft.Graph.PowerShell.Beta.Reports.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Reports
{
    [GraphRoute("POST", "/reports/partners/billing/reconciliation/billed/microsoft.graph.partners.billing.export")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaReportPartnerBillingReconciliationBilledExport", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.Partners.Billing.Operation))]
    public class InvokeMgBetaReportPartnerBillingReconciliationBilledExportCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public string? InvoiceId { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.Partners.Billing.AttributeSet? AttributeSet { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Reports.Client.Reports.Partners.Billing.Reconciliation.Billed.MicrosoftGraphPartnersBillingExport.ExportPostRequestBody();

    if (this.IsParameterBound(nameof(InvoiceId)))
        body.InvoiceId = InvoiceId;
    if (this.IsParameterBound(nameof(AttributeSet)))
        body.AttributeSet = AttributeSet;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.Partners.Billing.Operation? result;
            try
            {
                result = client.Reports.Partners.Billing.Reconciliation.Billed.MicrosoftGraphPartnersBillingExport.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, null);
                return;
            }

            WriteObject(result);
        }
    }
}
