#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Security.Client;
using Microsoft.Graph.PowerShell.Beta.Security.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Security
{
    [GraphRoute("GET", "/security/secureScoreControlProfiles/{secureScoreControlProfile-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaSecuritySecureScoreControlProfile_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.SecureScoreControlProfile))]
    public class GetMgBetaSecuritySecureScoreControlProfile_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string SecureScoreControlProfileId { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.SecureScoreControlProfile? result;
            try
            {
                result = client.Security.SecureScoreControlProfiles[SecureScoreControlProfileId].GetAsync(requestConfiguration =>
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
                ThrowGraphRequestFailed(ex, SecureScoreControlProfileId);
                return;
            }

            WriteObject(result);
        }
    }
}
