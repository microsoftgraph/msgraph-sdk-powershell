using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;
using WrapperGenerator;
using Xunit;

namespace WrapperGenerator.Tests;

public sealed class UsersDirectiveMigrationTests
{
    private static readonly (string Method, string Path, string LegacyId, string CurrentId)[] SharedRootSuppressions =
    [
        ("GET", "/users/{user-id}/todo", "user_GetTodo", "user_GetTodo"),
        ("PATCH", "/users/{user-id}/todo", "user_UpdateTodo", "user_UpdateTodo"),
        ("DELETE", "/users/{user-id}/todo", "user_DeleteTodo", "user_DeleteTodo"),
        ("GET", "/users/{user-id}/outlook", "user_GetOutlook", "user_GetOutlook"),
    ];

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task CorrectedSelectorAccountsForEveryActualLegacyMatchAndUniqueSuccessor(string profile)
    {
        var legacy = await ReadSpec("openApiDocs", profile);
        var compatible = await ReadSpec("openApiDocs_KiotaCompat", profile);
        var source = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Users", "Users.md"));
        var selector = Regex.Match(source, @"(?m)^\s+- remove-path-by-operation: (.+)\r?$");
        Assert.True(selector.Success);
        var regex = new Regex(selector.Groups[1].Value.Trim());
        var selected = legacy.Paths.SelectMany(path => path.Value.Operations!
                .Where(operation => regex.IsMatch(operation.Value.OperationId!))
                .Select(operation => (Method: operation.Key.Method.ToUpperInvariant(),
                    Path: path.Key, Id: operation.Value.OperationId)))
            .ToArray();

        var historicalRegex = new Regex("user_(Get|Create|Update|Delete|Set)(Todo|outlook)");
        Assert.DoesNotMatch(historicalRegex, "user_GetOutlook");
        Assert.Equal(3, legacy.Paths.SelectMany(path => path.Value.Operations!.Values)
            .Count(operation => historicalRegex.IsMatch(operation.OperationId!)));
        Assert.Equal(SharedRootSuppressions.Length, selected.Length);
        var currentSelected = compatible.Paths.SelectMany(path => path.Value.Operations!
            .Where(operation => regex.IsMatch(operation.Value.OperationId!))
            .Select(operation => $"{operation.Key.Method} {path.Key} [{operation.Value.OperationId}]")).ToArray();
        Assert.Equal(selected.Select(operation => $"{operation.Method} {operation.Path} [{operation.Id}]").Order(),
            currentSelected.Order());
        foreach (var expected in SharedRootSuppressions)
        {
            Assert.Single(selected, operation => operation.Method == expected.Method
                && operation.Path == expected.Path && operation.Id == expected.LegacyId);
            var successor = Assert.Single(compatible.Paths[expected.Path].Operations!,
                operation => operation.Key.Method == expected.Method);
            Assert.Equal(expected.CurrentId, successor.Value.OperationId);
            Assert.Matches(regex, successor.Value.OperationId!);
        }

        Assert.Matches(regex, "user_GetOutlook");
        Assert.DoesNotMatch(regex, "user.outlook_ListMasterCategory");
        Assert.DoesNotMatch(regex, "user.todo_ListList");
        // The later List rename cannot resurrect a path removed by directive 1.
        var singleton = legacy.Paths["/users/{user-id}/todo"].Operations![HttpMethod.Get];
        var response = singleton.Responses!["2XX"].Content!["application/json"].Schema;
        var reference = Assert.IsType<OpenApiSchemaReference>(response);
        Assert.Equal("microsoft.graph.todo", reference.Reference!.Id);
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task ReviewedLedgerRetainsEveryRealSuccessorAndNeverClaimsApiAbsence(string profile)
    {
        var compatible = await ReadSpec("openApiDocs_KiotaCompat", profile);
        var source = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Users", "Users.md"));
        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot(),
            "src", "Users", "wrapper", "Users_directiveMigrationMap.json")));
        var mappings = ledger.RootElement.GetProperty("mappings").EnumerateArray().ToArray();
        Assert.Equal(4, mappings.Length);
        foreach (var mapping in mappings)
        {
            Assert.Equal("Users", mapping.GetProperty("module").GetString());
            Assert.Contains(mapping.GetProperty("sourceContains").GetString()!, source, StringComparison.Ordinal);
            var profileMapping = mapping.GetProperty("profiles").GetProperty(profile);
            Assert.False(profileMapping.GetProperty("absenceExpected").GetBoolean());
            var operations = profileMapping.GetProperty("operations").EnumerateArray().ToArray();
            Assert.NotEmpty(operations);
            foreach (var operation in operations)
            {
                var method = new HttpMethod(operation.GetProperty("method").GetString()!);
                var path = operation.GetProperty("path").GetString()!;
                Assert.Equal(operation.GetProperty("operationId").GetString(),
                    compatible.Paths[path].Operations![method].OperationId);
            }
        }

        var rootMapping = mappings[0].GetProperty("profiles").GetProperty(profile);
        Assert.False(rootMapping.TryGetProperty("operationIdSource", out _));
        Assert.False(rootMapping.TryGetProperty("removedLegacyOperations", out _));
        var bridges = rootMapping.GetProperty("operations").EnumerateArray().ToArray();
        Assert.Equal(SharedRootSuppressions.Length, bridges.Length);
        foreach (var expected in SharedRootSuppressions)
        {
            Assert.Single(bridges, bridge =>
                bridge.GetProperty("method").GetString() == expected.Method
                && bridge.GetProperty("path").GetString() == expected.Path
                && bridge.GetProperty("operationId").GetString() == expected.CurrentId);
        }
        Assert.All(bridges, bridge =>
        {
            Assert.False(bridge.TryGetProperty("legacyPath", out _));
            Assert.False(bridge.TryGetProperty("legacyOperationId", out _));
            Assert.False(bridge.TryGetProperty("legacyPathTranslation", out _));
        });
        Assert.Equal("SupersededBySuppression", mappings[2].GetProperty("implementation").GetString());
        var subsumed = Assert.Single(mappings[2].GetProperty("profiles").GetProperty(profile)
            .GetProperty("operations").EnumerateArray());
        Assert.Equal("/users/{user-id}/todo", subsumed.GetProperty("path").GetString());
        Assert.Equal("user_GetTodo", subsumed.GetProperty("operationId").GetString());
    }

    [Theory]
    [InlineData("v1.0", true)]
    [InlineData("v1.0", false)]
    [InlineData("beta", true)]
    [InlineData("beta", false)]
    public async Task SharedSuppressionsAreExactInBothCompatibleProfiles(string profile, bool useCollisionData)
    {
        var document = await ReadSpec("openApiDocs_KiotaCompat", profile);
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        foreach (var operation in SharedRootSuppressions)
            AssertSuppressed(document, config, profile, operation.Method, operation.Path, operation.CurrentId);
        AssertSuppressed(document, config, profile, "POST", "/users/{user-id}/licenseDetails", "user_CreateLicenseDetail");
        AssertSuppressed(document, config, profile, "PATCH", "/users/{user-id}/photo", "user_UpdatePhoto");

        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, "/users/{user-id}/todo", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Patch, "/users/{user-id}/todo/lists/{todoTaskList-id}", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Patch, "/users/{user-id}/photos/{profilePhoto-id}/child", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, "/users/{user-id}/licensedetails/child", config, apiVersion: profile));
        foreach (var method in new[] { HttpMethod.Post, HttpMethod.Patch, HttpMethod.Delete })
            Assert.False(CmdletConfigurator.IsSuppressed(method, "/users/{user-id}/outlook", config, apiVersion: profile));
    }

    [Theory]
    [InlineData("v1.0", true)]
    [InlineData("v1.0", false)]
    [InlineData("beta", true)]
    [InlineData("beta", false)]
    public async Task UnaffectedNeighborsAndExistingCuratedPhotoBehaviorRemain(string profile, bool useCollisionData)
    {
        var document = await ReadSpec("openApiDocs_KiotaCompat", profile);
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        (string Method, string Path, string Noun)[] neighbors =
        [
            ("GET", "/users", ProfileNames.For("MgUser", profile)),
            ("POST", "/users", ProfileNames.For("MgUser", profile)),
            ("PATCH", "/users/{user-id}", ProfileNames.For("MgUser", profile)),
            ("GET", "/users/{user-id}/licenseDetails", ProfileNames.For("MgUserLicenseDetail", profile)),
            ("GET", "/users/{user-id}/licenseDetails/{licenseDetails-id}", ProfileNames.For("MgUserLicenseDetail", profile)),
            ("GET", "/users/{user-id}/photo", ProfileNames.For("MgUserPhoto", profile)),
            ("GET", "/users/{user-id}/photo/$value", ProfileNames.For("MgUserPhotoContent", profile)),
            ("PUT", "/users/{user-id}/photo/$value", ProfileNames.For("MgUserPhotoContent", profile)),
            ("GET", "/users/{user-id}/todo/lists", ProfileNames.For("MgUserTodoList", profile)),
            ("POST", "/users/{user-id}/todo/lists", ProfileNames.For("MgUserTodoList", profile)),
            ("GET", "/users/{user-id}/todo/lists/{todoTaskList-id}", ProfileNames.For("MgUserTodoList", profile)),
            ("GET", "/users/{user-id}/outlook/masterCategories", ProfileNames.For("MgUserOutlookMasterCategory", profile)),
            ("POST", "/users/{user-id}/outlook/masterCategories", ProfileNames.For("MgUserOutlookMasterCategory", profile)),
            ("GET", "/users/{user-id}/outlook/masterCategories/{outlookCategory-id}", ProfileNames.For("MgUserOutlookMasterCategory", profile)),
        ];
        foreach (var neighbor in neighbors)
        {
            var method = new HttpMethod(neighbor.Method);
            Assert.True(document.Paths[neighbor.Path].Operations!.ContainsKey(method));
            Assert.False(CmdletConfigurator.IsSuppressed(method, neighbor.Path, config, apiVersion: profile));
            Assert.Equal(neighbor.Noun, Naming.Resolve(new OperationInfo(method, neighbor.Path), config, apiVersion: profile).Noun);
        }

        foreach (var path in new[] { "/users/{user-id}/photos", "/users/{user-id}/photos/{profilePhoto-id}" })
        {
            Assert.True(document.Paths.ContainsKey(path));
            Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Get, path, config, apiVersion: profile));
        }
        Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Get, "/users/{user-id}/outlook", config, apiVersion: profile));
    }

    [Theory]
    [InlineData("v1.0", "Mg", true)]
    [InlineData("v1.0", "Mg", false)]
    [InlineData("beta", "MgBeta", true)]
    [InlineData("beta", "MgBeta", false)]
    public async Task SponsorItemUsesItsExactPublishedNounWithoutDroppingEitherRoute(string profile, string publishedPrefix,
        bool useCollisionData)
    {
        const string item = "/users/{user-id}/sponsors/{directoryObject-id}/$ref";
        const string root = "/users/{user-id}/sponsors/$ref";
        var document = await ReadSpec("openApiDocs_KiotaCompat", profile);
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot(),
            "src", "Authentication", "Authentication", "custom", "common", "MgCommandMetadata.json")));
        foreach (var (path, noun) in new[]
        {
            (item, "UserSponsorDirectoryObjectByRef"),
            (root, "UserSponsorByRef"),
        })
        {
            Assert.True(document.Paths[path].Operations!.ContainsKey(HttpMethod.Delete));
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Delete, path, config, apiVersion: profile));
            Assert.Equal(ProfileNames.For("Mg", profile) + noun, Naming.Resolve(new OperationInfo(HttpMethod.Delete, path), config, apiVersion: profile).Noun);
            Assert.Single(metadata.RootElement.EnumerateArray(), row =>
                row.GetProperty("ApiVersion").GetString() == profile
                && row.GetProperty("Command").GetString() == "Remove-" + publishedPrefix + noun
                && row.GetProperty("Method").GetString() == "DELETE"
                && row.GetProperty("Uri").GetString() == path);
        }

        var query = Assert.Single(document.Paths[root].Operations![HttpMethod.Delete].Parameters!,
            parameter => parameter.Name == "@id");
        Assert.True(query.Required);
        Assert.Equal(ParameterLocation.Query, query.In);
        Assert.Equal(JsonSchemaType.String, query.Schema!.Type);
    }

    [Fact]
    public async Task BetaPhotoMediaRoutesAreDistinctAndPublishedDefaultIsTheSingleton()
    {
        const string singleton = "/users/{user-id}/photo/$value";
        const string item = "/users/{user-id}/photos/{profilePhoto-id}/$value";
        var document = await ReadSpec("openApiDocs_KiotaCompat", "beta");
        var config = new GeneratorConfig("Test.Client", "unused");
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot(),
            "src", "Authentication", "Authentication", "custom", "common", "MgCommandMetadata.json")));
        foreach (var (method, singletonId, itemId, command) in new[]
        {
            (HttpMethod.Get, "user_GetPhotoContent", "user_GetPhotosContent", "Get-MgBetaUserPhotoContent"),
            (HttpMethod.Delete, "user_DeletePhotoContent", "user_DeletePhotosContent", "Remove-MgBetaUserPhotoContent"),
        })
        {
            Assert.Equal(singletonId, document.Paths[singleton].Operations![method].OperationId);
            Assert.Equal(itemId, document.Paths[item].Operations![method].OperationId);
            Assert.False(CmdletConfigurator.IsSuppressed(method, singleton, config, apiVersion: "beta"));
            Assert.False(CmdletConfigurator.IsSuppressed(method, item, config, apiVersion: "beta"));
            Assert.Equal(new[] { "UserId" }, Naming.Resolve(new OperationInfo(method, singleton), config, apiVersion: "beta").PathParamNames);
            Assert.Equal(new[] { "UserId", "ProfilePhotoId" },
                Naming.Resolve(new OperationInfo(method, item), config, apiVersion: "beta").PathParamNames);
            var published = Assert.Single(metadata.RootElement.EnumerateArray(), row =>
                row.GetProperty("ApiVersion").GetString() == "beta"
                && row.GetProperty("Command").GetString() == command);
            Assert.Equal(singleton, published.GetProperty("Uri").GetString());
        }
        foreach (var path in new[] { singleton, item })
        {
            var binary = document.Paths[path].Operations![HttpMethod.Get]
                .Responses!["2XX"].Content!["application/octet-stream"].Schema!;
            Assert.Equal(JsonSchemaType.String, binary.Type);
            Assert.Equal("binary", binary.Format);
            Assert.True(document.Paths[path].Operations![HttpMethod.Delete].Responses!.ContainsKey("204"));
        }
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task GeneratesSharedSuppressionsAndDistinctPublishedSponsorCommands(string profile)
    {
        var output = await GenerateActualProfile(profile);
        var root = output[ProfileNames.For("RemoveMgUserSponsorByRef.g.cs", profile)];
        Assert.Contains("client.Users[UserId].Sponsors.Ref.DeleteAsync", root, StringComparison.Ordinal);
        Assert.Contains("public string QueryId", root, StringComparison.Ordinal);
        Assert.Contains("[ValidateNotNullOrEmpty]", root, StringComparison.Ordinal);
        Assert.Contains("requestConfiguration.QueryParameters.Id = QueryId;", root, StringComparison.Ordinal);
        Assert.DoesNotContain("public string Id", root, StringComparison.Ordinal);
        Assert.DoesNotContain("[Alias(\"Id\")]", root, StringComparison.Ordinal);
        Assert.DoesNotContain("public string DirectoryObjectId", root, StringComparison.Ordinal);
        Assert.Contains("public string DirectoryObjectId",
            output[ProfileNames.For("RemoveMgUserSponsorDirectoryObjectByRef.g.cs", profile)], StringComparison.Ordinal);
        Assert.DoesNotContain("QueryId", output[ProfileNames.For("RemoveMgUserSponsorDirectoryObjectByRef.g.cs", profile)], StringComparison.Ordinal);
        var patch = output[ProfileNames.For("UpdateMgUser.g.cs", profile)];
        Assert.Contains("client.Users[UserId].PatchAsync", patch, StringComparison.Ordinal);
        Assert.DoesNotContain("client.Users[UserId].GetAsync", patch, StringComparison.Ordinal);
        Assert.DoesNotContain("QueryId", patch, StringComparison.Ordinal);
        Assert.Contains("if (result is not null)", patch, StringComparison.Ordinal);
        Assert.Contains("WriteObject(result)", patch, StringComparison.Ordinal);
        foreach (var suppressed in new[]
        {
            ProfileNames.For("GetMgUserTodo.g.cs", profile), ProfileNames.For("UpdateMgUserTodo.g.cs", profile), ProfileNames.For("RemoveMgUserTodo.g.cs", profile),
            ProfileNames.For("NewMgUserLicenseDetail.g.cs", profile), ProfileNames.For("UpdateMgUserPhoto.g.cs", profile),
            ProfileNames.For("GetMgUserOutlook.g.cs", profile),
        })
            Assert.False(output.ContainsKey(suppressed), $"Suppressed command was generated: {suppressed}");
        Assert.Contains("/users/{user-id}/outlook/masterCategories",
            output[ProfileNames.For("GetMgUserOutlookMasterCategory_List.g.cs", profile)], StringComparison.Ordinal);
        Assert.Contains("/users/{user-id}/outlook/masterCategories/{outlookCategory-id}",
            output[ProfileNames.For("GetMgUserOutlookMasterCategory_Get.g.cs", profile)], StringComparison.Ordinal);
        Assert.Contains("/users/{user-id}/outlook/masterCategories",
            output[ProfileNames.For("NewMgUserOutlookMasterCategory.g.cs", profile)], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task RequiredQueryInventoryIsCompleteAndSeparateFromPathIds(string profile)
    {
        var document = await ReadSpec("openApiDocs_KiotaCompat", profile);
        var required = document.Paths.SelectMany(path => path.Value.Operations!.SelectMany(operation =>
            (path.Value.Parameters ?? []).Concat(operation.Value.Parameters ?? [])
                .GroupBy(parameter => (parameter.Name, parameter.In))
                .Select(group => group.Last())
                .Where(parameter => parameter.In == ParameterLocation.Query && parameter.Required)
                .Select(parameter => (Path: path.Key, Method: operation.Key, Parameter: parameter)))).ToArray();
        var query = Assert.Single(required);
        Assert.Equal("/users/{user-id}/sponsors/$ref", query.Path);
        Assert.Equal(HttpMethod.Delete, query.Method);
        Assert.Equal("@id", query.Parameter.Name);
        Assert.Equal(JsonSchemaType.String, query.Parameter.Schema!.Type);
        Assert.False(CmdletConfigurator.IsSuppressed(query.Method, query.Path,
            new GeneratorConfig("Test.Client", "unused"), apiVersion: profile));
    }

    [Fact]
    public async Task GeneratesBetaMediaByIdWithoutGroupingOrChangingSingletonUrls()
    {
        var output = await GenerateActualProfile("beta");
        foreach (var command in new[] { "Get", "Remove" })
        {
            var source = output[ProfileNames.For($"{command}MgUserPhotoContent.g.cs", "beta")];
            Assert.Contains("/users/{user-id}/photo/$value", source, StringComparison.Ordinal);
            Assert.DoesNotContain("ProfilePhotoId", source, StringComparison.Ordinal);
            var byId = output[ProfileNames.For($"{command}MgUserPhotoContentById.g.cs", "beta")];
            Assert.Contains("/users/{user-id}/photos/{profilePhoto-id}/$value", byId, StringComparison.Ordinal);
            Assert.Contains("public string ProfilePhotoId", byId, StringComparison.Ordinal);
            Assert.Contains($"client.Users[UserId].Photo.Content.{(command == "Get" ? "Get" : "Delete")}Async",
                source, StringComparison.Ordinal);
            Assert.Contains($"client.Users[UserId].Photos[ProfilePhotoId].Content.{(command == "Get" ? "Get" : "Delete")}Async",
                byId, StringComparison.Ordinal);
        }
        Assert.Contains("OutFile", output[ProfileNames.For("GetMgUserPhotoContent.g.cs", "beta")], StringComparison.Ordinal);
        Assert.Contains("IfMatch", output[ProfileNames.For("RemoveMgUserPhotoContent.g.cs", "beta")], StringComparison.Ordinal);
        Assert.Contains("SupportsShouldProcess = true", output[ProfileNames.For("RemoveMgUserPhotoContent.g.cs", "beta")], StringComparison.Ordinal);
        Assert.Contains("OutFile", output[ProfileNames.For("GetMgUserPhotoContentById.g.cs", "beta")], StringComparison.Ordinal);
        Assert.Contains("IfMatch", output[ProfileNames.For("RemoveMgUserPhotoContentById.g.cs", "beta")], StringComparison.Ordinal);
        Assert.Contains("SupportsShouldProcess = true", output[ProfileNames.For("RemoveMgUserPhotoContentById.g.cs", "beta")], StringComparison.Ordinal);
        Assert.DoesNotContain(output.Keys, name => name.Contains("_Route", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("v1.0", true)]
    [InlineData("v1.0", false)]
    [InlineData("beta", true)]
    [InlineData("beta", false)]
    public void MediaByIdNamesRemainSharedAndFrozenDerivedOmissionsRemain(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "unused", useCollisionData);
        foreach (var method in new[] { HttpMethod.Get, HttpMethod.Put, HttpMethod.Delete })
        {
            const string item = "/users/{user-id}/photos/{profilePhoto-id}/$value";
            const string singleton = "/users/{user-id}/photo/$value";
            Assert.Equal(ProfileNames.For("MgUserPhotoContentById", profile), Naming.Resolve(new OperationInfo(method, item), config, apiVersion: profile).Noun);
            Assert.Equal(ProfileNames.For("MgUserPhotoContent", profile), Naming.Resolve(new OperationInfo(method, singleton), config, apiVersion: profile).Noun);
            Assert.Equal(profile == "v1.0" && useCollisionData && method != HttpMethod.Put,
                CmdletConfigurator.IsSuppressed(method, item, config, apiVersion: profile));
        }
    }

    private static async Task<Dictionary<string, string>> GenerateActualProfile(string profile)
    {
        var document = await ReadSpec("openApiDocs_KiotaCompat", profile);
        var output = Path.Combine(Path.GetTempPath(), "users-directive-generation", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            var config = new GeneratorConfig("Microsoft.Graph.PowerShell.Users.Client", output);
            await new PowerShellWrapperGenerationService(document, config, NullLogger.Instance, apiVersion: profile)
                .GenerateAsync(CancellationToken.None);
            return Directory.GetFiles(output, "*.g.cs").ToDictionary(path => new FileInfo(path).Name, File.ReadAllText);
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    private static void AssertSuppressed(OpenApiDocument document, GeneratorConfig config,
        string profile, string methodName, string path, string operationId)
    {
        var method = new HttpMethod(methodName);
        Assert.Equal(operationId, document.Paths[path].Operations![method].OperationId);
        Assert.True(CmdletConfigurator.IsSuppressed(method, path, config, apiVersion: profile));
    }

    private static async Task<OpenApiDocument> ReadSpec(string root, string profile)
    {
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        await using var stream = File.OpenRead(Path.Combine(RepoRoot(), root, profile, "Users.yml"));
        var result = await OpenApiDocument.LoadAsync(stream, settings: settings, cancellationToken: CancellationToken.None);
        Assert.NotNull(result.Document);
        return result.Document;
    }

    private static string RepoRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (Directory.Exists(Path.Combine(directory.FullName, "openApiDocs_KiotaCompat")))
                return directory.FullName;
        throw new DirectoryNotFoundException("Cannot locate the compatible Users specifications.");
    }
}
