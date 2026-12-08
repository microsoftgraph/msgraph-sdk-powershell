#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment
{
    [GraphRoute("POST", "/deviceManagement/importedWindowsAutopilotDeviceIdentities/import")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaDeviceManagementImportedWindowsAutopilotDeviceIdentityImport", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.DeviceManagement.ImportedWindowsAutopilotDeviceIdentities.Import.ImportPostResponse))]
    public class InvokeMgBetaDeviceManagementImportedWindowsAutopilotDeviceIdentityImportCommand : GraphClientCmdlet
    {



        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.Models.ImportedWindowsAutopilotDeviceIdentity[]? ImportedWindowsAutopilotDeviceIdentities { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(null, "Invoke"))
                return;

            var body = new global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.DeviceManagement.ImportedWindowsAutopilotDeviceIdentities.Import.ImportPostRequestBody();

    if (this.IsParameterBound(nameof(ImportedWindowsAutopilotDeviceIdentities)))
        body.ImportedWindowsAutopilotDeviceIdentities = ImportedWindowsAutopilotDeviceIdentities!.ToList();

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            global::Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.DeviceManagement.ImportedWindowsAutopilotDeviceIdentities.Import.ImportPostResponse? result;
            try
            {
                result = client.DeviceManagement.ImportedWindowsAutopilotDeviceIdentities.Import.PostAsImportPostResponseAsync(body, requestConfiguration =>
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
