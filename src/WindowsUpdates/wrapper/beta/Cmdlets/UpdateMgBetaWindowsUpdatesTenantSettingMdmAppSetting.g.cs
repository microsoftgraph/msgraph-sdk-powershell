#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client;
using Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.WindowsUpdates
{
    [GraphRoute("PATCH", "/admin/windows/updates/tenantSettings/mdmAppSettings/{mdmAppSetting-mdmAppId}")]
    [Cmdlet(VerbsData.Update, "MgBetaWindowsUpdatesTenantSettingMdmAppSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.MdmAppSetting))]
    public class UpdateMgBetaWindowsUpdatesTenantSettingMdmAppSettingCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string MdmAppSettingMdmAppId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public bool? IsHotpatchEnabled { get; set; }

        [Parameter(Mandatory = false)]
        public string? MdmAppId { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(MdmAppSettingMdmAppId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.MdmAppSetting();

    if (this.IsParameterBound(nameof(IsHotpatchEnabled)))
        body.IsHotpatchEnabled = IsHotpatchEnabled;

    if (this.IsParameterBound(nameof(MdmAppId)))
        body.MdmAppId = MdmAppId;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.MdmAppSetting? result;
            try
            {
                result = client.Admin.Windows.Updates.TenantSettings.MdmAppSettings[MdmAppSettingMdmAppId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, MdmAppSettingMdmAppId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
