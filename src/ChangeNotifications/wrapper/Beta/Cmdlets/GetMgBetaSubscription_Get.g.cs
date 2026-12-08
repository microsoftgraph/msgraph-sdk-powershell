#nullable enable

using System;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.ChangeNotifications.Client;
using Microsoft.Graph.PowerShell.Beta.ChangeNotifications.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.ChangeNotifications
{
    [GraphRoute("GET", "/subscriptions/{subscription-id}")]
    [Cmdlet(VerbsCommon.Get, "MgBetaSubscription_Get")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.ChangeNotifications.Client.Models.Subscription))]
    public class GetMgBetaSubscription_GetCommand : GraphClientCmdlet
    {
        [Parameter(Mandatory = true, Position = 0)]
        public string SubscriptionId { get; set; } = string.Empty;



        [Parameter(Mandatory = false)]
        [Alias("Select")]
        public string[]? Property { get; set; }



        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);

            Microsoft.Graph.PowerShell.Beta.ChangeNotifications.Client.Models.Subscription? result;
            try
            {
                result = client.Subscriptions[SubscriptionId].GetAsync(requestConfiguration =>
                {
                    if (this.IsParameterBound(nameof(Property)))
                        requestConfiguration.QueryParameters.Select = Property;




        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, SubscriptionId);
                return;
            }

            WriteObject(result);
        }
    }
}
