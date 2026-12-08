#nullable enable

using System;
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
    [GraphRoute("GET", "/reports/correlations/{identityCorrelation-id}/identities/{correlatedIdentity-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaReportCorrelationIdentity_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.CorrelatedIdentity))]
    public class GetMgBetaReportCorrelationIdentity_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string IdentityCorrelationId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string CorrelatedIdentityId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.CorrelatedIdentity? result;
            try
            {
                result = client.Reports.Correlations[IdentityCorrelationId].Identities[CorrelatedIdentityId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, CorrelatedIdentityId);
                return;
            }

            WriteObject(result);
        }
    }
}
