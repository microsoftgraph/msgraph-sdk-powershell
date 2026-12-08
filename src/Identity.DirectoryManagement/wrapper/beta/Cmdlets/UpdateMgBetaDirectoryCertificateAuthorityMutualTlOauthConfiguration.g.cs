#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement
{
    [GraphRoute("PATCH", "/directory/certificateAuthorities/mutualTlsOauthConfigurations/{mutualTlsOauthConfiguration-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaDirectoryCertificateAuthorityMutualTlOauthConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.MutualTlsOauthConfiguration))]
    public class UpdateMgBetaDirectoryCertificateAuthorityMutualTlOauthConfigurationCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string MutualTlsOauthConfigurationId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? DeletedDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.CertificateAuthority[]? CertificateAuthorities { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.TlsClientRegistrationMetadata? TlsClientAuthParameter { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(MutualTlsOauthConfigurationId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.MutualTlsOauthConfiguration();

    if (this.IsParameterBound(nameof(DeletedDateTime)))
        body.DeletedDateTime = DeletedDateTime;

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(CertificateAuthorities)))
        body.CertificateAuthorities = CertificateAuthorities!.ToList();

    if (this.IsParameterBound(nameof(TlsClientAuthParameter)))
        body.TlsClientAuthParameter = TlsClientAuthParameter;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.DirectoryManagement.Client.Models.MutualTlsOauthConfiguration? result;
            try
            {
                result = client.Directory.CertificateAuthorities.MutualTlsOauthConfigurations[MutualTlsOauthConfigurationId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, MutualTlsOauthConfigurationId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
