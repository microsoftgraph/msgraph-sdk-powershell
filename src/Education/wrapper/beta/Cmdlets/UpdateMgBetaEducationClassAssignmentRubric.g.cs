#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Education.Client;
using Microsoft.Graph.PowerShell.Beta.Education.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Education
{
    [GraphRoute("PATCH", "/education/classes/{educationClass-id}/assignments/{educationAssignment-id}/rubric")]
    [Cmdlet(VerbsData.Update, "MgBetaEducationClassAssignmentRubric", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Education.Client.Models.EducationRubric))]
    public class UpdateMgBetaEducationClassAssignmentRubricCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string EducationClassId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string EducationAssignmentId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? DisplayName { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Education.Client.Models.EducationItemBody? Description { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Education.Client.Models.EducationAssignmentGradeType? Grading { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Education.Client.Models.RubricLevel[]? Levels { get; set; }

        [Parameter(Mandatory = false)]
        public Microsoft.Graph.PowerShell.Beta.Education.Client.Models.RubricQuality[]? Qualities { get; set; }






        protected override void ProcessRecord()
        {
            if (!ShouldProcess(EducationAssignmentId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Education.Client.Models.EducationRubric();

    if (this.IsParameterBound(nameof(DisplayName)))
        body.DisplayName = DisplayName;

    if (this.IsParameterBound(nameof(Description)))
        body.Description = Description;

    if (this.IsParameterBound(nameof(Grading)))
        body.Grading = Grading;

    if (this.IsParameterBound(nameof(Levels)))
        body.Levels = Levels!.ToList();

    if (this.IsParameterBound(nameof(Qualities)))
        body.Qualities = Qualities!.ToList();


        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Education.Client.Models.EducationRubric? result;
            try
            {
                result = client.Education.Classes[EducationClassId].Assignments[EducationAssignmentId].Rubric.PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, EducationAssignmentId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
