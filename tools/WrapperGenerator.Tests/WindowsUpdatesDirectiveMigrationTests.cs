using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;
using WrapperGenerator;
using Xunit;

namespace WrapperGenerator.Tests;

public sealed class WindowsUpdatesDirectiveMigrationTests
{
    private static readonly string RepoRoot = FindRepoRoot();
    private static readonly Lazy<IReadOnlyList<Route>> Compatible = new(() => ReadRoutes("openApiDocs_KiotaCompat"));
    private static readonly Lazy<IReadOnlyList<Route>> Legacy = new(() => ReadRoutes("openApiDocs"));

    [Fact]
    public void OriginalOperationIdSelectorHasCompleteActualLegacyAndCurrentCoverage()
    {
        var markdown = File.ReadAllText(Path.Combine(RepoRoot, "src", "WindowsUpdates", "WindowsUpdates.md"));
        var pattern = Regex.Match(markdown, @"(?m)^\s+- remove-path-by-operation: (.+)$")
            .Groups[1].Value.Trim().Replace(@"\_", "_", StringComparison.Ordinal);
        Assert.NotEmpty(pattern);
        var expected = Legacy.Value.Where(route => Regex.IsMatch(route.OperationId, pattern)).ToArray();
        Assert.Equal(266, Legacy.Value.Count);
        Assert.Equal(59, expected.Length);
        var currentSelected = Compatible.Value.Where(route => Regex.IsMatch(route.OperationId, pattern)).ToArray();
        Assert.Equal(59, currentSelected.Length);
        Assert.Equal(
            expected.Select(route => route.Method + " " + Normalize(route.Path)).OrderBy(key => key).ToArray(),
            currentSelected.Select(route => route.Method + " " + Normalize(route.Path)).OrderBy(key => key).ToArray());

        using var ledger = ReadLedger();
        var profile = Mapping(ledger, 1).GetProperty("profiles").GetProperty("beta");
        Assert.False(profile.TryGetProperty("operationIdSource", out _));
        Assert.False(profile.TryGetProperty("removedLegacyOperations", out _));
        var bridges = profile.GetProperty("operations").EnumerateArray().ToArray();
        Assert.Equal(expected.Length, bridges.Length);
        var changedIds = 0;
        foreach (var old in expected)
        {
            var successor = Assert.Single(currentSelected, route =>
                route.Method == old.Method && Normalize(route.Path) == Normalize(old.Path));
            var bridge = Assert.Single(bridges, row =>
                row.GetProperty("method").GetString() == old.Method &&
                row.GetProperty("path").GetString() == successor.Path);
            Assert.Equal(successor.Path, bridge.GetProperty("path").GetString());
            Assert.Equal(successor.OperationId, bridge.GetProperty("operationId").GetString());
            Assert.False(bridge.TryGetProperty("legacyPath", out _));
            Assert.False(bridge.TryGetProperty("legacyOperationId", out _));
            if (old.OperationId != successor.OperationId)
            {
                changedIds++;
                var separator = old.OperationId.LastIndexOf('_');
                Assert.True(separator > 0);
                Assert.Equal(old.OperationId.Insert(separator, ".updatableAsset"), successor.OperationId);
            }
        }
        Assert.Equal(8, changedIds);
    }

