#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.PersonalContacts.Client;
using Microsoft.Graph.PowerShell.Beta.PersonalContacts.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.PersonalContacts
{
    [GraphRoute("PATCH", "/users/{user-id}/contacts/{contact-id}/extensions/{extension-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaUserContactExtension", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.PersonalContacts.Client.Models.Extension))]
    public class UpdateMgBetaUserContactExtensionCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string UserId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string ContactId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string ExtensionId { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {
            if (!ShouldProcess(ExtensionId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.PersonalContacts.Client.Models.Extension();




        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.PersonalContacts.Client.Models.Extension? result;
            try
            {
                result = client.Users[UserId].Contacts[ContactId].Extensions[ExtensionId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, ExtensionId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
