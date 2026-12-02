#nullable enable

using System;
using System.Linq;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Calendar.Client;
using Microsoft.Graph.PowerShell.Beta.Calendar.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Calendar
{
    [GraphRoute("PATCH", "/places/{place-id}/graph.building/map/footprints/{footprintMap-id}")]
    [Cmdlet(VerbsData.Update, "MgBetaPlaceAsBuildingMapFootprint", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Calendar.Client.Models.FootprintMap))]
    public class UpdateMgBetaPlaceAsBuildingMapFootprintCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string PlaceId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string FootprintMapId { get; set; } = string.Empty;

        [Parameter(Mandatory = false)]
        public string? Properties { get; set; }







        protected override void ProcessRecord()
        {
            if (!ShouldProcess(FootprintMapId, "Update"))
                return;

            var body = new Microsoft.Graph.PowerShell.Beta.Calendar.Client.Models.FootprintMap();

    if (this.IsParameterBound(nameof(Properties)))
        body.Properties = Properties;



        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.Calendar.Client.Models.FootprintMap? result;
            try
            {
                result = client.Places[PlaceId].GraphBuilding.Map.Footprints[FootprintMapId].PatchAsync(body, requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, FootprintMapId);
                return;
            }

            if (result is not null)
                WriteObject(result);
        }
    }
}
