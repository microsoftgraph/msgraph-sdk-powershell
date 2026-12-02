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
    [GraphRoute("POST", "/admin/windows/updates/tenantSettings/mdmAppSettings")]
    [Cmdlet(VerbsCommon.New, "MgBetaWindowsUpdatesTenantSettingMdmAppSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.WindowsUpdates.Client.Models.WindowsUpdates.MdmAppSetting))]
    public class NewMgBetaWindowsUpdatesTenantSettingMdmAppSettingCommand : GraphClientCmdlet
    {


        [Parameter(Mandatory = false)]
        public bool? IsHotpatchEnabled { get; set; }

        [Parameter(Mandatory = false)]
        public string? MdmAppId { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "New"))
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
                result = client.Admin.Windows.Updates.TenantSettings.MdmAppSettings.PostAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, body);
                return;
            }

            WriteObject(result);
        }
    }
}
