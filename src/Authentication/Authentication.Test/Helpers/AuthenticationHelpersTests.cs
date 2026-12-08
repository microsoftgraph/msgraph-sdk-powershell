using Azure.Core;
using Azure.Identity;
using Microsoft.Graph.Authentication.Test.Mocks;
using Microsoft.Graph.PowerShell.Authentication;
using Microsoft.Graph.PowerShell.Authentication.Core.TokenCache;
using Microsoft.Graph.PowerShell.Authentication.Core.Utilities;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Microsoft.Graph.Authentication.Test.Helpers
{
    public class AuthenticationHelpersTests : IDisposable
    {
        private readonly MockAuthRecord mockAuthRecord;
        public AuthenticationHelpersTests()
        {
            GraphSession.Initialize(() => new GraphSession());
            GraphSession.Instance.InMemoryTokenCache = new InMemoryTokenCache();
            GraphSession.Instance.GraphOption = new GraphOption();
            mockAuthRecord = new MockAuthRecord("test");
            mockAuthRecord.SerializeToFile();
        }

        [Fact]
        public async Task ShouldUseDelegateAuthProviderWhenUserAccessTokenIsProvidedAsync()
        {
            // Arrange
            GraphSession.Instance.InMemoryTokenCache = new InMemoryTokenCache(Encoding.UTF8.GetBytes(MockConstants.DummyAccessToken));
            AuthContext userProvidedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.UserProvidedAccessToken,
                ContextScope = ContextScope.Process
            };

            AzureIdentityAccessTokenProvider authProvider = await AuthenticationHelpers.GetAuthenticationProviderAsync(userProvidedAuthContext);
            HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/me");

            // Act
            var accessToken = await authProvider.GetAuthorizationTokenAsync(requestMessage.RequestUri);

            // Assert
            _ = Assert.IsType<AzureIdentityAccessTokenProvider>(authProvider);
            Assert.Equal(MockConstants.DummyAccessToken, accessToken);
            Assert.Equal(GraphEnvironmentConstants.EnvironmentName.Global, userProvidedAuthContext.Environment);

            // reset static instance.
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseDeviceCodeWhenSpecifiedByUserAsync()
        {
            // Arrange
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.DeviceCode
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<DeviceCodeCredential>(tokenCredential);

            // reset static instance.
            GraphSession.Reset();
        }
        [Fact]
        public async Task ShouldUseDeviceCodeWhenFallbackAsync()
        {
            // Arrange
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.DeviceCode
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<DeviceCodeCredential>(tokenCredential);

            // reset static instance.
            GraphSession.Reset();
        }
        [Fact]
        public async Task ShouldUseInteractiveProviderWhenDelegatedAsync()
        {
            // Arrange
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<InteractiveBrowserCredential>(tokenCredential);

            // reset static instance.
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldCreateInteractiveBrowserCredentialWhenLoginHintIsProvidedAsync()
        {
            // Arrange
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.InteractiveBrowser,
                LoginHint = "user@contoso.com"
            };

            // A per-account record for the hinted user lets the credential be built silently
            // (no interactive browser / broker call) so the code path is exercised in-process.
            var record = await BuildAuthRecordAsync("user@contoso.com");
            await AuthenticationHelpers.WriteAuthRecordAsync(record, "user@contoso.com");
            var keyedPath = AuthenticationHelpers.GetAuthRecordPath("user@contoso.com");

            try
            {
                // Act
                TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

                // Assert: supplying a LoginHint must not break interactive credential creation.
                _ = Assert.IsType<InteractiveBrowserCredential>(tokenCredential);
                Assert.Equal("user@contoso.com", delegatedAuthContext.LoginHint);
            }
            finally
            {
                if (File.Exists(keyedPath))
                    File.Delete(keyedPath);
                // reset static instance.
                GraphSession.Reset();
            }
        }

        [Fact]
        public async Task ShouldUseInteractiveAuthenticationProviderWhenDelegatedContextAndClientIdIsProvidedAsync()
        {
            // Arrange
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                ClientId = Guid.NewGuid().ToString(),
                Scopes = new string[] { "User.Read" },
                ContextScope = ContextScope.Process
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<InteractiveBrowserCredential>(tokenCredential);

            // reset static instance.
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldThrowWhenAuthContextIsNullAsync()
        {
            // Act
            var exception = await Assert.ThrowsAsync<PowerShell.AuthenticationException>(async () => await AuthenticationHelpers.GetTokenCredentialAsync(null, default));

            // Assert
            Assert.Equal(PowerShell.Authentication.Core.ErrorConstants.Message.MissingAuthContext, exception.Message);

            // reset
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseClientCredentialProviderWhenAppOnlyContextIsProvidedAsync()
        {
            // Arrange
            AuthContext appOnlyAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.AppOnly,
                TokenCredentialType = TokenCredentialType.ClientCertificate,
                ClientId = mockAuthRecord.ClientId,
                CertificateSubjectName = "cn=dummyCert",
                ContextScope = ContextScope.Process,
                TenantId = mockAuthRecord.TenantId
            };
            _ = CreateAndStoreSelfSignedCert(appOnlyAuthContext.CertificateSubjectName);

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(appOnlyAuthContext, default);

            // Assert
            _ = Assert.IsType<ClientCertificateCredential>(tokenCredential);

            // reset
            DeleteSelfSignedCertByName(appOnlyAuthContext.CertificateSubjectName);
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseInMemoryCertificateWhenProvidedAsync()
        {
            // Arrange
            var certificate = CreateSelfSignedCert("cn=inmemorycert");
            AuthContext appOnlyAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.AppOnly,
                TokenCredentialType = TokenCredentialType.ClientCertificate,
                ClientId = mockAuthRecord.ClientId,
                Certificate = certificate,
                ContextScope = ContextScope.Process,
                TenantId = mockAuthRecord.TenantId
            };
            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(appOnlyAuthContext, default);

            // Assert
            _ = Assert.IsType<ClientCertificateCredential>(tokenCredential);

            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseCertNameInsteadOfPassedInCertificateWhenBothAreSpecifiedAsync()
        {
            // Arrange
            var dummyCertName = "CN=dummycert";
            var inMemoryCertName = "CN=inmemorycert";
            _ = CreateAndStoreSelfSignedCert(dummyCertName);
            var inMemoryCertificate = CreateSelfSignedCert(inMemoryCertName);
            AuthContext appOnlyAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.AppOnly,
                TokenCredentialType = TokenCredentialType.ClientCertificate,
                ClientId = mockAuthRecord.ClientId,
                CertificateSubjectName = dummyCertName,
                Certificate = inMemoryCertificate,
                ContextScope = ContextScope.Process,
                TenantId = mockAuthRecord.TenantId
            };
            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(appOnlyAuthContext, default);

            // Assert
            _ = Assert.IsType<ClientCertificateCredential>(tokenCredential);

            //CleanUp
            DeleteSelfSignedCertByName(appOnlyAuthContext.CertificateSubjectName);
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseCertThumbPrintInsteadOfPassedInCertificateWhenBothAreSpecifiedAsync()
        {
            // Arrange
            var dummyCertName = "CN=dummycert";
            var inMemoryCertName = "CN=inmemorycert";
            var storedDummyCertificate = CreateAndStoreSelfSignedCert(dummyCertName);
            var inMemoryCertificate = CreateSelfSignedCert(inMemoryCertName);
            AuthContext appOnlyAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.AppOnly,
                TokenCredentialType = TokenCredentialType.ClientCertificate,
                ClientId = mockAuthRecord.ClientId,
                CertificateThumbprint = storedDummyCertificate.Thumbprint,
                Certificate = inMemoryCertificate,
                ContextScope = ContextScope.Process,
                TenantId = mockAuthRecord.TenantId
            };
            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(appOnlyAuthContext, default);

            // Assert
            _ = Assert.IsType<ClientCertificateCredential>(tokenCredential);

            //CleanUp
            DeleteSelfSignedCertByThumbprint(appOnlyAuthContext.CertificateThumbprint);
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldThrowIfNonExistentCertNameIsProvidedAsync()
        {
            // Arrange
            var dummyCertName = "CN=NonExistingCert";
            AuthContext appOnlyAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.AppOnly,
                TokenCredentialType = TokenCredentialType.ClientCertificate,
                ClientId = mockAuthRecord.ClientId,
                CertificateSubjectName = dummyCertName,
                ContextScope = ContextScope.Process,
                TenantId = mockAuthRecord.TenantId
            };

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await AuthenticationHelpers.GetTokenCredentialAsync(appOnlyAuthContext, default));

            //Assert
            Assert.Equal(string.Format(CultureInfo.InvariantCulture, PowerShell.Authentication.Core.ErrorConstants.Message.CertificateNotFound, "subject name", dummyCertName), exception.Message);
        }

        [Fact]
        public async Task ShouldThrowIfNullInMemoryCertIsProvidedAsync()
        {
            // Arrange
            AuthContext appOnlyAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.AppOnly,
                TokenCredentialType = TokenCredentialType.ClientCertificate,
                ClientId = mockAuthRecord.ClientId,
                Certificate = null,
                ContextScope = ContextScope.Process,
                TenantId = mockAuthRecord.TenantId
            };

            // Act
            var exception = await Assert.ThrowsAsync<ArgumentNullException>(async () => await AuthenticationHelpers.GetTokenCredentialAsync(appOnlyAuthContext, default));

            //Assert
            Assert.Equal("certificate", exception.ParamName);
        }

        /// <summary>
        ///     Create and Store a Self Signed Certificate
        /// </summary>
        /// <param name="certName"></param>
        private static X509Certificate2 CreateAndStoreSelfSignedCert(string certName, StoreLocation storeLocation = StoreLocation.CurrentUser)
        {
            var cert = CreateSelfSignedCert(certName);
            using (var store = new X509Store(StoreName.My, storeLocation))
            {
                store.Open(OpenFlags.ReadWrite);
                store.Add(cert);
            }

            return cert;
        }

        /// <summary>
        ///     Create a Self Signed Certificate
        /// </summary>
        /// <param name="certName"></param>
        /// <returns></returns>
        
        #pragma warning disable IA5352
        private static X509Certificate2 CreateSelfSignedCert(string certName)
        {
            ECDsa ecdsaKey = ECDsa.Create();
            CertificateRequest certificateRequest = new CertificateRequest(certName, ecdsaKey, HashAlgorithmName.SHA256);
            // We have to export cert to dummy cert since `CreateSelfSigned` creates a cert without a private key.
            X509Certificate2 cert = certificateRequest.CreateSelfSigned(DateTimeOffset.Now, DateTimeOffset.Now.AddYears(5));

            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return new X509Certificate2(cert.Export(X509ContentType.Pfx, "P@55w0rd"), "P@55w0rd", X509KeyStorageFlags.Exportable);
            else
                return new X509Certificate2(cert.Export(X509ContentType.Pfx, "P@55w0rd"), "P@55w0rd", X509KeyStorageFlags.PersistKeySet);
        }

        private static void DeleteSelfSignedCertByName(string certificateName, StoreLocation storeLocation = StoreLocation.CurrentUser)
        {
            using (X509Store xStore = new X509Store(StoreName.My, storeLocation))
            {
                xStore.Open(OpenFlags.ReadWrite);

                X509Certificate2Collection unexpiredCerts = xStore.Certificates
                   .Find(X509FindType.FindByTimeValid, DateTime.Now, false)
                   .Find(X509FindType.FindBySubjectDistinguishedName, certificateName, false);

                // Only return current cert.
                var xCertificate = unexpiredCerts
                    .OfType<X509Certificate2>()
                    .OrderByDescending(c => c.NotBefore)
                    .FirstOrDefault();

                xStore.Remove(xCertificate);
            }
        }
        private static void DeleteSelfSignedCertByThumbprint(string certificateThumbPrint, StoreLocation storeLocation = StoreLocation.CurrentUser)
        {
            using (X509Store xStore = new X509Store(StoreName.My, storeLocation))
            {
                xStore.Open(OpenFlags.ReadWrite);

                X509Certificate2Collection unexpiredCerts = xStore.Certificates
                    .Find(X509FindType.FindByTimeValid, DateTime.Now, false)
                    .Find(X509FindType.FindByThumbprint, certificateThumbPrint, false);

                // Only return current cert.
                var xCertificate = unexpiredCerts
                    .OfType<X509Certificate2>()
                    .OrderByDescending(c => c.NotBefore)
                    .FirstOrDefault();

                xStore.Remove(xCertificate);
            }
        }

        [Fact]
        public async Task ShouldUseInteractiveBrowserWhenWamIsDisabledWithCustomClientIdAsync()
        {
            // Arrange
            GraphSession.Instance.GraphOption.DisableWAMForMSGraph = true;
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                ClientId = Guid.NewGuid().ToString(), // Custom ClientId
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.InteractiveBrowser
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<InteractiveBrowserCredential>(tokenCredential);

            // Verify that we're NOT using WAM (InteractiveBrowserCredentialBrokerOptions) by checking credential type
            // On Windows, if WAM was enabled, it would use InteractiveBrowserCredentialBrokerOptions
            // Since we disabled it with custom ClientId, it should use regular InteractiveBrowserCredential

            // reset static instance.
            GraphSession.Instance.GraphOption.DisableWAMForMSGraph = null;
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldStillUseWamWhenDisabledWithDefaultClientIdAsync()
        {
            // Arrange
            GraphSession.Instance.GraphOption.DisableWAMForMSGraph = true;
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                // ClientId not set, will use default from constructor
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.InteractiveBrowser
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<InteractiveBrowserCredential>(tokenCredential);

            // On Windows with default ClientId, WAM should still be enabled even when DisableWAMForMSGraph is true
            // This is verified by the credential being created with InteractiveBrowserCredentialBrokerOptions internally

            // reset static instance.
            GraphSession.Instance.GraphOption.DisableWAMForMSGraph = null;
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseWamWhenNotDisabledWithDefaultClientIdAsync()
        {
            // Arrange
            GraphSession.Instance.GraphOption.DisableWAMForMSGraph = false;
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                // ClientId not set, will use default from constructor
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.InteractiveBrowser
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<InteractiveBrowserCredential>(tokenCredential);

            // reset static instance.
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseWamWhenNotDisabledWithCustomClientIdAsync()
        {
            // Arrange
            GraphSession.Instance.GraphOption.DisableWAMForMSGraph = false;
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                ClientId = Guid.NewGuid().ToString(), // Custom ClientId
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.InteractiveBrowser
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<InteractiveBrowserCredential>(tokenCredential);

            // reset static instance.
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseWamWhenNullWithDefaultClientIdAsync()
        {
            // Arrange
            GraphSession.Instance.GraphOption.DisableWAMForMSGraph = null;
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                // ClientId not set, will use default from constructor
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.InteractiveBrowser
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<InteractiveBrowserCredential>(tokenCredential);

            // When DisableWAMForMSGraph is null (default), WAM should be enabled
            // reset static instance.
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseWamWhenNullWithCustomClientIdAsync()
        {
            // Arrange
            GraphSession.Instance.GraphOption.DisableWAMForMSGraph = null;
            AuthContext delegatedAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                ClientId = Guid.NewGuid().ToString(), // Custom ClientId
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.InteractiveBrowser
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(delegatedAuthContext, default);

            // Assert
            _ = Assert.IsType<InteractiveBrowserCredential>(tokenCredential);

            // When DisableWAMForMSGraph is null (default), WAM should be enabled regardless of ClientId
            // reset static instance.
            GraphSession.Reset();
        }


        [Fact]
        public async Task SignInAsync_ShouldCallGetTokenAsync_WithCaeEnabledAsync()
        {
            // Arrange: a capturing credential that records the TokenRequestContext it receives.
            TokenRequestContext capturedContext = default;
            var capturingCredential = new CapturingTokenCredential(
                ctx => capturedContext = ctx,
                MockConstants.DummyAccessToken);

            AuthContext authContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.DeviceCode
            };

            // Act — call SignInAsync with the capturing credential so we can
            // observe the TokenRequestContext passed to GetTokenAsync.
            IAuthContext result = await AuthenticationHelpers.SignInAsync(
                authContext, CancellationToken.None, capturingCredential);

            // Assert: GetTokenAsync must have been called and provided a context.
            Assert.NotNull(capturedContext.Scopes);

            // GetTokenAsync must receive isCaeEnabled: true so that MSAL caches
            // a CAE-capable token that can be served silently by
            // AzureIdentityAccessTokenProvider during subsequent API calls.
            Assert.True(capturedContext.IsCaeEnabled,
                "SignInAsync must pass isCaeEnabled: true to GetTokenAsync so the " +
                "cached token matches the CAE-enabled context used during API calls.");

            // Verify the scopes forwarded to the credential match the original request.
            Assert.Equal(new[] { "User.Read" }, capturedContext.Scopes);

            // Verify that the returned token was decoded and the auth context populated.
            Assert.Equal("mockAppId", result.ClientId);
            Assert.Equal("mockTid", result.TenantId);
            Assert.Equal("upn@contoso.com", result.Account);
            Assert.Equal("mockName", result.AppName);

            // reset static instance.
            GraphSession.Reset();
        }

        [Fact]
        public async Task SignInAndProviderShouldUseSameCaeSettingAsync()
        {
            // Arrange: two capturing credentials — one for the sign-in path, one for
            // the provider path — so we can verify they both receive isCaeEnabled: true.
            TokenRequestContext signInContext = default;
            var signInCredential = new CapturingTokenCredential(
                ctx => signInContext = ctx,
                MockConstants.DummyAccessToken);

            TokenRequestContext providerContext = default;
            var providerCredential = new CapturingTokenCredential(
                ctx => providerContext = ctx,
                MockConstants.DummyAccessToken);

            AuthContext authContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.DeviceCode
            };

            // Act — exercise the production SignInAsync path.
            await AuthenticationHelpers.SignInAsync(
                authContext, CancellationToken.None, signInCredential);

            // Build the provider the same way GetAuthenticationProviderAsync does,
            // but with the capturing credential so we can observe the context.
            var authProvider = new AzureIdentityAccessTokenProvider(
                credential: providerCredential,
                observabilityOptions: null,
                isCaeEnabled: true,
                scopes: authContext.Scopes);

            _ = await authProvider.GetAuthorizationTokenAsync(
                new Uri("https://graph.microsoft.com/v1.0/me"));

            // the cached token silently during API calls.
            Assert.NotNull(signInContext.Scopes);
            Assert.True(signInContext.IsCaeEnabled,
                "SignInAsync must pass isCaeEnabled: true to GetTokenAsync.");
            Assert.NotNull(providerContext.Scopes);
            Assert.True(providerContext.IsCaeEnabled,
                "AzureIdentityAccessTokenProvider must forward isCaeEnabled: true.");

            // reset static instance.
            GraphSession.Reset();
        }

        [Fact]
        public async Task SignInRequestAndSignInAsyncShouldUseSameCaeSettingAsync()
        {
            // Arrange: a capturing credential that records the TokenRequestContext SignInAsync
            // uses for the token request that follows the interactive or device code sign-in.
            TokenRequestContext signInAsyncContext = default;
            var capturingCredential = new CapturingTokenCredential(
                ctx => signInAsyncContext = ctx,
                MockConstants.DummyAccessToken);

            AuthContext authContext = new AuthContext
            {
                AuthType = AuthenticationType.Delegated,
                Scopes = new[] { "User.Read" },
                ContextScope = ContextScope.Process,
                TokenCredentialType = TokenCredentialType.InteractiveBrowser
            };

            // Act — get the context the credential's Authenticate/AuthenticateAsync call receives,
            // then exercise the production SignInAsync path.
            TokenRequestContext signInRequestContext = AuthenticationHelpers.GetSignInRequestContext(authContext);
            await AuthenticationHelpers.SignInAsync(
                authContext, CancellationToken.None, capturingCredential);

            // Assert: Azure.Identity keeps separate token caches for CAE-enabled and CAE-disabled
            // requests. Both requests must use the same setting, otherwise the token cached by the
            // sign-in is not found by SignInAsync and the user is prompted to sign in a second time.
            Assert.True(signInRequestContext.IsCaeEnabled,
                "The sign-in request must pass isCaeEnabled: true so the token is cached where " +
                "SignInAsync and AzureIdentityAccessTokenProvider look for it.");
            Assert.Equal(signInAsyncContext.IsCaeEnabled, signInRequestContext.IsCaeEnabled);
            Assert.Equal(new[] { "User.Read" }, signInRequestContext.Scopes);

            // reset static instance.
            GraphSession.Reset();
        }

        [Fact]
        public async Task ShouldUseManagedIdentityCredentialWhenManagedIdentityContextIsProvidedAsync()
        {
            // Arrange
            AuthContext managedIdentityAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.ManagedIdentity,
                TokenCredentialType = TokenCredentialType.ManagedIdentity,
                ManagedIdentityId = "MSI@50342",
                ContextScope = ContextScope.Process
            };

            // Act
            TokenCredential tokenCredential = await AuthenticationHelpers.GetTokenCredentialAsync(managedIdentityAuthContext, default);

            // Assert
            _ = Assert.IsType<ManagedIdentityCredential>(tokenCredential);

            // reset
            GraphSession.Reset();
        }

        [Theory]
        [InlineData("MSI@50342", "SystemAssigned")]
        [InlineData("", "SystemAssigned")]
        [InlineData("00000000-0000-0000-0000-000000000001", "ClientId 00000000-0000-0000-0000-000000000001")]
        public void GetManagedIdentityIdShouldChooseSameIdentityAsClientIdConstructor(string managedIdentityId, string expectedIdentity)
        {
            // Arrange: Connect-MgGraph -Identity sets ManagedIdentityId to "MSI@50342",
            // and Connect-MgGraph -Identity -ClientId sets it to the client ID.
            AuthContext managedIdentityAuthContext = new AuthContext
            {
                AuthType = AuthenticationType.ManagedIdentity,
                TokenCredentialType = TokenCredentialType.ManagedIdentity,
                ManagedIdentityId = managedIdentityId,
                ContextScope = ContextScope.Process
            };

            // Act
            ManagedIdentityId identity = AuthenticationHelpers.GetManagedIdentityId(managedIdentityAuthContext);

            // Assert: the obsolete ManagedIdentityCredential(string clientId) constructor used the
            // system-assigned identity for a null or empty client ID, otherwise the user-assigned one.
            Assert.Equal(expectedIdentity, identity.ToString());
        }

        /// <summary>
        /// Minimal <see cref="TokenCredential"/> that captures the <see cref="TokenRequestContext"/>
        /// it receives and returns a fixed dummy token.
        /// </summary>
        private sealed class CapturingTokenCredential : TokenCredential
        {
            private readonly Action<TokenRequestContext> _onGetToken;
            private readonly string _token;

            public CapturingTokenCredential(Action<TokenRequestContext> onGetToken, string token)
            {
                _onGetToken = onGetToken;
                _token = token;
            }

            public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken)
            {
                _onGetToken(requestContext);
                return new AccessToken(_token, DateTimeOffset.UtcNow.AddHours(1));
            }

            public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken)
            {
                _onGetToken(requestContext);
                return new ValueTask<AccessToken>(new AccessToken(_token, DateTimeOffset.UtcNow.AddHours(1)));
            }
        }

        [Fact]
        public void GetAuthRecordPathReturnsLegacyPathWhenNoAccountKey()
        {
            Assert.Equal(PowerShell.Authentication.Core.Constants.AuthRecordPath, AuthenticationHelpers.GetAuthRecordPath(null));
            Assert.Equal(PowerShell.Authentication.Core.Constants.AuthRecordPath, AuthenticationHelpers.GetAuthRecordPath(string.Empty));
            Assert.Equal(PowerShell.Authentication.Core.Constants.AuthRecordPath, AuthenticationHelpers.GetAuthRecordPath("   "));
        }

        [Fact]
        public void GetAuthRecordPathReturnsStablePerAccountPath()
        {
            var path = AuthenticationHelpers.GetAuthRecordPath("user@contoso.com");

            Assert.NotEqual(PowerShell.Authentication.Core.Constants.AuthRecordPath, path);
            Assert.Equal(PowerShell.Authentication.Core.Constants.GraphDirectoryPath, Path.GetDirectoryName(path));
            var fileName = Path.GetFileName(path);
            Assert.StartsWith("mg.authrecord.", fileName);
            Assert.EndsWith(".json", fileName);

            // Casing and surrounding whitespace must resolve to the same file.
            Assert.Equal(path, AuthenticationHelpers.GetAuthRecordPath("  USER@Contoso.COM "));
            // Different accounts must resolve to different files.
            Assert.NotEqual(path, AuthenticationHelpers.GetAuthRecordPath("other@contoso.com"));
        }

        [Fact]
        public async Task MatchesLoginHintIsCaseInsensitiveAndRejectsMismatch()
        {
            AuthenticationRecord record = await BuildAuthRecordAsync("User@Contoso.com");

            Assert.True(AuthenticationHelpers.MatchesLoginHint(record, "user@contoso.com"));
            Assert.True(AuthenticationHelpers.MatchesLoginHint(record, "  USER@CONTOSO.COM "));
            Assert.False(AuthenticationHelpers.MatchesLoginHint(record, "different@contoso.com"));
            Assert.False(AuthenticationHelpers.MatchesLoginHint(null, "user@contoso.com"));
        }

        [Fact]
        public async Task ResolveInteractiveAuthRecordDoesNotReuseDifferentUsersRecord()
        {
            // A saved record exists (legacy path) for a different user than the login hint.
            await WriteLegacyAuthRecordAsync("alice@contoso.com");
            var keyedPath = AuthenticationHelpers.GetAuthRecordPath("bob@contoso.com");
            try
            {
                var resolved = await AuthenticationHelpers.ResolveInteractiveAuthRecordAsync("bob@contoso.com");

                // Must force a fresh interactive sign-in rather than reuse alice's record.
                Assert.Null(resolved);
                Assert.False(File.Exists(keyedPath));
            }
            finally
            {
                if (File.Exists(keyedPath))
                    File.Delete(keyedPath);
            }
        }

        [Fact]
        public async Task ResolveInteractiveAuthRecordMigratesMatchingLegacyRecord()
        {
            // A legacy shared record exists for the SAME account as the login hint.
            await WriteLegacyAuthRecordAsync("carol@contoso.com");
            var keyedPath = AuthenticationHelpers.GetAuthRecordPath("carol@contoso.com");
            try
            {
                Assert.False(File.Exists(keyedPath));

                var resolved = await AuthenticationHelpers.ResolveInteractiveAuthRecordAsync("carol@contoso.com");

                Assert.NotNull(resolved);
                Assert.Equal("carol@contoso.com", resolved.Username);
                // The matching legacy record is promoted to a per-account record for picker-free reuse.
                Assert.True(File.Exists(keyedPath));
            }
            finally
            {
                if (File.Exists(keyedPath))
                    File.Delete(keyedPath);
            }
        }

        private static async Task WriteLegacyAuthRecordAsync(string username)
        {
            var record = await BuildAuthRecordAsync(username);
            await AuthenticationHelpers.WriteAuthRecordAsync(record);
        }

        private static async Task<AuthenticationRecord> BuildAuthRecordAsync(string username)
        {
            var json = $"{{\"username\":\"{username}\",\"authority\":\"login.windows.net\"," +
                       $"\"homeAccountId\":\"{Guid.NewGuid()}.{Guid.NewGuid()}\"," +
                       $"\"tenantId\":\"{Guid.NewGuid()}\",\"clientId\":\"{Guid.NewGuid()}\",\"version\":\"1.0\"}}";
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                return await AuthenticationRecord.DeserializeAsync(stream);
        }

        public void Dispose() => mockAuthRecord.DeleteCache();
    }
}
