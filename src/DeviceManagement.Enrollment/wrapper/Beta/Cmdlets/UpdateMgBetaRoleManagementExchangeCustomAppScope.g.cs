#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client;
using Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment
{
    [GraphRoute("PATCH", "/roleManagement/exchange/customAppScopes/{customAppScope-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaRoleManagementExchangeCustomAppScope", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.Models.CustomAppScope))]
    public class UpdateMgBetaRoleManagementExchangeCustomAppScopeCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string CustomAppScopeId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public string? Type { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.Models.CustomAppScopeAttributesDictionary? CustomAttributes { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(CustomAppScopeId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.Models.CustomAppScope();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(Type)))
        body.Type = Type;

    if (this.IsParameterBound(nameof(CustomAttributes)))
        body.CustomAttributes = CustomAttributes;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.DeviceManagement.Enrollment.Client.Models.CustomAppScope? result;
            try
            {
                result = client.RoleManagement.Exchange.CustomAppScopes[CustomAppScopeId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, CustomAppScopeId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
