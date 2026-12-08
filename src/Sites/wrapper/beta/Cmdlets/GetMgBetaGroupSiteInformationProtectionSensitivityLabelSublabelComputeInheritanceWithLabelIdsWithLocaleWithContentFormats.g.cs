#nullable enable

using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Sites.Client;
using Microsoft.Graph.PowerShell.Beta.Sites.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Sites
{
    [GraphRoute("GET", "/groups/{group-id}/sites/{site-id}/informationProtection/sensitivityLabels/{sensitivityLabel-id}/sublabels/computeInheritance(labelIds={labelIds},locale='{locale}',contentFormats={contentFormats})")]
    [Cmdlet(VerbsCommon.Get, "MgBetaGroupSiteInformationProtectionSensitivityLabelSublabelComputeInheritanceWithLabelIdsWithLocaleWithContentFormats")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.SensitivityLabel))]
    public class GetMgBetaGroupSiteInformationProtectionSensitivityLabelSublabelComputeInheritanceWithLabelIdsWithLocaleWithContentFormatsCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string GroupId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string SiteId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2)]
        public string SensitivityLabelId { get; set; } = string.Empty;

        [Parameter(Mandatory = true, Position = 3,
            HelpMessage = "Value for the 'labelIds' parameter of this OData function.")]
        public string LabelIds { get; set; } = string.Empty;

        [Parameter(Mandatory = true, Position = 4,
            HelpMessage = "Value for the 'locale' parameter of this OData function.")]
        public string Locale { get; set; } = string.Empty;

        [Parameter(Mandatory = true, Position = 5,
            HelpMessage = "Value for the 'contentFormats' parameter of this OData function.")]
        public string ContentFormats { get; set; } = string.Empty;








        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", requestAdapter.BaseUrl! },
            { "group%2Did", GroupId },
            { "site%2Did", SiteId },
            { "sensitivityLabel%2Did", SensitivityLabelId },
            { "labelIds", LabelIds },
            { "locale", Locale },
            { "contentFormats", ContentFormats },
        };
        var requestBuilder = new global::Microsoft.Graph.PowerShell.Beta.Sites.Client.Groups.Item.Sites.Item.InformationProtection.SensitivityLabels.Item.Sublabels.ComputeInheritanceWithLabelIdsWithLocaleWithContentFormats.ComputeInheritanceWithLabelIdsWithLocaleWithContentFormatsRequestBuilder(pathParameters, requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Sites.Client.Models.SensitivityLabel? result;
            try
            {
                result = requestBuilder.GetAsync(requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, SensitivityLabelId);
                return;
            }

            WriteObject(result);
        }
    }
}
