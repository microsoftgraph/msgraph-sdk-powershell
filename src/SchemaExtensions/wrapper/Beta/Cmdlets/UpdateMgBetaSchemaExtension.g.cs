#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.SchemaExtensions.Client;
using Microsoft.Graph.PowerShell.Beta.SchemaExtensions.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.SchemaExtensions
{
    [GraphRoute("PATCH", "/schemaExtensions/{schemaExtension-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaSchemaExtension", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.SchemaExtensions.Client.Models.SchemaExtension))]
    public class UpdateMgBetaSchemaExtensionCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string SchemaExtensionId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Description { get; set; }

        [Parameter(Mandatory = false)]
        public string? Owner { get; set; }

        [Parameter(Mandatory = false)]
        public string? Status { get; set; }

        [Parameter(Mandatory = false)]
        public string[]? TargetTypes { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.SchemaExtensions.Client.Models.ExtensionSchemaProperty[]? Properties { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(SchemaExtensionId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.SchemaExtensions.Client.Models.SchemaExtension();

    if (this.IsParameterBound(nameof(Description)))
        body.Description = Description;

    if (this.IsParameterBound(nameof(Owner)))
        body.Owner = Owner;

    if (this.IsParameterBound(nameof(Status)))
        body.Status = Status;

    if (this.IsParameterBound(nameof(TargetTypes)))
        body.TargetTypes = TargetTypes!.ToList();

    if (this.IsParameterBound(nameof(Properties)))
        body.Properties = Properties!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.SchemaExtensions.Client.Models.SchemaExtension? result;
            try
            {
                result = client.SchemaExtensions[SchemaExtensionId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, SchemaExtensionId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
