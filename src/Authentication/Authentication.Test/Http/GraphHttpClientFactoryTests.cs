// ------------------------------------------------------------------------------
//  Copyright (c) Microsoft Corporation.  All Rights Reserved.  Licensed under the MIT License.  See License in the project root for license information.
// ------------------------------------------------------------------------------
using Microsoft.Graph.PowerShell.Authentication;
using Microsoft.Graph.PowerShell.Authentication.Core.Http;
using Microsoft.Graph.PowerShell.Authentication.Core.TokenCache;
using Microsoft.Graph.PowerShell.Authentication.Models;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Microsoft.Graph.Authentication.Test.Http
{
    public class GraphHttpClientFactoryTests : IDisposable
    {
        private const int MaxRetry = 2;

        public GraphHttpClientFactoryTests()
        {
            GraphSession.Initialize(() => new GraphSession());
            GraphSession.Instance.InMemoryTokenCache = new InMemoryTokenCache(Encoding.UTF8.GetBytes(MockConstants.DummyAccessToken));
        }

        public void Dispose() => GraphSession.Reset();

        [Fact]
        public void RequestContextShouldNotRetryUnprocessedMutationsOnlyByDefault()
        {
            Assert.False(new RequestContext().RetryUnprocessedMutationsOnly);
        }

        [Fact]
        public async Task PostShouldBeRetriedAfter504ByDefaultAsync()
        {
            var (response, attempts, exception) = await SendAsync(HttpMethod.Post, HttpStatusCode.GatewayTimeout, retryUnprocessedMutationsOnly: false);

            AssertRetriesExhausted(response, exception);
            Assert.Equal(MaxRetry + 1, attempts);
        }

        [Fact]
        public async Task PostShouldNotBeRetriedAfter504WhenRetryUnprocessedMutationsOnlyIsSetAsync()
        {
            var (response, attempts, exception) = await SendAsync(HttpMethod.Post, HttpStatusCode.GatewayTimeout, retryUnprocessedMutationsOnly: true);

            Assert.Null(exception);
            Assert.Equal(HttpStatusCode.GatewayTimeout, response.StatusCode);
            Assert.Equal(1, attempts);
        }

        [Fact]
        public async Task PostShouldBeRetriedAfter503WhenRetryUnprocessedMutationsOnlyIsSetAsync()
        {
            var (response, attempts, exception) = await SendAsync(HttpMethod.Post, HttpStatusCode.ServiceUnavailable, retryUnprocessedMutationsOnly: true);

            AssertRetriesExhausted(response, exception);
            Assert.Equal(MaxRetry + 1, attempts);
        }

        [Fact]
        public async Task GetShouldBeRetriedAfter504WhenRetryUnprocessedMutationsOnlyIsSetAsync()
        {
            var (response, attempts, exception) = await SendAsync(HttpMethod.Get, HttpStatusCode.GatewayTimeout, retryUnprocessedMutationsOnly: true);

            AssertRetriesExhausted(response, exception);
            Assert.Equal(MaxRetry + 1, attempts);
        }

        /// <summary>
        /// Kiota's retry handler throws once it has used up its retries, rather than returning the last response.
        /// </summary>
        private static void AssertRetriesExhausted(HttpResponseMessage response, Exception exception)
        {
            Assert.Null(response);
            Assert.IsType<AggregateException>(exception);
            Assert.Contains("Too many retries", exception.Message);
        }

        private static async Task<(HttpResponseMessage Response, int Attempts, Exception Exception)> SendAsync(HttpMethod method, HttpStatusCode status, bool retryUnprocessedMutationsOnly)
        {
            var authContext = new AuthContext
            {
                AuthType = AuthenticationType.UserProvidedAccessToken,
                ContextScope = ContextScope.Process
            };
            var requestContext = new RequestContext
            {
                MaxRetry = MaxRetry,
                RetryDelay = 0,
                RetryUnprocessedMutationsOnly = retryUnprocessedMutationsOnly
            };
            var transport = new StatusCodeHandler(status);

            using (HttpClient httpClient = GraphHttpClientFactory.Create(authContext, requestContext, trailingHandlers: new[] { transport }))
            using (var request = new HttpRequestMessage(method, "https://graph.microsoft.com/v1.0/me/sendMail"))
            {
                if (method == HttpMethod.Post)
                    request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

                try
                {
                    HttpResponseMessage response = await httpClient.SendAsync(request);
                    return (response, transport.Attempts, null);
                }
                catch (AggregateException exception)
                {
                    return (null, transport.Attempts, exception);
                }
            }
        }

        /// <summary>
        /// Stands in for the network: answers every request with the same status code and counts the attempts.
        /// </summary>
        private sealed class StatusCodeHandler : DelegatingHandler
        {
            private readonly HttpStatusCode statusCode;
            private int attempts;

            public StatusCodeHandler(HttpStatusCode statusCode) => this.statusCode = statusCode;

            public int Attempts => attempts;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Interlocked.Increment(ref attempts);
                return Task.FromResult(new HttpResponseMessage(statusCode) { RequestMessage = request });
            }
        }
    }
}
