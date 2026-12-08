#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Search.Client;
using Microsoft.Graph.PowerShell.Beta.Search.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Search
{
    [GraphRoute("PATCH", "/external/industryData/years/{yearTimePeriodDefinition-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaExternalIndustryDataYear", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Search.Client.Models.IndustryData.YearTimePeriodDefinition))]
    public class UpdateMgBetaExternalIndustryDataYearCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string YearTimePeriodDefinitionId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public global::Microsoft.Kiota.Abstractions.Date? EndDate { get; set; }

        [Parameter(Mandatory = false)]
        public global::Microsoft.Kiota.Abstractions.Date? StartDate { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Search.Client.Models.IndustryData.YearReferenceValue? Year { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(YearTimePeriodDefinitionId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Search.Client.Models.IndustryData.YearTimePeriodDefinition();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(EndDate)))
        body.EndDate = EndDate;

    if (this.IsParameterBound(nameof(StartDate)))
        body.StartDate = StartDate;

    if (this.IsParameterBound(nameof(Year)))
        body.Year = Year;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Search.Client.Models.IndustryData.YearTimePeriodDefinition? result;
            try
            {
                result = client.External.IndustryData.Years[YearTimePeriodDefinitionId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, YearTimePeriodDefinitionId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
