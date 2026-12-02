#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Bookings.Client;
using Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Bookings
{
    [GraphRoute("POST", "/solutions/virtualEvents/townhalls/{virtualEventTownhall-id}/registrationConfiguration/questions")]
    [Cmdlet(VerbsCommon.New, "MgBetaVirtualEventTownhallRegistrationConfigurationQuestion", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventRegistrationQuestionBase))]
    public class NewMgBetaVirtualEventTownhallRegistrationConfigurationQuestionCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string VirtualEventTownhallId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsRequired { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(VirtualEventTownhallId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventRegistrationQuestionBase();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(IsRequired)))
        body.IsRequired = IsRequired;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventRegistrationQuestionBase? result;
            try
            {
                result = client.Solutions.VirtualEvents.Townhalls[VirtualEventTownhallId].RegistrationConfiguration.Questions.PostAsync(body, requestConfiguration =>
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
