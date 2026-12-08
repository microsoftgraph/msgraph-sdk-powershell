#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.DeviceManagement
{
    [GraphRoute("PATCH", "/deviceManagement/androidManagedStoreAppConfigurationSchemas/{androidManagedStoreAppConfigurationSchema-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaDeviceManagementAndroidManagedStoreAppConfigurationSchema", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidManagedStoreAppConfigurationSchema))]
    public class UpdateMgBetaDeviceManagementAndroidManagedStoreAppConfigurationSchemaCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string AndroidManagedStoreAppConfigurationSchemaId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public byte[]? ExampleJson { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidManagedStoreAppConfigurationSchemaItem[]? NestedSchemaItems { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidManagedStoreAppConfigurationSchemaItem[]? SchemaItems { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(AndroidManagedStoreAppConfigurationSchemaId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidManagedStoreAppConfigurationSchema();

    if (this.IsParameterBound(nameof(ExampleJson)))
        body.ExampleJson = ExampleJson;

    if (this.IsParameterBound(nameof(NestedSchemaItems)))
        body.NestedSchemaItems = NestedSchemaItems!.ToList();

    if (this.IsParameterBound(nameof(SchemaItems)))
        body.SchemaItems = SchemaItems!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.DeviceManagement.Client.Models.AndroidManagedStoreAppConfigurationSchema? result;
            try
            {
                result = client.DeviceManagement.AndroidManagedStoreAppConfigurationSchemas[AndroidManagedStoreAppConfigurationSchemaId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, AndroidManagedStoreAppConfigurationSchemaId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
