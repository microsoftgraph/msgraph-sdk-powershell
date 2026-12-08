#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client;
using Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.NetworkAccess
{
    [GraphRoute("GET", "/networkAccess/tls/externalCertificateAuthorityCertificates/{externalCertificateAuthorityCertificate-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaNetworkAccessTlExternalCertificateAuthorityCertificate_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.ExternalCertificateAuthorityCertificate))]
    public class GetMgBetaNetworkAccessTlExternalCertificateAuthorityCertificate_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string ExternalCertificateAuthorityCertificateId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.NetworkAccess.Client.Models.Networkaccess.ExternalCertificateAuthorityCertificate? result;
            try
            {
                result = client.NetworkAccess.Tls.ExternalCertificateAuthorityCertificates[ExternalCertificateAuthorityCertificateId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, ExternalCertificateAuthorityCertificateId);
                return;
            }

            WriteObject(result);
        }
    }
}
