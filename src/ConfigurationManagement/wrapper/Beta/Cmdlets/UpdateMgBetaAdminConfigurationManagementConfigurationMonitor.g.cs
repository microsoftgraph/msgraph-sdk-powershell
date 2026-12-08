#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client;
using Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.ConfigurationManagement
{
    [GraphRoute("PATCH", "/admin/configurationManagement/configurationMonitors/{configurationMonitor-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaAdminConfigurationManagementConfigurationMonitor", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.ConfigurationMonitor))]
    public class UpdateMgBetaAdminConfigurationManagementConfigurationMonitorCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ConfigurationMonitorId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Description { get; set; }

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.IdentitySet? CreatedBy { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.IdentitySet? LastModifiedBy { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.MonitorMode? Mode { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.OpenComplexDictionaryType? Parameters { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.MonitorStatus? Status { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.ConfigurationBaseline? Baseline { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ConfigurationMonitorId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.ConfigurationMonitor();

    if (this.IsParameterBound(nameof(Description)))
        body.Description = Description;

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(CreatedBy)))
        body.CreatedBy = CreatedBy;

    if (this.IsParameterBound(nameof(LastModifiedBy)))
        body.LastModifiedBy = LastModifiedBy;

    if (this.IsParameterBound(nameof(Mode)))
        body.Mode = Mode;

    if (this.IsParameterBound(nameof(Parameters)))
        body.Parameters = Parameters;

    if (this.IsParameterBound(nameof(Status)))
        body.Status = Status;

    if (this.IsParameterBound(nameof(Baseline)))
        body.Baseline = Baseline;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.ConfigurationManagement.Client.Models.ConfigurationMonitor? result;
            try
            {
                result = client.Admin.ConfigurationManagement.ConfigurationMonitors[ConfigurationMonitorId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ConfigurationMonitorId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
