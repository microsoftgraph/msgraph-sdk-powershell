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
    [GraphRoute("POST", "/deviceManagement/reports/retrieveCloudPkiLeafCertificateSummaryReport")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDeviceManagementReportRetrieveCloudPkiLeafCertificateSummaryReport", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(byte[]))]
    public class InvokeMgBetaDeviceManagementReportRetrieveCloudPkiLeafCertificateSummaryReportCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public string? CertificationAuthorityId { get; set; }

        [Parameter(Mandatory = false)]
        public string[]? Select { get; set; }






        [Parameter(Mandatory = false,
            HelpMessage = "Writes the response content to this path instead of returning it as bytes.")]
        public string? OutFile { get; set; }


        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.Reports.Client.DeviceManagement.Reports.RetrieveCloudPkiLeafCertificateSummaryReport.RetrieveCloudPkiLeafCertificateSummaryReportPostRequestBody();

    if (this.IsParameterBound(nameof(CertificationAuthorityId)))
        body.CertificationAuthorityId = CertificationAuthorityId;

    if (this.IsParameterBound(nameof(Select)))
        body.Select = Select!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            System.IO.Stream? result;
            try
            {
                result = client.DeviceManagement.Reports.RetrieveCloudPkiLeafCertificateSummaryReport.PostAsync(body, requestConfiguration =>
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
        {
            using (result)
            {
                if (this.IsParameterBound(nameof(OutFile)))
                {
                    using var file = System.IO.File.Create(OutFile!);
                    result.CopyTo(file);
                }
                else
                {
                    using var buffer = new System.IO.MemoryStream();
                    result.CopyTo(buffer);
                    WriteObject(buffer.ToArray());
                }
            }
        }
        }
    }
}
