#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.BackupRestore.Client;
using Microsoft.Graph.PowerShell.Beta.BackupRestore.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.BackupRestore
{
    [GraphRoute("POST", "/solutions/backupRestore/serviceApps/{serviceApp-id}/deactivate")]
    [Cmdlet(VerbsLifecycle.Invoke, "MgBetaSolutionBackupRestoreServiceAppDeactivate", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.BackupRestore.Client.Models.ServiceApp))]
    public class InvokeMgBetaSolutionBackupRestoreServiceAppDeactivateCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ServiceAppId { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ServiceAppId, "Invoke"))
                return;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.BackupRestore.Client.Models.ServiceApp? result;
            try
            {
                result = client.Solutions.BackupRestore.ServiceApps[ServiceAppId].Deactivate.PostAsync(requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ServiceAppId);
                return;
            }

            WriteObject(result);
        }
    }
}
