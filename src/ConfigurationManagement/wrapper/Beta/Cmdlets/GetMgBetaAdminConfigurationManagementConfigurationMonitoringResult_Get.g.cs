#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client;
using Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.ConfigurationManagement
{
    [GraphRoute("GET", "/admin/configurationManagement/configurationMonitoringResults/{configurationMonitoringResult-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaAdminConfigurationManagementConfigurationMonitoringResult_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.ConfigurationMonitoringResult))]
    public class GetMgBetaAdminConfigurationManagementConfigurationMonitoringResult_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ConfigurationMonitoringResultId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.ConfigurationMonitoringResult? result;
            try
            {
                result = client.Admin.ConfigurationManagement.ConfigurationMonitoringResults[ConfigurationMonitoringResultId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, ConfigurationMonitoringResultId);
                return;
            }

            WriteObject(result);
        }
    }
}
