#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Users.Client;
using Microsoft.Graph.PowerShell.Beta.Users.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Users
{
    [GraphRoute("PATCH", "/users/{user-id}/settings/workHoursAndLocations")]
    [Cmdlet(VerbsData.Update, "MgBetaUserSettingWorkHourAndLocation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Users.Client.Models.WorkHoursAndLocationsSetting))]
    public class UpdateMgBetaUserSettingWorkHourAndLocationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;


        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Users.Client.Models.MaxWorkLocationDetails? MaxSharedWorkLocationDetails { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(UserId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Users.Client.Models.WorkHoursAndLocationsSetting();


    if (this.IsParameterBound(nameof(MaxSharedWorkLocationDetails)))
        body.MaxSharedWorkLocationDetails = MaxSharedWorkLocationDetails;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Users.Client.Models.WorkHoursAndLocationsSetting? result;
            try
            {
                result = client.Users[UserId].Settings.WorkHoursAndLocations.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, UserId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
