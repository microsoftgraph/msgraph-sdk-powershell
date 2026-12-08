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
    [GraphRoute("GET", "/admin/configurationManagement/configurationMonitors/{configurationMonitor-id}/baseline")]
    [Cmdlet(VerbsCommon.Get, "MgBetaAdminConfigurationManagementConfigurationMonitorBaseline")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.ConfigurationBaseline))]
    public class GetMgBetaAdminConfigurationManagementConfigurationMonitorBaselineCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ConfigurationMonitorId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.ConfigurationBaseline? result;
            try
            {
                result = client.Admin.ConfigurationManagement.ConfigurationMonitors[ConfigurationMonitorId].Baseline.GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, ConfigurationMonitorId);
                return;
            }

            WriteObject(result);
        }
    }
}
