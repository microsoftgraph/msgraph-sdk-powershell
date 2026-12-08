#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.BackupRestore.Client;
using Microsoft.Graph.PowerShell.Beta.BackupRestore.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.BackupRestore
{
    [GraphRoute("PATCH", "/solutions/backupRestore/restorePoints/{restorePoint-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaSolutionBackupRestorePoint", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.BackupRestore.Client.Models.RestorePoint))]
    public class UpdateMgBetaSolutionBackupRestorePointCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string RestorePointId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? ExpirationDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? ProtectionDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.BackupRestore.Client.Models.RestorePointTags? Tags { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(RestorePointId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.BackupRestore.Client.Models.RestorePoint();

    if (this.IsParameterBound(nameof(ExpirationDateTime)))
        body.ExpirationDateTime = ExpirationDateTime;

    if (this.IsParameterBound(nameof(ProtectionDateTime)))
        body.ProtectionDateTime = ProtectionDateTime;

    if (this.IsParameterBound(nameof(Tags)))
        body.Tags = Tags;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.BackupRestore.Client.Models.RestorePoint? result;
            try
            {
                result = client.Solutions.BackupRestore.RestorePoints[RestorePointId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, RestorePointId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
