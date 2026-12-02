#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Users.Client;
using Microsoft.Graph.PowerShell.Beta.Users.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Users
{
    [GraphRoute("GET", "/users/{user-id}/settings/windows/{windowsSetting-id}/instances/{windowsSettingInstance-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaUserSettingWindowsInstance_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Users.Client.Models.WindowsSettingInstance))]
    public class GetMgBetaUserSettingWindowsInstance_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string WindowsSettingId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string WindowsSettingInstanceId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Users.Client.Models.WindowsSettingInstance? result;
            try
            {
                result = client.Users[UserId].Settings.Windows[WindowsSettingId].Instances[WindowsSettingInstanceId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, WindowsSettingInstanceId);
                return;
            }

            WriteObject(result);
        }
    }
}
