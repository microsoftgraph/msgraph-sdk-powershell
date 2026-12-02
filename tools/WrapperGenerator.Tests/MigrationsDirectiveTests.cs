using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.OpenApi;
using Microsoft.OpenApi.MicrosoftExtensions;
using Microsoft.OpenApi.Reader;
using WrapperGenerator;
using Xunit;

namespace WrapperGenerator.Tests;

public sealed class MigrationsDirectiveTests
{
    private const string Jobs = "/solutions/migrations/crossTenantMigrationJobs";
    private const string Job = Jobs + "/{crossTenantMigrationJob-id}";
    private const string Users = Job + "/users";
    private const string User = Users + "/{crossTenantMigrationTask-id}";
    private const string DisplayName = Jobs + "(displayName='{displayName}')";

    [Theory]
    [InlineData("GET", "/solutions/migrations")]
    [InlineData("PATCH", "/solutions/migrations")]
    [InlineData("DELETE", "/solutions/migrations")]
    [InlineData("GET", DisplayName)]
    [InlineData("PATCH", DisplayName)]
    [InlineData("DELETE", DisplayName)]
    [InlineData("POST", DisplayName + "/cancel")]
    [InlineData("POST", DisplayName + "/migrate")]
    [InlineData("POST", DisplayName + "/validate")]
    [InlineData("GET", Jobs + "/$count")]
    [InlineData("GET", Users + "/$count")]
    [InlineData("DELETE", User)]
    [InlineData("POST", Users)]
    [InlineData("PATCH", User)]
    public void SuppressesOnlyReviewedOperations(string method, string path)
    {
        Assert.True(CmdletConfigurator.IsSuppressed(new HttpMethod(method), path, apiVersion: "beta"));
        foreach (var useCollisionData in new[] { false, true })
            Assert.True(CmdletConfigurator.IsSuppressed(new HttpMethod(method), path,
                RunSettings(useCollisionData), apiVersion: "beta"));
    }

    [Theory]
    [InlineData("GET", Jobs, "Get", "MgBetaCrossTenantMigrationJob", OperationKind.Resource)]
    [InlineData("GET", Job, "Get", "MgBetaCrossTenantMigrationJob", OperationKind.Resource)]
    [InlineData("POST", Jobs, "New", "MgBetaCrossTenantMigrationJob", OperationKind.Resource)]
    [InlineData("PATCH", Job, "Update", "MgBetaCrossTenantMigrationJob", OperationKind.Resource)]
    [InlineData("DELETE", Job, "Remove", "MgBetaCrossTenantMigrationJob", OperationKind.Resource)]
    [InlineData("GET", Users, "Get", "MgBetaCrossTenantMigrationJobUser", OperationKind.Resource)]
    [InlineData("GET", User, "Get", "MgBetaCrossTenantMigrationJobUser", OperationKind.Resource)]
    [InlineData("POST", Job + "/cancel", "Stop", "MgBetaCrossTenantMigrationJob", OperationKind.Action)]
    [InlineData("POST", Job + "/migrate", "Move", "MgBetaCrossTenantMigrationJob", OperationKind.Action)]
    [InlineData("POST", Job + "/validate", "Test", "MgBetaCrossTenantMigrationJob", OperationKind.Action)]
    [InlineData("POST", User + "/cancel", "Stop", "MgBetaCrossTenantMigrationJobUser", OperationKind.Action)]
    public void PreservesBothReadRoutesAndPublishedActionNames(
        string method, string path, string verb, string noun, OperationKind kind)
    {
        foreach (var useCollisionData in new[] { false, true })
        {
            var config = RunSettings(useCollisionData);
            Assert.False(CmdletConfigurator.IsSuppressed(new HttpMethod(method), path, config, apiVersion: "beta"));
            var naming = Naming.Resolve(new OperationInfo(new HttpMethod(method), path, Kind: kind), config, apiVersion: "beta");
            Assert.Equal(verb, naming.VerbName);
            Assert.Equal(ProfileName.For(noun, "beta"), naming.Noun);
        }
    }

