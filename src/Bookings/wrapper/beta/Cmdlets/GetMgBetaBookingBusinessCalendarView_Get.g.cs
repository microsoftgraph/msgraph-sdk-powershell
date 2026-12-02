#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Bookings.Client;
using Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Bookings
{
    [GraphRoute("GET", "/solutions/bookingBusinesses/{bookingBusiness-id}/calendarView/{bookingAppointment-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaBookingBusinessCalendarView_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.BookingAppointment))]
    public class GetMgBetaBookingBusinessCalendarView_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string BookingBusinessId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 1)]
        public string BookingAppointmentId { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 2,
            HelpMessage = "Value for the 'start' query parameter.")]
        [ValidateNotNullOrEmpty]
        public string QueryStart { get; set; } = string.Empty;
        [Parameter(Mandatory = true, Position = 3,
            HelpMessage = "Value for the 'end' query parameter.")]
        [ValidateNotNullOrEmpty]
        public string QueryEnd { get; set; } = string.Empty;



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

            Microsoft.Graph.PowerShell.Beta.Bookings.Client.Models.BookingAppointment? result;
            try
            {
                result = client.Solutions.BookingBusinesses[BookingBusinessId].CalendarView[BookingAppointmentId].GetAsync(requestConfiguration =>
                {
                    if (this.IsParameterBound(nameof(Property)))
                        requestConfiguration.QueryParameters.Select = Property;

                    if (this.IsParameterBound(nameof(ExpandProperty)))
                        requestConfiguration.QueryParameters.Expand = ExpandProperty;

                    requestConfiguration.QueryParameters.Start = QueryStart;
                    requestConfiguration.QueryParameters.End = QueryEnd;



        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, BookingAppointmentId);
                return;
            }

            WriteObject(result);
        }
    }
}
