#nullable enable

using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Net.Http;
using Microsoft.Graph.Wrapper.Runtime;
using Microsoft.Graph.PowerShell.Beta.Reports.Client;
using Microsoft.Graph.PowerShell.Beta.Reports.Client.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Microsoft.Graph.PowerShell.Beta.Reports
{
    [GraphRoute("GET", "/reports/authenticationMethods/usersRegisteredByMethod()")]
    [Cmdlet(VerbsCommon.Get, "MgBetaReportAuthenticationMethodUsersRegisteredByMethod")]
    [OutputType(typeof(Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.UserRegistrationMethodSummary))]
    public class GetMgBetaReportAuthenticationMethodUsersRegisteredByMethodCommand : GraphClientCmdlet
    {










        protected override void ProcessRecord()
        {

        var requestAdapter = GetRequestAdapter("beta");
        var client = new ApiClient(requestAdapter);


            Microsoft.Graph.PowerShell.Beta.Reports.Client.Models.UserRegistrationMethodSummary? result;
            try
            {
                result = client.Reports.AuthenticationMethods.UsersRegisteredByMethod.GetAsync(requestConfiguration =>
                {

                        AddRequestHeaders(requestConfiguration.Headers);
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is not PipelineStoppedException && ex is not OperationCanceledException)
            {
                ThrowGraphRequestFailed(ex, null);
                return;
            }

            WriteObject(result);
        }
    }
}
