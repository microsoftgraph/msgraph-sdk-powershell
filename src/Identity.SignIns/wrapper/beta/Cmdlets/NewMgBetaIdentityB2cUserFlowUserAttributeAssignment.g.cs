#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client;
using Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Identity.SignIns
{
    [GraphRoute("POST", "/identity/b2cUserFlows/{b2cIdentityUserFlow-id}/userAttributeAssignments")]
    [Cmdlet(VerbsCommon.New, "MgBetaIdentityB2cUserFlowUserAttributeAssignment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.IdentityUserFlowAttributeAssignment))]
    public class NewMgBetaIdentityB2cUserFlowUserAttributeAssignmentCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string B2cIdentityUserFlowId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsOptional { get; set; }

        [Parameter(Mandatory = false)]
        public bool? RequiresVerification { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.UserAttributeValuesItem[]? UserAttributeValues { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.IdentityUserFlowAttributeInputType? UserInputType { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(B2cIdentityUserFlowId, "New"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.IdentityUserFlowAttributeAssignment();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(IsOptional)))
        body.IsOptional = IsOptional;

    if (this.IsParameterBound(nameof(RequiresVerification)))
        body.RequiresVerification = RequiresVerification;

    if (this.IsParameterBound(nameof(UserAttributeValues)))
        body.UserAttributeValues = UserAttributeValues!.ToList();

    if (this.IsParameterBound(nameof(UserInputType)))
        body.UserInputType = UserInputType;


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Identity.SignIns.Client.Models.IdentityUserFlowAttributeAssignment? result;
            try
            {
                result = client.Identity.B2cUserFlows[B2cIdentityUserFlowId].UserAttributeAssignments.PostAsync(body, requestConfiguration =>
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
