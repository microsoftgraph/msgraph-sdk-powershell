using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;
using WrapperGenerator;
using Xunit;

namespace WrapperGenerator.Tests;

public sealed class ApplicationsDirectiveMigrationTests
{
    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task ReviewedLedgerMatchesCompatibleSpecAndMigratedBehavior(string profile)
    {
        var root = FindRepoRoot();
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(root, "openApiDocs_KiotaCompat", profile, "Applications.yml"));
        var result = await OpenApiDocument.LoadAsync(stream, settings: settings,
            cancellationToken: TestContext.Current.CancellationToken);
        var document = Assert.IsType<OpenApiDocument>(result.Document);
        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(root,
            "src", "Applications", "wrapper", "Applications_directiveMigrationMap.json")));
        var mappings = ledger.RootElement.GetProperty("mappings").EnumerateArray().ToArray();
        Assert.Equal(4, mappings.Length);

        foreach (var mapping in mappings)
        {
            var index = mapping.GetProperty("directiveIndex").GetInt32();
            var evidence = mapping.GetProperty("profiles").GetProperty(profile);
            var operations = evidence.GetProperty("operations").EnumerateArray().ToArray();
            Assert.Equal(operations.Length == 0, evidence.GetProperty("absenceExpected").GetBoolean());
            Assert.Equal(index switch
            {
                1 => 2,
                2 => 9,
                3 when profile == "beta" => 6,
                4 => profile == "beta" ? 12 : 7,
                _ => 0,
            }, operations.Length);

            foreach (var operation in operations)
            {
                var method = new HttpMethod(operation.GetProperty("method").GetString()!);
                var path = operation.GetProperty("path").GetString()!;
                Assert.True(document.Paths.ContainsKey(path), $"Missing {profile} path: {path}");
                Assert.Equal(operation.GetProperty("operationId").GetString(),
                    document.Paths[path].Operations![method].OperationId);

                foreach (var useCollisionData in new[] { false, true })
                {
                    var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
                    Assert.Equal(index is 1 or 2 or 4, CmdletConfigurator.IsSuppressed(method, path, config, apiVersion: profile));
                    if (index == 3)
                    {
                        var expected = ProfileNames.For("MgOnPremisePublishingProfile", profile) +
                            (path.EndsWith("/$count", StringComparison.Ordinal) ? "Count" : "");
                        Assert.Equal(expected, Naming.Resolve(new OperationInfo(method, path), config, apiVersion: profile).Noun);
                        Assert.Equal(expected, Naming.Resolve(new OperationInfo(method, path), apiVersion: profile).Noun);
                    }
                }
            }
        }

        var credentialPaths = document.Paths
            .Where(p => p.Key.StartsWith("/servicePrincipals/{servicePrincipal-id}/federatedIdentityCredentials",
                StringComparison.Ordinal))
            .SelectMany(p => p.Value.Operations!.Select(o => $"{o.Key.Method} {p.Key}"))
            .OrderBy(p => p).ToArray();
        var reviewedCredentials = mappings[1].GetProperty("profiles").GetProperty(profile)
            .GetProperty("operations").EnumerateArray()
            .Select(o => $"{o.GetProperty("method").GetString()} {o.GetProperty("path").GetString()}")
            .OrderBy(p => p).ToArray();
        Assert.Equal(credentialPaths, reviewedCredentials);
        Assert.Equal(profile == "beta",
            document.Paths.Keys.Any(p => p.StartsWith("/onPremisesPublishingProfiles", StringComparison.Ordinal)));

        var source = File.ReadAllText(Path.Combine(root, "src", "Applications", "Applications.md"));
        var pattern = Regex.Match(source, @"(?m)^\s*- remove-path-by-operation: (.+)\r?$").Groups[1].Value.Trim();
        Assert.NotEmpty(pattern);
        var legacySelector = new Regex(pattern);

        using var legacyStream = File.OpenRead(Path.Combine(root, "openApiDocs", profile, "Applications.yml"));
        var legacyResult = await OpenApiDocument.LoadAsync(legacyStream, settings: settings,
            cancellationToken: TestContext.Current.CancellationToken);
        var legacyDocument = Assert.IsType<OpenApiDocument>(legacyResult.Document);
        var legacyMatches = legacyDocument.Paths.SelectMany(p => p.Value.Operations!
            .Where(o => legacySelector.IsMatch(o.Value.OperationId!))
            .Select(o => $"{o.Key.Method} {CmdletConfigurator.NormalizePathTemplate(p.Key)}"))
            .OrderBy(p => p).ToArray();
        var translatedMatches = mappings[3].GetProperty("profiles").GetProperty(profile)
            .GetProperty("operations").EnumerateArray()
            .Select(o => $"{o.GetProperty("method").GetString()} " +
                CmdletConfigurator.NormalizePathTemplate(o.GetProperty("path").GetString()!))
            .OrderBy(p => p).ToArray();
        Assert.Equal(profile == "beta" ? 12 : 7, legacyMatches.Length);
        Assert.Equal(legacyMatches, translatedMatches);
        var currentMatches = document.Paths.SelectMany(p => p.Value.Operations!
            .Where(o => legacySelector.IsMatch(o.Value.OperationId!))
            .Select(o => $"{o.Key.Method} {CmdletConfigurator.NormalizePathTemplate(p.Key)}"))
            .OrderBy(p => p).ToArray();
        Assert.Equal(legacyMatches, currentMatches);
        Assert.False(mappings[3].GetProperty("profiles").GetProperty(profile)
            .TryGetProperty("operationIdSource", out _));
        foreach (var operation in mappings[3].GetProperty("profiles").GetProperty(profile)
            .GetProperty("operations").EnumerateArray())
        {
            var method = new HttpMethod(operation.GetProperty("method").GetString()!);
            var path = operation.GetProperty("path").GetString()!;
            var operationId = operation.GetProperty("operationId").GetString()!;
            Assert.Matches(legacySelector, operationId);
            Assert.Equal(operationId, legacyDocument.Paths[path].Operations![method].OperationId);
            Assert.False(operation.TryGetProperty("legacyOperationId", out _));
            Assert.False(operation.TryGetProperty("legacyPath", out _));
        }
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public void CollectionSuppressionRetainsItemActionsAndNeighboringResources(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        foreach (var parent in new[] { "/applications/{application-id}", "/servicePrincipals/{servicePrincipal-id}" })
        {
            Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Post,
                parent + "/synchronization/jobs/validateCredentials", config, apiVersion: profile));
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post,
                parent + "/synchronization/jobs/{synchronizationJob-id}/validateCredentials", config, apiVersion: profile));
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, parent + "/synchronization/jobs", config, apiVersion: profile));
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, parent, config, apiVersion: profile));
        }

        const string credentials = "/applications/{application-id}/federatedIdentityCredentials";
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, credentials, config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, credentials, config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get,
            credentials + "/{federatedIdentityCredential-id}", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Patch,
            credentials + "/{federatedIdentityCredential-id}", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Delete,
            credentials + "/{federatedIdentityCredential-id}", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, credentials + "/$count", config, apiVersion: profile));

        Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Patch,
            "/SERVICEPRINCIPALS/{renamed-id}/FEDERATEDIDENTITYCREDENTIALS(name='{renamed-name}')/", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post,
            "/servicePrincipals/{servicePrincipal-id}/federatedIdentityCredentials(name='{name}')", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get,
            "/servicePrincipals/{servicePrincipal-id}/federatedIdentityCredentialsNeighbor", config, apiVersion: profile));
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public void TranslatedLegacyCollectionSuppressionRetainsItemReferenceNeighbors(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        string[] paths =
        [
            "/applications/{application-id}/owners/{directoryObject-id}/$ref",
            "/applications/{application-id}/appManagementPolicies/{appManagementPolicy-id}/$ref",
            "/applications/{application-id}/tokenIssuancePolicies/{tokenIssuancePolicy-id}/$ref",
            "/applications/{application-id}/tokenLifetimePolicies/{tokenLifetimePolicy-id}/$ref",
            "/servicePrincipals/{servicePrincipal-id}/claimsMappingPolicies/{claimsMappingPolicy-id}/$ref",
            "/servicePrincipals/{servicePrincipal-id}/homeRealmDiscoveryPolicies/{homeRealmDiscoveryPolicy-id}/$ref",
            "/servicePrincipals/{servicePrincipal-id}/owners/{directoryObject-id}/$ref",
        ];
        foreach (var path in paths)
        {
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Delete, path, config, apiVersion: profile));
            var collectionReference = Regex.Replace(path, @"/\{[^}]+\}/\$ref$", "/$ref");
            Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Delete, collectionReference, config, apiVersion: profile));
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, collectionReference, config, apiVersion: profile));
        }

        if (profile == "beta")
        {
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Delete,
                "/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/connectorGroups/{connectorGroup-id}/members/{connector-id}/$ref",
                config, apiVersion: profile));
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Delete,
                "/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/publishedResources/{publishedResource-id}/agentGroups/{onPremisesAgentGroup-id}/$ref",
                config, apiVersion: profile));
            Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Get,
                "/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/connectors/{connector-id}/memberOf/$ref",
                config, apiVersion: profile));
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get,
                "/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/connectors/{connector-id}/memberOf", config, apiVersion: profile));
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post,
                "/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/connectors/{connector-id}/memberOf/$ref",
                config, apiVersion: profile));
            Assert.Equal(ProfileNames.For("MgOnPremisePublishingProfileAgentGroup", profile), Naming.Resolve(new OperationInfo(HttpMethod.Get,
                "/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/agentGroups"), config, apiVersion: profile).Noun);
        }
    }

    [Theory]
    [InlineData("/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/agents/{onPremisesAgent-id}/agentGroups/{onPremisesAgentGroup-id}/$ref",
        "OnPremisePublishingProfileAgentGroupOnPremiseAgentGroupByRef", "OnPremisePublishingProfileAgentGroupByRef")]
    [InlineData("/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/connectors/{connector-id}/memberOf/{connectorGroup-id}/$ref",
        "OnPremisePublishingProfileConnectorMemberOfConnectorGroupByRef", "OnPremisePublishingProfileConnectorMemberOfByRef")]
    [InlineData("/servicePrincipals/{servicePrincipal-id}/tokenIssuancePolicies/{tokenIssuancePolicy-id}/$ref",
        "ServicePrincipalTokenIssuancePolicyTokenIssuancePolicyByRef", "ServicePrincipalTokenIssuancePolicyByRef")]
    [InlineData("/servicePrincipals/{servicePrincipal-id}/tokenLifetimePolicies/{tokenLifetimePolicy-id}/$ref",
        "ServicePrincipalTokenLifetimePolicyTokenLifetimePolicyByRef", "ServicePrincipalTokenLifetimePolicyByRef")]
    public void PublishedItemReferenceNounsPreserveBothDeleteRoutes(string itemPath, string itemNoun, string collectionNoun)
    {
        var collectionPath = Regex.Replace(itemPath, @"/\{[^}]+\}/\$ref$", "/$ref");
        foreach (var useCollisionData in new[] { false, true })
        {
            var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Delete, itemPath, config, apiVersion: "beta"));
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Delete, collectionPath, config, apiVersion: "beta"));
            var item = Naming.Resolve(new OperationInfo(HttpMethod.Delete, itemPath), config, apiVersion: "beta");
            var collection = Naming.Resolve(new OperationInfo(HttpMethod.Delete, collectionPath), config, apiVersion: "beta");
            Assert.Equal(ProfileNames.For("Mg", "beta") + ProfileNames.For(itemNoun, "beta"), item.Noun);
            Assert.Equal(ProfileNames.For("Mg", "beta") + ProfileNames.For(collectionNoun, "beta"), collection.Noun);
            Assert.Equal("Remove", item.VerbName);
            Assert.Equal("Remove", collection.VerbName);
            Assert.NotEqual(item.ClassName, collection.ClassName);
            Assert.Null(CmdletConfigurator.TryGetOverriddenVerb(HttpMethod.Get, itemPath, config, apiVersion: "beta"));
            Assert.Equal("Unchanged", CmdletConfigurator.ApplyNounOverrides(HttpMethod.Get, itemPath, "Unchanged", config, apiVersion: "beta"));
        }
    }

    [Theory]
    [InlineData("/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/agentGroups", "MgOnPremisePublishingProfileAgentGroup", 1)]
    [InlineData("/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/agentGroups/{onPremisesAgentGroup-id}", "MgOnPremisePublishingProfileAgentGroup", 2)]
    [InlineData("/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/agents/{onPremisesAgent-id}/agentGroups", "MgOnPremisePublishingProfileAgentGroup", 2)]
    [InlineData("/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/agentGroups/$count", "MgOnPremisePublishingProfileAgentGroupCount", 1)]
    [InlineData("/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/agents/{onPremisesAgent-id}/agentGroups/$count", "MgOnPremisePublishingProfileAgentGroupCount", 2)]
    public void PublishedAgentGroupFamilyRemainsAvailableForReviewedDispatch(string path, string noun, int pathParameterCount)
    {
        foreach (var useCollisionData in new[] { false, true })
        {
            var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, path, config, apiVersion: "beta"));
            var naming = Naming.Resolve(new OperationInfo(HttpMethod.Get, path), config, apiVersion: "beta");
            Assert.Equal(ProfileNames.For(noun, "beta"), naming.Noun);
            Assert.Equal("Get", naming.VerbName);
            Assert.Equal(pathParameterCount, naming.PathParamNames.Count);
        }
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public async Task SharedVariantRegistrationsPreserveCompleteIngestingProfileSurface(string profile, bool useCollisionData)
    {
        var groups = CmdletConfigurator.GetOperationVariantGroups()
            .Where(g => g.Routes.Any(r => r.Path.StartsWith("/onPremisesPublishingProfiles/", StringComparison.Ordinal)))
            .ToArray();
        Assert.Equal(2, groups.Length);
        Assert.All(groups, g => Assert.Equal("Root", g.DefaultFamily));
        var selectedPaths = groups.SelectMany(g => g.Routes).Select(r => r.Path).ToHashSet(StringComparer.Ordinal);
        Assert.Equal(5, selectedPaths.Count);
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(FindRepoRoot(), "openApiDocs_KiotaCompat", profile, "Applications.yml"));
        var parsed = await OpenApiDocument.LoadAsync(stream, settings: settings,
            cancellationToken: TestContext.Current.CancellationToken);
        var document = Assert.IsType<OpenApiDocument>(parsed.Document);
        foreach (var path in document.Paths.Keys.Where(p => !selectedPaths.Contains(p)).ToArray())
            document.Paths.Remove(path);
        foreach (var item in document.Paths.Values)
        {
            foreach (var method in item.Operations!.Keys.Where(m => m != HttpMethod.Get).ToArray())
                item.Operations.Remove(method);
        }
        Assert.Equal(profile == "beta" ? 5 : 0, document.Paths.Count);
        var output = Path.Combine(Path.GetTempPath(), "applications-variant-tests", Guid.NewGuid().ToString("N"));
        try
        {
            var config = new GeneratorConfig("Microsoft.Graph.PowerShell.Applications.Client", output, useCollisionData);
            await new PowerShellWrapperGenerationService(document, config, NullLogger.Instance, apiVersion: profile)
                .GenerateAsync(TestContext.Current.CancellationToken);
            var files = Directory.GetFiles(output, "*.g.cs");
            Assert.Equal(profile == "beta" ? 7 : 0, files.Length);
            if (profile == "beta")
            {
                var resource = File.ReadAllText(Path.Combine(output, ProfileNames.For("GetMgOnPremisePublishingProfileAgentGroup.g.cs", profile)));
                var count = File.ReadAllText(Path.Combine(output, ProfileNames.For("GetMgOnPremisePublishingProfileAgentGroupCount.g.cs", profile)));
                Assert.Contains("DefaultParameterSetName = \"RootList\"", resource);
                Assert.Contains("DefaultParameterSetName = \"RootScalar\"", count);
                Assert.Contains("ParameterSetName = \"RootGet\"", resource);
                Assert.Contains("ParameterSetName = \"AgentList\"", resource);
                Assert.Contains("ParameterSetName = \"AgentScalar\"", count);
                Assert.DoesNotContain("public string Route", resource + count);
                foreach (var worker in files.Where(p => p.Contains("_Route", StringComparison.Ordinal)))
                {
                    var source = File.ReadAllText(worker);
                    Assert.Contains("GetRequestAdapter(\"beta\")", source);
                    Assert.DoesNotContain("GetRequestAdapter()", source);
                }
                foreach (var path in selectedPaths)
                    Assert.Equal(2, files.Select(File.ReadAllText)
                        .Count(text => text.Contains($"[GraphRoute(\"GET\", \"{path}\"", StringComparison.Ordinal)));
            }
        }
        finally
        {
            if (Directory.Exists(output))
                Directory.Delete(output, recursive: true);
        }
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task OrdinaryApplicationGetUsesItsGeneratedServiceProfile(string profile)
    {
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(FindRepoRoot(), "openApiDocs_KiotaCompat", profile, "Applications.yml"));
        var parsed = await OpenApiDocument.LoadAsync(stream, settings: settings,
            cancellationToken: TestContext.Current.CancellationToken);
        var document = Assert.IsType<OpenApiDocument>(parsed.Document);
        const string itemPath = "/applications/{application-id}";
        foreach (var path in document.Paths.Keys.Where(p => p != itemPath).ToArray())
            document.Paths.Remove(path);
        var item = document.Paths[itemPath];
        foreach (var method in item.Operations!.Keys.Where(m => m != HttpMethod.Get).ToArray())
            item.Operations.Remove(method);
        var output = Path.Combine(Path.GetTempPath(), "applications-profile-tests", Guid.NewGuid().ToString("N"));
        try
        {
            await new PowerShellWrapperGenerationService(document,
                new GeneratorConfig("Microsoft.Graph.PowerShell.Applications.Client", output),
                NullLogger.Instance, apiVersion: profile).GenerateAsync(TestContext.Current.CancellationToken);
            var source = File.ReadAllText(Assert.Single(Directory.GetFiles(output, "*.g.cs")));
            Assert.Contains($"GetRequestAdapter(\"{profile}\")", source);
            Assert.DoesNotContain("GetRequestAdapter()", source);
        }
        finally
        {
            if (Directory.Exists(output))
                Directory.Delete(output, recursive: true);
        }
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public async Task EverySurvivingRequiredQueryBindsQueryIdAndPreservesInheritedContract(string profile, bool inherited)
    {
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(FindRepoRoot(), "openApiDocs_KiotaCompat", profile, "Applications.yml"));
        var parsed = await OpenApiDocument.LoadAsync(stream, settings: settings,
            cancellationToken: TestContext.Current.CancellationToken);
        var document = Assert.IsType<OpenApiDocument>(parsed.Document);
        var config = new GeneratorConfig("Microsoft.Graph.PowerShell.Applications.Client", "unused");
        var selected = new HashSet<string>(StringComparer.Ordinal);
        var allRequired = 0;
        var inheritedRequired = 0;
        foreach (var (path, item) in document.Paths)
        {
            foreach (var (method, operation) in item.Operations!)
            {
                var effective = (item.Parameters ?? []).Concat(operation.Parameters ?? [])
                    .GroupBy(p => (p.Name, p.In)).Select(g => g.Last()).ToArray();
                var required = effective.Where(p => p.In == ParameterLocation.Query && p.Required).ToArray();
                if (required.Length == 0)
                    continue;
                allRequired++;
                inheritedRequired += (item.Parameters ?? []).Count(p => p.In == ParameterLocation.Query && p.Required);
                var query = Assert.Single(required);
                Assert.Equal("@id", query.Name);
                Assert.Equal(JsonSchemaType.String, query.Schema!.Type);
                Assert.Equal(HttpMethod.Delete, method);
                if (CmdletConfigurator.IsSuppressed(method, path, config, apiVersion: profile))
                    continue;
                selected.Add(path);
                if (inherited)
                {
                    var concrete = Assert.IsType<OpenApiPathItem>(item);
                    concrete.Parameters ??= [];
                    concrete.Parameters.Add(query);
                    operation.Parameters!.Remove(query);
                }
            }
        }
        Assert.Equal(profile == "beta" ? 15 : 9, allRequired);
        Assert.Equal(0, inheritedRequired);
        var expected = new HashSet<string>(StringComparer.Ordinal)
        {
            "/servicePrincipals/{servicePrincipal-id}/tokenIssuancePolicies/$ref",
            "/servicePrincipals/{servicePrincipal-id}/tokenLifetimePolicies/$ref",
        };
        if (profile == "beta")
        {
            expected.Add("/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/agents/{onPremisesAgent-id}/agentGroups/$ref");
            expected.Add("/onPremisesPublishingProfiles/{onPremisesPublishingProfile-id}/connectors/{connector-id}/memberOf/$ref");
        }
        Assert.True(expected.SetEquals(selected));
        foreach (var path in document.Paths.Keys.Where(p => !selected.Contains(p)).ToArray())
            document.Paths.Remove(path);
        foreach (var item in document.Paths.Values)
        {
            foreach (var method in item.Operations!.Keys.Where(m => m != HttpMethod.Delete).ToArray())
                item.Operations.Remove(method);
        }
        var output = Path.Combine(Path.GetTempPath(), "applications-query-tests", Guid.NewGuid().ToString("N"));
        try
        {
            await new PowerShellWrapperGenerationService(document, config with { OutputPath = output },
                NullLogger.Instance, apiVersion: profile).GenerateAsync(TestContext.Current.CancellationToken);
            var files = Directory.GetFiles(output, "*.g.cs");
            Assert.Equal(expected.Count, files.Length);
            foreach (var file in files)
            {
                var source = File.ReadAllText(file);
                Assert.Contains("public string QueryId { get; set; }", source);
                Assert.Contains("[ValidateNotNullOrEmpty]", source);
                Assert.Contains("[Parameter(Mandatory = true, Position =", source);
                Assert.Contains("requestConfiguration.QueryParameters.Id = QueryId;", source);
                Assert.DoesNotContain("public string Id ", source);
                Assert.DoesNotContain("[Alias(\"Id\")]", source);
                Assert.Contains("ConfirmImpact = ConfirmImpact.High", source);
                Assert.Single(Regex.Matches(source, @"ShouldProcess\("));
                Assert.Contains("requestConfiguration.Headers.Add(\"If-Match\", IfMatch!)", source);
                Assert.Contains("AddRequestHeaders(requestConfiguration.Headers)", source);
                Assert.Contains($"GetRequestAdapter(\"{profile}\")", source);
            }
        }
        finally
        {
            if (Directory.Exists(output))
                Directory.Delete(output, recursive: true);
        }
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public async Task ApplicationPatchReturnsOnlyItsOwnResultWithoutDependingOnSiblingGet(string profile, bool siblingGetPresent)
    {
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(FindRepoRoot(), "openApiDocs_KiotaCompat", profile, "Applications.yml"));
        var parsed = await OpenApiDocument.LoadAsync(stream, settings: settings,
            cancellationToken: TestContext.Current.CancellationToken);
        var document = Assert.IsType<OpenApiDocument>(parsed.Document);
        const string path = "/applications/{application-id}";
        foreach (var candidate in document.Paths.Keys.Where(p => p != path).ToArray())
            document.Paths.Remove(candidate);
        var item = document.Paths[path];
        foreach (var method in item.Operations!.Keys.Where(m => m != HttpMethod.Patch &&
            (!siblingGetPresent || m != HttpMethod.Get)).ToArray())
            item.Operations.Remove(method);
        var output = Path.Combine(Path.GetTempPath(), "applications-patch-tests", Guid.NewGuid().ToString("N"));
        try
        {
            await new PowerShellWrapperGenerationService(document,
                new GeneratorConfig("Microsoft.Graph.PowerShell.Applications.Client", output),
                NullLogger.Instance, apiVersion: profile).GenerateAsync(TestContext.Current.CancellationToken);
            var source = File.ReadAllText(Path.Combine(output, ProfileNames.For("UpdateMgApplication.g.cs", profile)));
            Assert.Contains("client.Applications[ApplicationId].PatchAsync(", source);
            Assert.DoesNotContain(".GetAsync(", source);
            Assert.DoesNotContain("if (result is null)", source);
            Assert.Contains("if (result is not null)", source);
            Assert.Contains("WriteObject(result)", source);
            Assert.Contains("Models.Application))]", source);
            Assert.Contains("AddRequestHeaders(requestConfiguration.Headers)", source);
            Assert.Contains($"GetRequestAdapter(\"{profile}\")", source);
            Assert.Contains("body.DisplayName = DisplayName", source);
            Assert.Contains("body.Web = Web", source);
            Assert.Single(Regex.Matches(source, @"ShouldProcess\("));
            foreach (var unrequested in new[] { "PassThru", "ReadBack", "Refetch", "QueryId" })
                Assert.DoesNotContain(unrequested, source);
        }
        finally
        {
            if (Directory.Exists(output))
                Directory.Delete(output, recursive: true);
        }
    }

    [Theory]
    [InlineData("v1.0", "Test", "MgApplicationSynchronizationJobCredential")]
    [InlineData("beta", "Invoke", "MgApplicationSynchronizationJobValidateCredentials")]
    public void DerivedNamingUsesSeparateProfileContext(string profile, string verb, string noun)
    {
        var operation = new OperationInfo(HttpMethod.Post,
            "/applications/{application-id}/synchronization/jobs/{synchronizationJob-id}/validateCredentials",
            Kind: OperationKind.Action);
        var naming = Naming.Resolve(operation, new GeneratorConfig("Test.Client", "unused"), apiVersion: profile);
        Assert.Equal(verb, naming.VerbName);
        Assert.Equal(ProfileNames.For(noun, profile), naming.Noun);
    }

    private static string FindRepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null && !Directory.Exists(Path.Combine(dir, "openApiDocs_KiotaCompat")))
            dir = Path.GetDirectoryName(dir);
        return dir ?? throw new InvalidOperationException("Repo root not found from test base directory.");
    }
}
