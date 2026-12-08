using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;
using WrapperGenerator;
using Xunit;

namespace WrapperGenerator.Tests;

public sealed class NetworkAccessDirectiveMigrationTests
{
    private const string Policy = "/networkAccess/forwardingPolicies/{forwardingPolicy-id}";
    private const string Rules = Policy + "/policyRules";
    private const string Rule = Rules + "/{policyRule-id}";
    private static readonly (string Path, string Noun)[] LinkedPolicyFamilies =
    [
        ("/networkAccess/connectivity/remoteNetworks/{remoteNetwork-id}/forwardingProfiles/{forwardingProfile-id}/policies",
            "MgNetworkAccessConnectivityRemoteNetworkForwardingProfilePolicy"),
        ("/networkAccess/filteringProfiles/{filteringProfile-id}/policies", "MgNetworkAccessFilteringProfilePolicy"),
        ("/networkAccess/forwardingProfiles/{forwardingProfile-id}/policies", "MgNetworkAccessForwardingProfilePolicy"),
    ];

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SharedUpdateSuppressionBridgesTheExactLegacyAndCompatibleOperation(bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        var legacy = LoadSpec("openApiDocs");
        var compatible = LoadSpec("openApiDocs_KiotaCompat");
        foreach (var document in new[] { legacy, compatible })
        {
            var selection = document.Paths.SelectMany(path => path.Value.Operations!
                .Where(operation => operation.Value.OperationId == "networkAccess.forwardingPolicy_UpdatePolicyRule")
                .Select(operation => $"{operation.Key} {path.Key}")).ToArray();
            Assert.Equal(["PATCH " + Rule], selection);
        }

        var suppressed = compatible.Paths.SelectMany(path => path.Value.Operations!
            .Where(operation => CmdletConfigurator.IsSuppressed(operation.Key, path.Key, config, apiVersion: "beta"))
            .Select(operation => $"{operation.Key} {path.Key}")).ToArray();
        Assert.Equal(["PATCH " + Rule], suppressed);
        Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Patch,
            "/NETWORKACCESS/FORWARDINGPOLICIES/{renamed-id}/POLICYRULES/{renamed-rule-id}/", config, apiVersion: "beta"));
    }

    [Theory]
    [InlineData("GET", Rule)]
    [InlineData("DELETE", Rule)]
    [InlineData("GET", Rules)]
    [InlineData("POST", Rules)]
    [InlineData("PATCH", Policy)]
    [InlineData("PATCH", "/networkAccess/filteringPolicies/{filteringPolicy-id}/policyRules/{policyRule-id}")]
    [InlineData("PATCH", "/networkAccess/cloudFirewallPolicies/{cloudFirewallPolicy-id}/policyRules/{policyRule-id}")]
    [InlineData("PATCH", "/networkAccess/threatIntelligencePolicies/{threatIntelligencePolicy-id}/policyRules/{policyRule-id}")]
    [InlineData("PATCH", "/networkAccess/tlsInspectionPolicies/{tlsInspectionPolicy-id}/policyRules/{policyRule-id}")]
    public void SharedSuppressionLeavesActualBetaNeighborsUntouched(string method, string path)
    {
        Assert.Contains(new HttpMethod(method), LoadSpec("openApiDocs_KiotaCompat").Paths[path].Operations!.Keys);
        foreach (var useCollisionData in new[] { true, false })
        {
            var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
            Assert.False(CmdletConfigurator.IsSuppressed(new HttpMethod(method), path, config, apiVersion: "beta"));
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RealBetaGenerationOmitsOnlyTheSharedUpdateAndPreservesPublishedNeighborNames(bool useCollisionData)
    {
        var document = LoadSpec("openApiDocs_KiotaCompat");
        document.Paths = new OpenApiPaths
        {
            [Policy] = document.Paths[Policy],
            [Rules] = document.Paths[Rules],
            [Rule] = document.Paths[Rule],
        };
        var output = Path.Combine(Path.GetTempPath(), "networkaccess-directives", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            var config = new GeneratorConfig("Test.Client", output, useCollisionData);
            await new PowerShellWrapperGenerationService(document, config, NullLogger.Instance, apiVersion: "beta")
                .GenerateAsync(CancellationToken.None);
            var files = Directory.GetFiles(output, "*.g.cs").Select(Path.GetFileName).ToArray();
            Assert.DoesNotContain(ProfileNames.For("UpdateMgNetworkAccessForwardingPolicyRule.g.cs", "beta"), files);
            Assert.Contains(ProfileNames.For("UpdateMgNetworkAccessForwardingPolicy.g.cs", "beta"), files);
            Assert.Contains(ProfileNames.For("GetMgNetworkAccessForwardingPolicyRule.g.cs", "beta"), files);
            Assert.Contains(ProfileNames.For("GetMgNetworkAccessForwardingPolicyRule_Get.g.cs", "beta"), files);
            Assert.Contains(ProfileNames.For("GetMgNetworkAccessForwardingPolicyRule_List.g.cs", "beta"), files);
            Assert.Contains(ProfileNames.For("NewMgNetworkAccessForwardingPolicyRule.g.cs", "beta"), files);
            Assert.Contains(ProfileNames.For("RemoveMgNetworkAccessForwardingPolicyRule.g.cs", "beta"), files);
            var sources = Directory.GetFiles(output, "*.g.cs").Select(File.ReadAllText).ToArray();
            Assert.DoesNotContain(sources, source => source.Contains($"[GraphRoute(\"PATCH\", \"{Rule}\")]"));
            Assert.Contains(sources, source => source.Contains($"[GraphRoute(\"PATCH\", \"{Policy}\")]"));
            Assert.DoesNotContain(sources, source => source.Contains("GetRequestAdapter()"));
            Assert.Contains("GetRequestAdapter(\"beta\")",
                File.ReadAllText(Path.Combine(output, ProfileNames.For("UpdateMgNetworkAccessForwardingPolicy.g.cs", "beta"))));
            var patch = File.ReadAllText(Path.Combine(output, ProfileNames.For("UpdateMgNetworkAccessForwardingPolicy.g.cs", "beta")));
            Assert.Contains(".PatchAsync(body, requestConfiguration =>", patch);
            Assert.Contains("if (result is not null)", patch);
            Assert.Contains("WriteObject(result);", patch);
            Assert.DoesNotContain(".GetAsync(", patch);
            Assert.DoesNotContain("QueryProperty", patch);
            Assert.DoesNotContain("QueryExpand", patch);
            Assert.DoesNotContain("PassThru", patch);
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EverySurvivingBetaPatchEmitsOnlyItsOwnMutationAndNativeRequiredInputs(bool useCollisionData)
    {
        var document = LoadSpec("openApiDocs_KiotaCompat");
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        var paths = new OpenApiPaths();
        foreach (var (path, item) in document.Paths)
        {
            if (item.Operations!.TryGetValue(HttpMethod.Patch, out var operation) &&
                !CmdletConfigurator.IsSuppressed(HttpMethod.Patch, path, config, apiVersion: "beta"))
            {
                var requiredQueries = (item.Parameters ?? []).Concat(operation.Parameters ?? [])
                    .Where(parameter => parameter.In == ParameterLocation.Query && parameter.Required);
                Assert.Empty(requiredQueries);
                paths.Add(path, new OpenApiPathItem
                {
                    Operations = new() { [HttpMethod.Patch] = operation },
                    Parameters = item.Parameters,
                });
            }
        }
        Assert.NotEmpty(paths);
        document.Paths = paths;
        var output = Path.Combine(Path.GetTempPath(), "networkaccess-directives", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            await new PowerShellWrapperGenerationService(document, config with { OutputPath = output },
                NullLogger.Instance, apiVersion: "beta").GenerateAsync(CancellationToken.None);
            var files = Directory.GetFiles(output, "*.g.cs");
            Assert.Equal(paths.Count, files.Length);
            foreach (var file in files)
            {
                var source = File.ReadAllText(file);
                Assert.Contains("[GraphRoute(\"PATCH\",", source);
                Assert.Contains("GetRequestAdapter(\"beta\")", source);
                Assert.Contains(".PatchAsync(", source);
                Assert.DoesNotContain(".GetAsync(", source);
                Assert.DoesNotContain("re-fetch", source);
                Assert.DoesNotContain("QueryParameters.", source);
                Assert.DoesNotContain("PassThru", source);
            }
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LinkedPoliciesKeepDistinctTypedNavigationsAndOrdinaryListItemDefaults(bool useCollisionData)
    {
        var document = LoadSpec("openApiDocs_KiotaCompat");
        var paths = new OpenApiPaths();
        foreach (var (path, _) in LinkedPolicyFamilies)
        {
            foreach (var route in new[] { path, path + "/{policyLink-id}", path + "/{policyLink-id}/policy" })
            {
                var item = document.Paths[route];
                paths.Add(route, new OpenApiPathItem
                {
                    Operations = new() { [HttpMethod.Get] = item.Operations![HttpMethod.Get] },
                    Parameters = item.Parameters,
                });
            }
        }
        document.Paths = paths;
        var output = Path.Combine(Path.GetTempPath(), "networkaccess-directives", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            var config = new GeneratorConfig("Test.Client", output, useCollisionData);
            foreach (var (path, noun) in LinkedPolicyFamilies)
            {
                var itemPath = path + "/{policyLink-id}";
                var navigationPath = itemPath + "/policy";
                Assert.Equal("microsoft.graph.networkaccess.policyLink",
                    Assert.IsType<OpenApiSchemaReference>(document.Paths[itemPath].Operations![HttpMethod.Get]
                        .Responses!["2XX"].Content!["application/json"].Schema).Reference.Id);
                Assert.Equal("microsoft.graph.networkaccess.policy",
                    Assert.IsType<OpenApiSchemaReference>(document.Paths[navigationPath].Operations![HttpMethod.Get]
                        .Responses!["2XX"].Content!["application/json"].Schema).Reference.Id);
                foreach (var route in new[] { path, itemPath, navigationPath })
                {
                    Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, route, config, apiVersion: "beta"));
                    Assert.Equal(ProfileNames.For(route == navigationPath ? noun + "LinkPolicy" : noun, "beta"),
                        Naming.Resolve(new OperationInfo(HttpMethod.Get, route), config, apiVersion: "beta").Noun);
                }
            }
            await new PowerShellWrapperGenerationService(document, config, NullLogger.Instance, apiVersion: "beta")
                .GenerateAsync(CancellationToken.None);
            var files = Directory.GetFiles(output, "*.g.cs");
            Assert.Equal(12, files.Length);
            foreach (var (path, noun) in LinkedPolicyFamilies)
            {
                var dispatcher = File.ReadAllText(Path.Combine(output, ProfileNames.For($"Get{noun}.g.cs", "beta")));
                Assert.Contains("DefaultParameterSetName = \"List\"", dispatcher);
                Assert.Contains($"[GraphRoute(\"GET\", \"{path}\")]", File.ReadAllText(Path.Combine(output, ProfileNames.For($"Get{noun}_List.g.cs", "beta"))));
                Assert.Contains($"[GraphRoute(\"GET\", \"{path}/{{policyLink-id}}\")]", File.ReadAllText(Path.Combine(output, ProfileNames.For($"Get{noun}_Get.g.cs", "beta"))));
                var navigation = File.ReadAllText(Path.Combine(output, ProfileNames.For($"Get{noun}LinkPolicy.g.cs", "beta")));
                Assert.Contains($"[GraphRoute(\"GET\", \"{path}/{{policyLink-id}}/policy\")]", navigation);
                Assert.Contains("GetRequestAdapter(\"beta\")", navigation);
                Assert.Contains(".Policy.GetAsync(", navigation);
            }
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    private static OpenApiDocument LoadSpec(string root)
    {
        var repo = AppContext.BaseDirectory;
        while (repo is not null && !File.Exists(Path.Combine(repo, "src", "NetworkAccess", "NetworkAccess.md")))
            repo = Path.GetDirectoryName(repo);
        if (repo is null)
            throw new InvalidOperationException("Repository root not found from test base directory.");
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(repo, root, "beta", "NetworkAccess.yml"));
        return OpenApiDocument.LoadAsync(stream, settings: settings, cancellationToken: CancellationToken.None)
            .GetAwaiter().GetResult().Document ?? throw new InvalidOperationException("NetworkAccess beta spec could not be loaded.");
    }
}
