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
    [GraphRoute("POST", "/solutions/virtualEvents/townhalls/{virtualEventTownhall-id}/presenters")]
    [Cmdlet(VerbsCommon.New, "MgBetaVirtualEventTownhallPresenter", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventPresenter))]
    public class NewMgBetaVirtualEventTownhallPresenterCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string VirtualEventTownhallId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Email { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.Identity? Identity { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventPresenterDetails? PresenterDetails { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(VirtualEventTownhallId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventPresenter();

    if (this.IsParameterBound(nameof(Email)))
        body.Email = Email;

    if (this.IsParameterBound(nameof(Identity)))
        body.Identity = Identity;

    if (this.IsParameterBound(nameof(PresenterDetails)))
        body.PresenterDetails = PresenterDetails;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.VirtualEventPresenter? result;
            try
            {
                result = client.Solutions.VirtualEvents.Townhalls[VirtualEventTownhallId].Presenters.PostAsync(body, requestConfiguration =>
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