    [Fact]
    public void AllMappedOperationsRecordExactRefreshedIdsWithoutAssumingGlobalIdEquality()
    {
        using var ledger = ReadLedger();
        foreach (var mapping in ledger.RootElement.GetProperty("mappings").EnumerateArray())
        {
            foreach (var operation in mapping.GetProperty("profiles").GetProperty("beta")
                         .GetProperty("operations").EnumerateArray())
            {
                var current = Assert.Single(Compatible.Value, route =>
                    route.Method == operation.GetProperty("method").GetString() &&
                    route.Path == operation.GetProperty("path").GetString());
                Assert.Equal(current.OperationId, operation.GetProperty("operationId").GetString());
            }
        }
        Assert.Equal(24, Legacy.Value.Count(old => old.OperationId != Assert.Single(Compatible.Value,
            route => route.Method == old.Method && Normalize(route.Path) == Normalize(old.Path)).OperationId));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AllReviewedSuppressionsAndOnlyThoseSuppressionsApplyToActualBetaOperations(bool useCollisionData)
    {
        using var ledger = ReadLedger();
        var suppressed = new HashSet<string>(StringComparer.Ordinal);
        foreach (var index in new[] { 1, 3, 4, 5, 6 })
        {
            foreach (var operation in Mapping(ledger, index).GetProperty("profiles")
                         .GetProperty("beta").GetProperty("operations").EnumerateArray())
                suppressed.Add(operation.GetProperty("method").GetString() + " " +
                    Normalize(operation.GetProperty("path").GetString()!));
        }
        Assert.Equal(77, suppressed.Count);
        Assert.Equal(305, Compatible.Value.Count);
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        foreach (var route in Compatible.Value)
            Assert.Equal(suppressed.Contains(route.Method + " " + Normalize(route.Path)),
                CmdletConfigurator.IsSuppressed(new HttpMethod(route.Method), route.Path, config, apiVersion: "beta"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EverySurvivingRouteHasFinalWindowsUpdatesNameAndOnlyNormalListItemPairsShareNames(bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        var survivors = Compatible.Value.Where(route =>
            !CmdletConfigurator.IsSuppressed(new HttpMethod(route.Method), route.Path, config, apiVersion: "beta")).ToArray();
        Assert.Equal(228, survivors.Length);
        var names = survivors.Select(route => Naming.Resolve(
            new OperationInfo(new HttpMethod(route.Method), route.Path, Kind: route.Kind), config, apiVersion: "beta")).ToArray();
        Assert.All(names, name => Assert.StartsWith("MgBetaWindowsUpdates", name.Noun));
        foreach (var group in names.GroupBy(name => (name.VerbName, name.Noun)))
        {
            if (group.Count() == 1)
                continue;
            var pair = group.OrderBy(name => name.SourcePath.Length).ToArray();
            Assert.Equal(2, pair.Length);
            Assert.All(pair, name => Assert.Equal("GET", name.SourceMethod));
            Assert.Equal(pair[0].SourcePath + "/{}", Regex.Replace(pair[1].SourcePath, @"\{[^}]*\}$", "{}"));
        }
    }

    [Theory]
    [InlineData("GET", "/admin/windows/updates/catalog/entries", "Get", "MgBetaWindowsUpdatesCatalogEntry")]
    [InlineData("GET", "/admin/windows/updates/catalog/entries/{catalogEntry-id}", "Get", "MgBetaWindowsUpdatesCatalogEntry")]
    [InlineData("GET", "/admin/windows/updates/catalog/entries/$count", "Get", "MgBetaWindowsUpdatesCatalogEntryCount")]
    [InlineData("POST", "/admin/windows/updates/deployments", "New", "MgBetaWindowsUpdatesDeployment")]
    [InlineData("GET", "/admin/windows/updates/deployments/{deployment-id}/audience/applicableContent", "Get", "MgBetaWindowsUpdatesDeploymentAudienceApplicableContent")]
    [InlineData("GET", "/admin/windows/updates/deployments/{deployment-id}/audience/exclusions/$count", "Get", "MgBetaWindowsUpdatesDeploymentAudienceExclusionCount")]
    [InlineData("GET", "/admin/windows/updates/deployments/{deployment-id}/audience/members/{updatableAsset-id}", "Get", "MgBetaWindowsUpdatesDeploymentAudienceMember")]
    [InlineData("GET", "/admin/windows/updates/policies", "Get", "MgBetaWindowsUpdatesPolicy")]
    [InlineData("PATCH", "/admin/windows/updates/policies/{policy-id}", "Update", "MgBetaWindowsUpdatesPolicy")]
    [InlineData("GET", "/admin/windows/updates/policies/$count", "Get", "MgBetaWindowsUpdatesPolicyCount")]
    [InlineData("GET", "/admin/windows/updates/updatePolicies", "Get", "MgBetaWindowsUpdatesUpdatePolicy")]
    [InlineData("POST", "/admin/windows/updates/updatePolicies", "New", "MgBetaWindowsUpdatesUpdatePolicy")]
    [InlineData("PATCH", "/admin/windows/updates/updatePolicies/{updatePolicy-id}", "Update", "MgBetaWindowsUpdatesUpdatePolicy")]
    [InlineData("GET", "/admin/windows/updates/updatePolicies/$count", "Get", "MgBetaWindowsUpdatesUpdatePolicyCount")]
    [InlineData("GET", "/admin/windows/updates/updatePolicies/{updatePolicy-id}/audience", "Get", "MgBetaWindowsUpdatesPolicyAudience")]
    [InlineData("GET", "/admin/windows/updates/updatePolicies/{updatePolicy-id}/complianceChanges", "Get", "MgBetaWindowsUpdatesPolicyComplianceChange")]
    [InlineData("GET", "/admin/windows/updates/products/{product-id}/revisions/{productRevision-id}/catalogEntry", "Get", "MgBetaWindowsUpdatesProductRevisionCatalogEntry")]
    [InlineData("GET", "/admin/windows/updates/resourceConnections", "Get", "MgBetaWindowsUpdatesResourceConnection")]
    [InlineData("POST", "/admin/windows/updates/deployments/{deployment-id}/audience/microsoft.graph.windowsUpdates.updateAudienceById", "Invoke", "MgBetaWindowsUpdatesDeploymentAudienceUpdateAudienceById")]
    [InlineData("POST", "/admin/windows/updates/updatableAssets/{updatableAsset-id}/microsoft.graph.windowsUpdates.addMembers", "Invoke", "MgBetaWindowsUpdatesUpdatableAssetAddMembers")]
    [InlineData("GET", "/admin/windows/updates/products/microsoft.graph.windowsUpdates.findByCatalogId(catalogID='{catalogID}')", "Get", "MgBetaWindowsUpdatesProductFindByCatalogIdWithCatalogID")]
    [InlineData("GET", "/admin/windows/updates/products/{product-id}/microsoft.graph.windowsUpdates.getKnownIssuesByTimeRange(daysInPast={daysInPast},includeAllActive=@includeAllActive)", "Get", "MgBetaWindowsUpdatesProductGetKnownIssuesByTimeRangeWithDaysInPastWithIncludeAllActive")]
    public void SharedSubjectRenamesPreserveSelectedAndNeighboringNames(
        string method, string path, string expectedVerb, string expectedNoun)
    {
        var route = Assert.Single(Compatible.Value, route => route.Method == method && route.Path == path);
        var config = new GeneratorConfig("Test.Client", "unused");
        Assert.False(CmdletConfigurator.IsSuppressed(new HttpMethod(method), path, config, apiVersion: "beta"));
        var name = Naming.Resolve(new OperationInfo(new HttpMethod(method), path, Kind: route.Kind), config, apiVersion: "beta");
        Assert.Equal(expectedVerb, name.VerbName);
        Assert.Equal(ProfileName.For(expectedNoun, "beta"), name.Noun);
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public void SharedPrefixRenameCoversNewRoutesWithoutChangingNeighboringApis(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        var name = Naming.Resolve(new OperationInfo(HttpMethod.Get,
            "/admin/windows/updates/futureItems/{futureItem-id}"), config, apiVersion: profile);
        Assert.Equal(ProfileName.For("MgWindowsUpdatesFutureItem", profile), name.Noun);
        Assert.Equal("AdminWindowsUpdateFutureItem", CmdletConfigurator.ApplyNounOverrides(HttpMethod.Get,
            "/admin/windows/updateSettings/futureItems", "AdminWindowsUpdateFutureItem", config, profile));
    }

    [Theory]
    [InlineData("exclusions", "addMembersById", true)]
    [InlineData("exclusions", "removeMembersById", true)]
    [InlineData("exclusions", "enrollAssetsById", false)]
    [InlineData("exclusions", "unenrollAssetsById", false)]
    [InlineData("members", "enrollAssetsById", false)]
    [InlineData("members", "unenrollAssetsById", false)]
    public void DistinctGraphBPreIdLegacySubjectsRemainAvailable(string navigation, string action, bool item)
    {
        var path = "/admin/windows/updates/deployments/{deployment-id}/audience/" +
            navigation + (item ? "/{updatableAsset-id}" : "") + "/microsoft.graph.windowsUpdates." + action;
        var old = Assert.Single(Legacy.Value, route => route.Method == "POST" && route.Path == path);
        Assert.Contains("GraphBPreId", old.OperationId);
        var current = Assert.Single(Compatible.Value, route => route.Method == "POST" && route.Path == path);
        Assert.Equal(OperationKind.Action, current.Kind);
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, path,
            new GeneratorConfig("Test.Client", "unused"), apiVersion: "beta"));
    }

    [Theory]
    [InlineData("GET", "/admin/windows/updates/catalog/entries/{id}/catalogEntry")]
    [InlineData("GET", "/admin/windows/updates/deploymentAudiencesArchive")]
    [InlineData("POST", "/admin/windows/updates/deployments/{id}/audience/applicableContent")]
    [InlineData("POST", "/admin/windows/updates/updatableAssets/{id}/microsoft.graph.windowsUpdates.addMembers")]
    [InlineData("POST", "/admin/windows/updates/updatePolicies/{id}/audience/exclusions/{id}/microsoft.graph.windowsUpdates.addMembers")]
    [InlineData("GET", "/admin/windows/updates/deployments/{id}/audience/members/microsoft.graph.windowsUpdates.enrollAssets")]
    [InlineData("POST", "/admin/windows/updates/deployments/{id}/audience/exclusions/microsoft.graph.windowsUpdates.enrollAssets/child")]
    public void SuppressionDoesNotLeakAcrossMethodsRoutesOrSubtrees(string method, string path)
    {
        Assert.False(CmdletConfigurator.IsSuppressed(new HttpMethod(method), path, apiVersion: "beta"));
    }

    [Fact]
    public void MissingCompatibleV1IsExplicitlyExcludedAndTemporaryAliasIsDeferred()
    {
        Assert.False(File.Exists(Path.Combine(RepoRoot, "openApiDocs_KiotaCompat", "v1.0", "WindowsUpdates.yml")));
        using var ledger = ReadLedger();
        var mappings = ledger.RootElement.GetProperty("mappings").EnumerateArray().ToArray();
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 10 },
            mappings.Select(mapping => mapping.GetProperty("directiveIndex").GetInt32()).ToArray());
        foreach (var mapping in mappings)
        {
            var profile = mapping.GetProperty("profiles").GetProperty("v1.0");
            Assert.True(profile.GetProperty("excluded").GetBoolean());
            Assert.Empty(profile.GetProperty("operations").EnumerateArray());
            Assert.False(profile.TryGetProperty("absenceExpected", out _));
            Assert.False(profile.TryGetProperty("operationIdSource", out _));
        }
    }

    [Fact]
    public async Task ActualBetaPatchSurfaceReturnsOnlyMutationResultsWithoutGetQueryRequirements()
    {
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(RepoRoot, "openApiDocs_KiotaCompat", "beta", "WindowsUpdates.yml"));
        var document = (await OpenApiDocument.LoadAsync(stream, settings: settings)).Document!;
        var operations = document.Paths.SelectMany(path => path.Value.Operations!.Select(operation =>
            (Path: path.Key, Item: path.Value, Method: operation.Key, Operation: operation.Value))).ToArray();
        Assert.Equal(305, operations.Length);
        Assert.All(operations, operation => Assert.Empty(
            (operation.Item.Parameters ?? []).Concat(operation.Operation.Parameters ?? [])
                .Where(parameter => parameter.In == ParameterLocation.Query && parameter.Required)));
        var root = Path.Combine(Path.GetTempPath(), "windowsupdates-patch-" + Guid.NewGuid().ToString("N"));
        try
        {
            var config = new GeneratorConfig("Microsoft.Graph.PowerShell.WindowsUpdates.Client", root);
            await new PowerShellWrapperGenerationService(document, config, NullLogger.Instance, "beta")
                .GenerateAsync(CancellationToken.None);
            var patches = operations.Where(operation => operation.Method == HttpMethod.Patch &&
                !CmdletConfigurator.IsSuppressed(operation.Method, operation.Path, config, apiVersion: "beta")).ToArray();
            Assert.NotEmpty(patches);
            foreach (var patch in patches)
            {
                Assert.Empty((patch.Item.Parameters ?? []).Concat(patch.Operation.Parameters ?? [])
                    .Where(parameter => parameter.In == ParameterLocation.Query));
                var name = Naming.Resolve(new OperationInfo(patch.Method, patch.Path), config, apiVersion: "beta");
                var source = File.ReadAllText(Path.Combine(root, name.VerbName + name.Noun + ".g.cs"));
                Assert.Single(Regex.Matches(source, @"\.PatchAsync\("));
                Assert.DoesNotContain(".GetAsync(", source);
                Assert.DoesNotContain("QueryParameters", source);
                Assert.DoesNotContain("if (result is null)", source);
                Assert.Contains("if (result is not null)", source);
                Assert.Contains("[OutputType(typeof(", source);
                Assert.Contains("AddRequestHeaders(requestConfiguration.Headers)", source);
                Assert.Contains("GetRequestAdapter(\"beta\")", source);
                Assert.Single(Regex.Matches(source, @"ShouldProcess\("));
                Assert.DoesNotContain("PassThru", source);
                Assert.DoesNotContain("ReadBack", source);
                Assert.DoesNotContain("Refetch", source);
            }
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    private static JsonDocument ReadLedger() => JsonDocument.Parse(File.ReadAllText(
        Path.Combine(RepoRoot, "src", "WindowsUpdates", "wrapper", "WindowsUpdates_directiveMigrationMap.json")));

    private static JsonElement Mapping(JsonDocument ledger, int index) => Assert.Single(
        ledger.RootElement.GetProperty("mappings").EnumerateArray(),
        mapping => mapping.GetProperty("directiveIndex").GetInt32() == index);

    private static string Normalize(string path) => CmdletConfigurator.NormalizePathTemplate(path);

    private static IReadOnlyList<Route> ReadRoutes(string source)
    {
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(RepoRoot, source, "beta", "WindowsUpdates.yml"));
        var document = OpenApiDocument.LoadAsync(stream, settings: settings, cancellationToken: CancellationToken.None)
            .GetAwaiter().GetResult().Document!;
        return document.Paths.SelectMany(path => path.Value.Operations!.Select(operation =>
        {
            var kind = OperationKind.Resource;
            if (operation.Value.Extensions?.TryGetValue("x-ms-docs-operation-type", out var extension) == true &&
                extension is JsonNodeExtension node)
                kind = node.Node?.ToString()?.Trim('"') switch
                {
                    "action" when operation.Key == HttpMethod.Post => OperationKind.Action,
                    "function" when operation.Key == HttpMethod.Get => OperationKind.Function,
                    _ => OperationKind.Resource,
                };
            return new Route(operation.Key.Method.ToUpperInvariant(), path.Key, operation.Value.OperationId!, kind);
        })).ToArray();
    }

    private static string FindRepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "src", "WindowsUpdates")))
            directory = directory.Parent;
        return directory?.FullName ?? throw new InvalidOperationException("Could not locate WindowsUpdates sources.");
    }

    private sealed record Route(string Method, string Path, string OperationId, OperationKind Kind);
}
