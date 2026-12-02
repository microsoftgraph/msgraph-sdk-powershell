#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Security.Client;
using Microsoft.Graph.PowerShell.Beta.Security.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Security
{
    [GraphRoute("PATCH", "/security/caseManagement/caseTypeConfigurations/{caseTypeConfiguration-id}/slaPolicies/{slaPolicyDefinition-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaSecurityCaseManagementCaseTypeConfigurationSlaPolicy", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.CaseManagement.SlaPolicyDefinition))]
    public class UpdateMgBetaSecurityCaseManagementCaseTypeConfigurationSlaPolicyCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string CaseTypeConfigurationId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string SlaPolicyDefinitionId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? CreatedBy { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? CreatedDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? LastModifiedBy { get; set; }

        [Parameter(Mandatory = false)]
        public global::System.DateTimeOffset? LastModifiedDateTime { get; set; }

        [Parameter(Mandatory = false)]
        public string? Description { get; set; }

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public bool? IsActive { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.CaseManagement.SlaPolicyCriteriaBlock? ExitCriteria { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.CaseManagement.SlaPolicyCriteriaBlock? PauseCriteria { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.CaseManagement.SlaPolicyRecalculateCondition? RecalculateCondition { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.CaseManagement.SlaPolicyCriteriaBlock? SetCriteria { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.CaseManagement.SlaPolicyTimer[]? Timers { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(SlaPolicyDefinitionId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.CaseManagement.SlaPolicyDefinition();

    if (this.IsParameterBound(nameof(CreatedBy)))
        body.CreatedBy = CreatedBy;

    if (this.IsParameterBound(nameof(CreatedDateTime)))
        body.CreatedDateTime = CreatedDateTime;

    if (this.IsParameterBound(nameof(LastModifiedBy)))
        body.LastModifiedBy = LastModifiedBy;

    if (this.IsParameterBound(nameof(LastModifiedDateTime)))
        body.LastModifiedDateTime = LastModifiedDateTime;

    if (this.IsParameterBound(nameof(Description)))
        body.Description = Description;

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(IsActive)))
        body.IsActive = IsActive;

    if (this.IsParameterBound(nameof(ExitCriteria)))
        body.ExitCriteria = ExitCriteria;

    if (this.IsParameterBound(nameof(PauseCriteria)))
        body.PauseCriteria = PauseCriteria;

    if (this.IsParameterBound(nameof(RecalculateCondition)))
        body.RecalculateCondition = RecalculateCondition;

    if (this.IsParameterBound(nameof(SetCriteria)))
        body.SetCriteria = SetCriteria;

    if (this.IsParameterBound(nameof(Timers)))
        body.Timers = Timers!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Security.Client.Models.Security.CaseManagement.SlaPolicyDefinition? result;
            try
            {
                result = client.Security.CaseManagement.CaseTypeConfigurations[CaseTypeConfigurationId].SlaPolicies[SlaPolicyDefinitionId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, SlaPolicyDefinitionId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
