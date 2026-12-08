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

public sealed class GroupsDirectiveMigrationTests
{
    private static readonly string RepoRoot = FindRepoRoot();
    private static readonly Lazy<OpenApiDocument> V1Spec = new(() => ReadSpec("v1.0"));
    private static readonly Lazy<OpenApiDocument> BetaSpec = new(() => ReadSpec("beta"));
    private static readonly Lazy<OpenApiDocument> LegacyV1Spec = new(() => ReadSpec("v1.0", compatible: false));
    private static readonly Lazy<OpenApiDocument> LegacyBetaSpec = new(() => ReadSpec("beta", compatible: false));
    private static readonly Lazy<Dictionary<string, string[]>> PublishedCommands = new(ReadPublishedCommands);

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task CompiledRouteInputsEmitTheirExplicitTransportProfile(string profile)
    {
        var source = Spec(profile);
        var paths = new OpenApiPaths
        {
            ["/groups/{group-id}"] = source.Paths["/groups/{group-id}"],
            ["/groupLifecyclePolicies/{groupLifecyclePolicy-id}/addGroup"] =
                source.Paths["/groupLifecyclePolicies/{groupLifecyclePolicy-id}/addGroup"],
        };
        if (profile == "beta")
            paths["/groups/evaluateDynamicMembership"] = source.Paths["/groups/evaluateDynamicMembership"];
        var document = new OpenApiDocument { Info = source.Info, Components = source.Components, Paths = paths };
        var output = Path.Combine(Path.GetTempPath(), "groups-profile-" + Guid.NewGuid().ToString("N"));
        try
        {
            var config = new GeneratorConfig("Test.Client", output, UseCollisionData: false);
            await new PowerShellWrapperGenerationService(document, config, NullLogger.Instance, apiVersion: profile)
                .GenerateAsync(CancellationToken.None);
            foreach (var file in new[] { ProfileNames.For("GetMgGroup.g.cs", profile), ProfileNames.For("UpdateMgGroup.g.cs", profile), ProfileNames.For("AddMgGroupToLifecyclePolicy.g.cs", profile) })
            {
                var text = File.ReadAllText(Path.Combine(output, file));
                Assert.Contains($"GetRequestAdapter(\"{profile}\")", text, StringComparison.Ordinal);
                Assert.DoesNotContain("GetRequestAdapter()", text, StringComparison.Ordinal);
            }
            var patch = File.ReadAllText(Path.Combine(output, ProfileNames.For("UpdateMgGroup.g.cs", profile)));
            Assert.Contains("client.Groups[GroupId].PatchAsync", patch, StringComparison.Ordinal);
            Assert.Contains("if (result is not null)", patch, StringComparison.Ordinal);
            Assert.DoesNotContain(".GetAsync(", patch, StringComparison.Ordinal);
            Assert.DoesNotContain("PassThru", patch, StringComparison.Ordinal);
            Assert.DoesNotContain("ReadBack", patch, StringComparison.Ordinal);
            Assert.DoesNotContain("Refetch", patch, StringComparison.Ordinal);
            Assert.DoesNotContain("public string[]? Property", patch, StringComparison.Ordinal);
            Assert.DoesNotContain("public int Top", patch, StringComparison.Ordinal);
            if (profile == "beta")
                Assert.Contains("GetRequestAdapter(\"beta\")",
                    File.ReadAllText(Path.Combine(output, ProfileNames.For("TestMgGroupDynamicMembershipRule.g.cs", profile))), StringComparison.Ordinal);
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
    public void RequiredDeleteQueriesStayWithinOriginalSharedSuppression(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        var required = Spec(profile).Paths.SelectMany(path => path.Value.Operations!.SelectMany(operation =>
            (path.Value.Parameters ?? []).Concat(operation.Value.Parameters ?? [])
                .GroupBy(parameter => (parameter.Name, parameter.In)).Select(group => group.Last())
                .Where(parameter => parameter.In == ParameterLocation.Query && parameter.Required)
                .Select(parameter => (Path: path.Key, Method: operation.Key, Name: parameter.Name)))).ToArray();
        Assert.Equal(4, required.Length);
        foreach (var query in required)
        {
            Assert.Equal(HttpMethod.Delete, query.Method);
            Assert.Equal("@id", query.Name);
            Assert.Contains(query.Path, new[]
            {
                "/groups/{group-id}/acceptedSenders/$ref", "/groups/{group-id}/members/$ref",
                "/groups/{group-id}/owners/$ref", "/groups/{group-id}/rejectedSenders/$ref",
            });
            Assert.True(CmdletConfigurator.IsSuppressed(query.Method, query.Path, config, apiVersion: profile));
        }
        Assert.DoesNotContain(required, query =>
            !CmdletConfigurator.IsSuppressed(query.Method, query.Path, config, apiVersion: profile));
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public void AllSeventeenReviewedGroupsHaveExactSpecEvidence(string profile)
    {
        using var ledger = ReadLedger();
        foreach (var reserved in new[]
        {
            "operationIdSource", "legacyPath", "legacyOperationId", "legacyPathTranslation", "removedLegacyOperations",
        })
            Assert.DoesNotContain($"\"{reserved}\":", ledger.RootElement.GetRawText(), StringComparison.Ordinal);
        var mappings = ledger.RootElement.GetProperty("mappings").EnumerateArray().ToArray();
        Assert.Equal(Enumerable.Range(1, 17), mappings.Select(m => m.GetProperty("directiveIndex").GetInt32()));
        var document = Spec(profile);
        foreach (var mapping in mappings)
        {
            var evidence = mapping.GetProperty("profiles").GetProperty(profile);
            var operations = evidence.GetProperty("operations").EnumerateArray().ToArray();
            Assert.Equal(operations.Length == 0, evidence.GetProperty("absenceExpected").GetBoolean());
            if (evidence.TryGetProperty("absencePathPattern", out var absencePattern))
                Assert.DoesNotContain(document.Paths.Keys, path => Regex.IsMatch(path, absencePattern.GetString()!));
            foreach (var operation in operations)
            {
                var path = operation.GetProperty("path").GetString()!;
                var method = new HttpMethod(operation.GetProperty("method").GetString()!);
                Assert.Equal(operation.GetProperty("operationId").GetString(), SpecOperation(profile, method, path).OperationId);
            }
        }

        var source = File.ReadAllText(Path.Combine(RepoRoot, "src", "Groups", "Groups.md"));
        var pattern = Regex.Match(source, @"(?m)^\s+- remove-path-by-operation:\s*(.+)$").Groups[1].Value.Trim();
        var candidates = document.Paths.SelectMany(path => path.Value.Operations!
            .Where(operation => Regex.IsMatch(operation.Value.OperationId!, pattern))
            .Select(operation => $"{operation.Key.Method} {path.Key}")).ToHashSet(StringComparer.Ordinal);
        Assert.Equal(profile == "v1.0" ? 7 : 10, candidates.Count);
        Assert.False(mappings[0].GetProperty("profiles").GetProperty(profile).TryGetProperty("operationIdSource", out _));
        var legacyDocument = profile == "v1.0" ? LegacyV1Spec.Value : LegacyBetaSpec.Value;
        var selectedLegacy = legacyDocument.Paths.SelectMany(path => path.Value.Operations!
            .Where(operation => Regex.IsMatch(operation.Value.OperationId!, pattern))
            .Select(operation => (Path: path.Key, Method: operation.Key, Operation: operation.Value))).ToArray();
        Assert.Equal(profile == "v1.0" ? 7 : 10, selectedLegacy.Length);
        var qualifiedBridges = 0;
        foreach (var legacy in selectedLegacy)
        {
            var match = Assert.Single(document.Paths, path => BridgePath(path.Key) == BridgePath(legacy.Path)
                && path.Value.Operations!.ContainsKey(legacy.Method));
            if (CmdletConfigurator.NormalizePathTemplate(match.Key) != CmdletConfigurator.NormalizePathTemplate(legacy.Path))
            {
                qualifiedBridges++;
                var legacySlash = legacy.Path.LastIndexOf('/');
                var compatibleSlash = match.Key.LastIndexOf('/');
                Assert.Equal(legacy.Path[..legacySlash], match.Key[..compatibleSlash]);
                Assert.Equal("microsoft.graph." + match.Key[(compatibleSlash + 1)..], legacy.Path[(legacySlash + 1)..]);
                Assert.True(legacy.Method == HttpMethod.Get || legacy.Method == HttpMethod.Post);
                var kind = legacy.Method == HttpMethod.Get ? "function" : "action";
                foreach (var operation in new[] { legacy.Operation, match.Value.Operations![legacy.Method] })
                {
                    Assert.NotNull(operation.Extensions);
                    Assert.True(operation.Extensions.TryGetValue("x-ms-docs-operation-type", out var extension));
                    Assert.Equal(kind, Assert.IsType<JsonNodeExtension>(extension).Node?.ToString().Trim('"'));
                }
            }
            Assert.Contains($"{legacy.Method.Method} {match.Key}", candidates);
            Assert.Equal(legacy.Operation.OperationId, match.Value.Operations![legacy.Method].OperationId);
            var evidence = Assert.Single(mappings[0].GetProperty("profiles").GetProperty(profile).GetProperty("operations")
                .EnumerateArray(), operation => operation.GetProperty("method").GetString() == legacy.Method.Method
                    && operation.GetProperty("path").GetString() == match.Key);
            Assert.Equal(legacy.Operation.OperationId, evidence.GetProperty("operationId").GetString());
            Assert.Equal(legacy.Method.Method, evidence.GetProperty("method").GetString());
            Assert.Equal(BridgePath(legacy.Path), BridgePath(evidence.GetProperty("path").GetString()!));
            Assert.False(evidence.TryGetProperty("legacyPathTranslation", out _));
        }
        Assert.Equal(profile == "v1.0" ? 2 : 5, qualifiedBridges);
        var reviewed = mappings[0].GetProperty("profiles").GetProperty(profile).GetProperty("operations")
            .EnumerateArray().Select(operation => $"{operation.GetProperty("method").GetString()} {operation.GetProperty("path").GetString()}")
            .OrderBy(key => key);
        Assert.Equal(candidates.OrderBy(key => key), reviewed);
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public void ReviewedOperationsHaveTheirMigratedSurface(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        using var ledger = ReadLedger();
        foreach (var mapping in ledger.RootElement.GetProperty("mappings").EnumerateArray())
        {
            var index = mapping.GetProperty("directiveIndex").GetInt32();
            foreach (var operation in mapping.GetProperty("profiles").GetProperty(profile).GetProperty("operations").EnumerateArray())
            {
                var method = new HttpMethod(operation.GetProperty("method").GetString()!);
                var path = operation.GetProperty("path").GetString()!;
                var suppressed = index is 1 or 4 or 8 or 17;
                Assert.Equal(suppressed, CmdletConfigurator.IsSuppressed(method, path, config, apiVersion: profile));
                if (suppressed)
                    continue;
                var (verb, noun) = index switch
                {
                    2 => ("Get", "GroupLifecyclePolicyByGroup"),
                    3 => (method.Method switch
                    {
                        "GET" => "Get",
                        "POST" => "New",
                        "PATCH" => "Update",
                        "DELETE" => "Remove",
                        _ => throw new InvalidOperationException($"Unexpected policy method {method}."),
                    }, "GroupLifecyclePolicy"),
                    5 => ("Test", "GroupDynamicMembershipRule"),
                    6 => ("Remove", "GroupFromLifecyclePolicy"),
                    7 => ("Add", "GroupToLifecyclePolicy"),
                    9 => ("Invoke", "RenewGroupLifecyclePolicy"),
                    _ => throw new InvalidOperationException($"Unexpected applicable directive {index}."),
                };
                var kind = index is 5 or 6 or 7 or 9 ? OperationKind.Action : OperationKind.Resource;
                var name = Naming.Resolve(new OperationInfo(method, path, Kind: kind), config, apiVersion: profile);
                Assert.Equal(verb, name.VerbName);
                Assert.Equal(PsVerb.FromApprovedName(verb).AttributeClass, name.VerbsClass);
                Assert.Equal(ProfileNames.For("Mg", profile) + noun, name.Noun);
                Assert.Equal(ProfileNames.For($"{verb}Mg{noun}Command", profile), name.ClassName);
            }
        }
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public void NeighboringRoutesKeepTheirExistingBehavior(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        AssertRoute(profile, config, HttpMethod.Get, "/groupLifecyclePolicies/$count", "Get", ProfileNames.For("MgGroupLifecyclePolicyCount", profile));
        AssertRoute(profile, config, HttpMethod.Get, "/groups/{group-id}/photo", "Get", ProfileNames.For("MgGroupPhoto", profile));
        AssertRoute(profile, config, HttpMethod.Put, "/groups/{group-id}/photo/$value", "Set", ProfileNames.For("MgGroupPhotoContent", profile));
        AssertRoute(profile, config, HttpMethod.Get, "/groups/{group-id}", "Get", ProfileNames.For("MgGroup", profile));

        var boundValidation = "/groups/{group-id}/validateProperties";
        AssertRoute(profile, config, HttpMethod.Post, boundValidation,
            profile == "v1.0" && useCollisionData ? "Test" : "Invoke",
            profile == "v1.0" && useCollisionData ? ProfileNames.For("MgGroupProperty", profile) : ProfileNames.For("MgGroupValidateProperties", profile),
            OperationKind.Action);
        AssertRoute(profile, config, HttpMethod.Post, "/groups/{group-id}/renew", "Invoke",
            profile == "v1.0" && useCollisionData ? ProfileNames.For("MgRenewGroup", profile) : ProfileNames.For("MgGroupRenew", profile), OperationKind.Action);
        if (profile == "beta")
        {
            AssertRoute(profile, config, HttpMethod.Get, "/users/{user-id}/joinedGroups", "Get", ProfileNames.For("MgUserJoinedGroup", profile));
            AssertRoute(profile, config, HttpMethod.Post, "/groups/{group-id}/evaluateDynamicMembership",
                "Invoke", ProfileNames.For("MgGroupEvaluateDynamicMembership", profile), OperationKind.Action);
        }

        foreach (var path in new[]
        {
            "/groups/{group-id}/groupLifecyclePolicies/{groupLifecyclePolicy-id}/addGroup",
            "/groups/{group-id}/groupLifecyclePolicies/{groupLifecyclePolicy-id}/removeGroup",
        })
        {
            Assert.NotNull(SpecOperation(profile, HttpMethod.Post, path));
            Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Post, path, config, apiVersion: profile));
        }
        Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Get, "/groups/{group-id}/photos/{profilePhoto-id}", config, apiVersion: profile));

        var sites = Spec(profile).Paths.Where(path => path.Key.Contains("/sites/", StringComparison.Ordinal)).ToArray();
        Assert.NotEmpty(sites);
        foreach (var path in sites)
        {
            foreach (var operation in path.Value.Operations!)
            {
                Assert.False(CmdletConfigurator.IsSuppressed(operation.Key, path.Key, config, apiVersion: profile));
                var kind = operation.Key == HttpMethod.Post ? OperationKind.Action : OperationKind.Function;
                var name = Naming.Resolve(new OperationInfo(operation.Key, path.Key, Kind: kind), config, apiVersion: profile);
                Assert.False(name.Noun.StartsWith(ProfileNames.For("MgAllGroupSite", profile), StringComparison.Ordinal));
            }
        }
    }

    [Theory]
    [InlineData("GET", "/groups/validateProperties")]
    [InlineData("POST", "/groups/validateProperties/child")]
    [InlineData("PUT", "/groups/{id}/photo")]
    [InlineData("PATCH", "/groups/{id}/photo/$value")]
    [InlineData("POST", "/users/{id}/joinedGroups")]
    [InlineData("GET", "/users/{id}/joinedGroups/delta()/child")]
    [InlineData("GET", "/groups/{id}/members/$ref")]
    [InlineData("POST", "/groups/{id}/members/$ref")]
    [InlineData("DELETE", "/groups/{id}/members/$ref/child")]
    public void NewSuppressionsDoNotPruneMethodsOrSubtrees(string method, string path)
    {
        Assert.False(CmdletConfigurator.IsSuppressed(new HttpMethod(method), path));
    }

    [Theory]
    [InlineData("GET", "/groupLifecyclePolicies/{id}/addGroup")]
    [InlineData("POST", "/groupLifecyclePolicies/{id}/addGroup/child")]
    [InlineData("POST", "/groupLifecyclePolicies/{id}/removeGroup/child")]
    [InlineData("POST", "/groups/{id}/evaluateDynamicMembership")]
    [InlineData("POST", "/groups/evaluateDynamicMembership/child")]
    public void NewActionRenamesAreExactMethodAndPathMatches(string method, string path)
    {
        var httpMethod = new HttpMethod(method);
        Assert.Null(CmdletConfigurator.TryGetOverriddenVerb(httpMethod, path, null));
        Assert.Equal("Unchanged", CmdletConfigurator.ApplyNounOverrides(httpMethod, path, "Unchanged"));
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public void GenerationCollisionRepairsHaveExactPublishedEvidence(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        using var ledger = ReadLedger();
        var repairs = ledger.RootElement.GetProperty("generationRepairs").EnumerateArray().ToArray();
        Assert.Equal(8, repairs.Length);
        foreach (var repair in repairs)
        {
            Assert.Contains(profile, repair.GetProperty("profiles").EnumerateArray().Select(p => p.GetString()));
            var method = new HttpMethod(repair.GetProperty("method").GetString()!);
            var path = repair.GetProperty("path").GetString()!;
            Assert.Equal(repair.GetProperty("operationId").GetString(), SpecOperation(profile, method, path).OperationId);
            var published = Commands(profile, method, path);
            var disposition = repair.GetProperty("disposition").GetString();
            if (disposition == "ReplaceNoun")
            {
                var noun = ProfileNames.For("Mg", profile) + repair.GetProperty("noun").GetString();
                Assert.Contains("Remove-" + noun, published);
                AssertRoute(profile, config, method, path, "Remove", noun);
                var collection = Regex.Replace(path, @"/\{directoryObject-id\}", "");
                Assert.NotNull(SpecOperation(profile, method, collection));
                Assert.True(CmdletConfigurator.IsSuppressed(method, collection, config, apiVersion: profile));
                continue;
            }

            Assert.True(CmdletConfigurator.IsSuppressed(method, path, config, apiVersion: profile));
            using var existingPolicy = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot,
                "tools", "WrapperGenerator", "data", "collision-suppressions.v1.0.json")));
            Assert.Contains(existingPolicy.RootElement.EnumerateArray(), entry =>
                entry.GetProperty("method").GetString() == method.Method
                && entry.GetProperty("uri").GetString() == CmdletConfigurator.NormalizePathTemplate(path)
                && entry.GetProperty("action").GetString() == "suppress");
            var counterpart = repair.GetProperty("counterpart");
            var counterpartMethod = new HttpMethod(counterpart.GetProperty("method").GetString()!);
            var counterpartPath = counterpart.GetProperty("path").GetString()!;
            Assert.NotNull(SpecOperation(profile, counterpartMethod, counterpartPath));
            Assert.False(CmdletConfigurator.IsSuppressed(counterpartMethod, counterpartPath, config, apiVersion: profile));
            var expected = ProfileNames.For(counterpart.GetProperty("command").GetString()!, profile);
            Assert.Contains(expected, Commands(profile, counterpartMethod, counterpartPath));
            var name = Naming.Resolve(new OperationInfo(counterpartMethod, counterpartPath), config, apiVersion: profile);
            Assert.Equal(expected, $"{name.VerbName}-{name.Noun}");
            if (disposition == "SuppressUnpublished")
                Assert.Empty(published);
            else
            {
                Assert.Equal("DeferredCrossPathMerge", disposition);
                Assert.Contains(expected, published);
            }
        }
    }

    private static string[] Commands(string profile, HttpMethod method, string path) =>
        PublishedCommands.Value.TryGetValue($"{profile}|{method.Method}|{path}", out var commands) ? commands : [];

    private static Dictionary<string, string[]> ReadPublishedCommands()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot,
            "src", "Authentication", "Authentication", "custom", "common", "MgCommandMetadata.json")));
        return document.RootElement.EnumerateArray()
            .GroupBy(row => $"{row.GetProperty("ApiVersion").GetString()}|{row.GetProperty("Method").GetString()}|{row.GetProperty("Uri").GetString()}",
                StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(row =>
                row.GetProperty("Command").GetString()!).Distinct().ToArray(),
                StringComparer.Ordinal);
    }

    private static void AssertRoute(string profile, GeneratorConfig config, HttpMethod method, string path,
        string verb, string noun, OperationKind kind = OperationKind.Resource)
    {
        Assert.NotNull(SpecOperation(profile, method, path));
        Assert.False(CmdletConfigurator.IsSuppressed(method, path, config, apiVersion: profile));
        var name = Naming.Resolve(new OperationInfo(method, path, Kind: kind), config, apiVersion: profile);
        Assert.Equal(verb, name.VerbName);
        Assert.Equal(noun, name.Noun);
    }

    private static OpenApiOperation SpecOperation(string profile, HttpMethod method, string path)
    {
        var document = Spec(profile);
        Assert.True(document.Paths.TryGetValue(path, out var item), $"Missing {profile} path {path}.");
        Assert.NotNull(item.Operations);
        Assert.True(item.Operations.TryGetValue(method, out var operation), $"Missing {profile} {method} {path}.");
        return operation;
    }

    private static OpenApiDocument Spec(string profile) => profile == "v1.0" ? V1Spec.Value : BetaSpec.Value;

    private static string BridgePath(string path) =>
        CmdletConfigurator.NormalizePathTemplate(path).Replace("/microsoft.graph.", "/", StringComparison.Ordinal);

    private static OpenApiDocument ReadSpec(string profile, bool compatible = true)
    {
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(RepoRoot, compatible ? "openApiDocs_KiotaCompat" : "openApiDocs", profile, "Groups.yml"));
        var result = OpenApiDocument.LoadAsync(stream, settings: settings).GetAwaiter().GetResult();
        return result.Document ?? throw new InvalidOperationException($"Could not parse compatible {profile} Groups spec.");
    }

    private static JsonDocument ReadLedger() => JsonDocument.Parse(File.ReadAllText(
        Path.Combine(RepoRoot, "src", "Groups", "wrapper", "Groups_directiveMigrationMap.json")));

    private static string FindRepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null
            && !File.Exists(Path.Combine(directory.FullName, ".git"))
            && !Directory.Exists(Path.Combine(directory.FullName, ".git")))
            directory = directory.Parent;
        return directory?.FullName ?? throw new InvalidOperationException("Could not locate repository root.");
    }
}