    [Theory]
    [InlineData("GET", Job + "/usersExtra")]
    [InlineData("DELETE", Job + "/usersExtra/{id}")]
    [InlineData("POST", "/solutions/migrations/crossTenantMigrationJobsExtra")]
    [InlineData("GET", "/solutions/backupRestore")]
    [InlineData("GET", "/solutions/bookingBusinesses")]
    public void LeavesNeighboringRoutesUnchanged(string method, string path)
    {
        var httpMethod = new HttpMethod(method);
        foreach (var useCollisionData in new[] { false, true })
        {
            var config = RunSettings(useCollisionData);
            Assert.False(CmdletConfigurator.IsSuppressed(httpMethod, path, config, apiVersion: "beta"));
            Assert.Null(CmdletConfigurator.TryGetOverriddenVerb(httpMethod, path, config, apiVersion: "beta"));
            Assert.Equal("Neighbor", CmdletConfigurator.ApplyNounOverrides(httpMethod, path, "Neighbor", config, apiVersion: "beta"));
        }
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task LedgerAccountsForEveryActualLegacyAndCompatibleOperation(string profile)
    {
        var root = FindRepoRoot();
        var legacy = await ReadSpec(Path.Combine(root, "openApiDocs", "beta", "Migrations.yml"));
        var compatible = await ReadSpec(Path.Combine(root, "openApiDocs_KiotaCompat", profile, "Migrations.yml"));
        using var ledger = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(root, "src", "Migrations", "wrapper", "Migrations_directiveMigrationMap.json"),
            TestContext.Current.CancellationToken));
        var mappings = ledger.RootElement.GetProperty("mappings").EnumerateArray().ToArray();
        Assert.Equal(4, mappings.Length);
        Assert.All(mappings, mapping => Assert.False(
            mapping.GetProperty("profiles").GetProperty(profile).GetProperty("absenceExpected").GetBoolean()));
        var evidence = mappings.SelectMany(mapping => mapping.GetProperty("profiles")
            .GetProperty(profile).GetProperty("operations").EnumerateArray()).ToArray();
        var operations = compatible.Paths.SelectMany(path => path.Value.Operations!.Select(operation =>
            (Path: path.Key, Method: operation.Key, Operation: operation.Value))).ToArray();
        Assert.Equal(25, operations.Length);
        Assert.Equal(25, legacy.Paths.Sum(path => path.Value.Operations!.Count));
        Assert.Equal(25, evidence.Select(row => (row.GetProperty("method").GetString(),
            row.GetProperty("path").GetString())).Distinct().Count());
        foreach (var row in evidence)
        {
            var path = row.GetProperty("path").GetString()!;
            var method = new HttpMethod(row.GetProperty("method").GetString()!);
            var actual = Assert.Single(operations, operation => operation.Path == path && operation.Method == method);
            Assert.Equal(row.GetProperty("operationId").GetString(), actual.Operation.OperationId);
        }
        var lineage = ledger.RootElement.GetProperty("audit").GetProperty("legacyOperations").EnumerateArray().ToArray();
        Assert.Equal(25, lineage.Length);
        Assert.Equal(25, lineage.Select(row => (row.GetProperty("method").GetString(),
            row.GetProperty("path").GetString())).Distinct().Count());
        var convertedActions = 0;
        var alignedIds = 0;
        var correctedIds = 0;
        foreach (var row in lineage)
        {
            var path = row.GetProperty("path").GetString()!;
            var method = new HttpMethod(row.GetProperty("method").GetString()!);
            var old = legacy.Paths[path].Operations![method];
            Assert.Equal(row.GetProperty("operationId").GetString(), old.OperationId);
            var finalSlash = path.LastIndexOf('/');
            var translatedPath = path;
            if (path[(finalSlash + 1)..].StartsWith("microsoft.graph.", StringComparison.Ordinal))
            {
                Assert.Equal(HttpMethod.Post, method);
                AssertAction(old);
                translatedPath = path[..(finalSlash + 1)] + path[(finalSlash + 1 + "microsoft.graph.".Length)..];
                convertedActions++;
            }
            var current = Assert.Single(operations, operation =>
                operation.Path == translatedPath && operation.Method == method).Operation;
            if (translatedPath != path) AssertAction(current);
            if (old.OperationId == current.OperationId)
                alignedIds++;
            else
            {
                Assert.Equal(User + "/microsoft.graph.cancel", path);
                Assert.Equal("solution.migration.crossTenantMigrationJob.user_cancel", old.OperationId);
                Assert.Equal("solution.migration.crossTenantMigrationJob.user.crossTenantMigrationTask_cancel", current.OperationId);
                correctedIds++;
            }
        }
        Assert.Equal(7, convertedActions);
        Assert.Equal(24, alignedIds);
        Assert.Equal(1, correctedIds);
        var suppressed = operations.Where(operation =>
            CmdletConfigurator.IsSuppressed(operation.Method, operation.Path, RunSettings(), apiVersion: "beta")).ToArray();
        Assert.Equal(14, suppressed.Length);
        var removals = mappings.Skip(1).SelectMany(mapping => mapping.GetProperty("profiles")
            .GetProperty("beta").GetProperty("operations").EnumerateArray()).ToArray();
        Assert.Equal(14, removals.Length);
        Assert.All(suppressed, operation => Assert.Single(removals, row =>
            row.GetProperty("path").GetString() == operation.Path &&
            row.GetProperty("method").GetString() == operation.Method.Method));
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public async Task GeneratesCompleteSurfaceWithSeparateProfileContext(string profile, bool useCollisionData)
    {
        var document = await ReadSpec(Path.Combine(FindRepoRoot(), "openApiDocs_KiotaCompat", profile, "Migrations.yml"));
        Assert.All(document.Paths.Values, path =>
        {
            Assert.DoesNotContain(path.Parameters ?? [], parameter =>
                parameter.In == ParameterLocation.Query && parameter.Required);
            Assert.All(path.Operations!.Values, operation =>
                Assert.DoesNotContain(operation.Parameters ?? [], parameter =>
                    parameter.In == ParameterLocation.Query && parameter.Required));
        });
        var output = Path.Combine(Path.GetTempPath(), "migrations-directive-tests", Guid.NewGuid().ToString("N"));
        try
        {
            var service = new PowerShellWrapperGenerationService(document,
                RunSettings(useCollisionData) with { OutputPath = output }, NullLogger.Instance, apiVersion: profile);
            await service.GenerateAsync(TestContext.Current.CancellationToken);
            var files = Directory.GetFiles(output, "*.g.cs");
            string[] expected =
            [
                ProfileName.For("GetMgCrossTenantMigrationJob.g.cs", profile),
                ProfileName.For("GetMgCrossTenantMigrationJob_Get.g.cs", profile),
                ProfileName.For("GetMgCrossTenantMigrationJob_List.g.cs", profile),
                ProfileName.For("GetMgCrossTenantMigrationJobUser.g.cs", profile),
                ProfileName.For("GetMgCrossTenantMigrationJobUser_Get.g.cs", profile),
                ProfileName.For("GetMgCrossTenantMigrationJobUser_List.g.cs", profile),
                ProfileName.For("MoveMgCrossTenantMigrationJob.g.cs", profile),
                ProfileName.For("NewMgCrossTenantMigrationJob.g.cs", profile),
                ProfileName.For("RemoveMgCrossTenantMigrationJob.g.cs", profile),
                ProfileName.For("StopMgCrossTenantMigrationJob.g.cs", profile),
                ProfileName.For("StopMgCrossTenantMigrationJobUser.g.cs", profile),
                ProfileName.For("TestMgCrossTenantMigrationJob.g.cs", profile),
                ProfileName.For("UpdateMgCrossTenantMigrationJob.g.cs", profile),
            ];
            Assert.Equal(expected.OrderBy(name => name), files.Select(Path.GetFileName).OrderBy(name => name));
            Assert.All(files, file => Assert.Contains("[GraphRoute(", File.ReadAllText(file)));
            var directCalls = files.Where(file => File.ReadAllText(file).Contains("GetRequestAdapter(")).ToArray();
            Assert.Equal(11, directCalls.Length);
            Assert.All(directCalls, file =>
            {
                var source = File.ReadAllText(file);
                Assert.Contains($"GetRequestAdapter(\"{profile}\")", source);
                Assert.DoesNotContain("GetRequestAdapter()", source);
                Assert.DoesNotContain($"GetRequestAdapter(\"{(profile == "beta" ? "v1.0" : "beta")}\")", source);
            });
            var update = File.ReadAllText(Path.Combine(output, ProfileName.For("UpdateMgCrossTenantMigrationJob.g.cs", profile)));
            Assert.Single(System.Text.RegularExpressions.Regex.Matches(update, @"\.PatchAsync\("));
            Assert.DoesNotContain(".GetAsync(", update);
            Assert.DoesNotContain("GetRequestBuilder", update);
            Assert.Contains("if (result is not null)", update);
            Assert.Contains("WriteObject(result)", update);
            Assert.Contains("AddRequestHeaders(requestConfiguration.Headers)", update);
            Assert.DoesNotContain("public string[]? Property", update);
            Assert.DoesNotContain("ReadBack", update);
            Assert.DoesNotContain("PassThru", update);
            Assert.DoesNotContain("Refetch", update);
            Assert.Contains("DefaultParameterSetName = \"List\"", File.ReadAllText(
                Path.Combine(output, ProfileName.For("GetMgCrossTenantMigrationJob.g.cs", profile))));
            Assert.Contains("DefaultParameterSetName = \"List\"", File.ReadAllText(
                Path.Combine(output, ProfileName.For("GetMgCrossTenantMigrationJobUser.g.cs", profile))));
        }
        finally
        {
            if (Directory.Exists(output)) Directory.Delete(output, recursive: true);
        }
    }

    private static GeneratorConfig RunSettings(bool useCollisionData = true) =>
        new("Microsoft.Graph.PowerShell.Migrations.Client", "unused", useCollisionData);

    private static async Task<OpenApiDocument> ReadSpec(string path)
    {
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(path);
        return (await OpenApiDocument.LoadAsync(stream, settings: settings,
            cancellationToken: TestContext.Current.CancellationToken)).Document!;
    }

    private static void AssertAction(OpenApiOperation operation)
    {
        var extension = Assert.IsType<JsonNodeExtension>(operation.Extensions!["x-ms-docs-operation-type"]);
        Assert.Equal("action", extension.Node!.ToString().Trim('"'));
    }

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "openApiDocs_KiotaCompat")))
                return dir.FullName;
        throw new DirectoryNotFoundException("Could not find the repository's compatible specs.");
    }
}
