#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Financials.Client;
using Microsoft.Graph.PowerShell.Beta.Financials.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Financials
{
    [GraphRoute("GET", "/financials/companies/{company-id}/journals/{journal-id}/journalLines/{journalLine-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaFinancialCompanyJournalLine_Route3")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Financials.Client.Models.JournalLine))]
    public class GetMgBetaFinancialCompanyJournalLine_Route3Command : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string CompanyId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string JournalId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string JournalLineId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        [Alias("Select")]
        public string[]? Property { get; set; }
        [Parameter(Mandatory = false)]
        [Alias("Expand")]
        public string[]? ExpandProperty { get; set; }



        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Financials.Client.Models.JournalLine? result;
            try
            {
                result = client.Financials.Companies[CompanyId].Journals[JournalId].JournalLines[JournalLineId].GetAsync(requestConfiguration =>
                {
                    if (this.IsParameterBound(nameof(Property)))
                        requestConfiguration.QueryParameters.Select = Property;

                    if (this.IsParameterBound(nameof(ExpandProperty)))
                        requestConfiguration.QueryParameters.Expand = ExpandProperty;




        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, JournalLineId);
                return;
            }

            WriteObject(result);
        }
    }
}
