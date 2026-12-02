#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Security.Client;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Security
{
    [GraphRoute("PUT", "/security/agenticSecurity/sessions/{investigationSession-id}/outputs/{investigationOutput-id}/content")]
    [Cmdlet(VerbsCommon.Set, "MgBetaSecurityAgenticSecuritySessionOutputContent", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.InvestigationOutput))]
    public class SetMgBetaSecurityAgenticSecuritySessionOutputContentCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string InvestigationSessionId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string InvestigationOutputId { get; set; } = string.Empty;

                [Parameter(Mandatory = true,
                    HelpMessage = "Path to the file whose contents are uploaded.")]
                public string InFile { get; set; } = string.Empty;






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(InvestigationOutputId, "Set"))
                return;

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.InvestigationOutput? result;
            try
            {
                using var content = System.IO.File.OpenRead(InFile);
                result = client.Security.AgenticSecurity.Sessions[InvestigationSessionId].Outputs[InvestigationOutputId].Content.PutAsync(content, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, InvestigationOutputId);
                return;
            }

            WriteObject(result);
        }
    }
}
