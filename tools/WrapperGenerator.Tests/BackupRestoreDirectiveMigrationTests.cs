using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;
using WrapperGenerator;
using Xunit;

namespace WrapperGenerator.Tests;

public sealed class BackupRestoreDirectiveMigrationTests
{
    [Fact]
    public void AuditHasNoInventedDirectivesOrMappings()
    {
        var root = FindRepoRoot();
        var audit = File.ReadAllText(Path.Combine(root, "src", "BackupRestore", "BackupRestore.md"));
        Assert.DoesNotMatch(@"(?m)^\s*directive:\s*$", audit);

        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "src",
            "BackupRestore", "wrapper", "BackupRestore_directiveMigrationMap.json")));
        Assert.Empty(ledger.RootElement.GetProperty("mappings").EnumerateArray());
    }

    [Theory]
    [InlineData("v1.0", 152, 251)]
    [InlineData("beta", 197, 320)]
    public async Task EveryRealSpecOperationRetainsCuratedAndDerivedDecisions(
        string profile, int expectedPaths, int expectedOperations)
    {
        var document = await LoadSpecAsync(profile);
        Assert.Equal(expectedPaths, document.Paths.Count);
        Assert.Equal(expectedOperations, document.Paths.Values.Sum(path => path.Operations!.Count));

        foreach (var path in document.Paths)
        {
            Assert.StartsWith("/solutions/backupRestore", path.Key);
            foreach (var operation in path.Value.Operations!)
            {
                Assert.False(string.IsNullOrWhiteSpace(operation.Value.OperationId),
                    $"{profile}: {operation.Key} {path.Key} must retain operation-ID evidence.");
                var normalized = CmdletConfigurator.NormalizePathTemplate(path.Key);
                const string structuralNoun = "SolutionBackupRestoreAuditProbe";

                foreach (var useDerivedData in new[] { false, true })
                {
                    var config = new GeneratorConfig("Test.Client", "unused", UseCollisionData: useDerivedData);
                    var expectedSuppression = useDerivedData &&
                        DerivedCollisionResolutions.IsSuppressed(profile, operation.Key, normalized);
                    var hasDerivedName = DerivedCollisionResolutions.TryReplaceName(
                        profile, operation.Key, normalized, out var derivedName) && useDerivedData;

                    Assert.Equal(expectedSuppression,
                        CmdletConfigurator.IsSuppressed(operation.Key, path.Key, config, apiVersion: profile));
                    Assert.Equal(hasDerivedName ? derivedName.Verb : null,
                        CmdletConfigurator.TryGetOverriddenVerb(operation.Key, path.Key, config, apiVersion: profile));
                    Assert.Equal(hasDerivedName ? derivedName.Noun : structuralNoun,
                        CmdletConfigurator.ApplyNounOverrides(operation.Key, path.Key, structuralNoun, config,
                            apiVersion: profile));
                }
            }
        }
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public async Task RealResourceNeighborsKeepSolutionPrefix(string profile, bool useDerivedData)
    {
        var document = await LoadSpecAsync(profile);
        var config = new GeneratorConfig("Test.Client", "unused", UseCollisionData: useDerivedData);
        var cases = new[]
        {
            ("GET", "/solutions/backupRestore", "solution_GetBackupRestore",
                "Get", ProfileNames.For("MgSolutionBackupRestore", profile)),
            ("PATCH", "/solutions/backupRestore", "solution_UpdateBackupRestore",
                "Update", ProfileNames.For("MgSolutionBackupRestore", profile)),
            ("DELETE", "/solutions/backupRestore", "solution_DeleteBackupRestore",
                "Remove", ProfileNames.For("MgSolutionBackupRestore", profile)),
            ("GET", "/solutions/backupRestore/protectionPolicies",
                "solution.backupRestore_ListProtectionPolicy", "Get", ProfileNames.For("MgSolutionBackupRestoreProtectionPolicy", profile)),
            ("GET", "/solutions/backupRestore/protectionPolicies/{protectionPolicyBase-id}",
                "solution.backupRestore_GetProtectionPolicy", "Get", ProfileNames.For("MgSolutionBackupRestoreProtectionPolicy", profile)),
            ("GET", "/solutions/backupRestore/serviceApps",
                "solution.backupRestore_ListServiceApp", "Get", ProfileNames.For("MgSolutionBackupRestoreServiceApp", profile)),
            ("POST", "/solutions/backupRestore/serviceApps",
                "solution.backupRestore_CreateServiceApp", "New", ProfileNames.For("MgSolutionBackupRestoreServiceApp", profile)),
            ("GET", "/solutions/backupRestore/exchangeProtectionPolicies/{exchangeProtectionPolicy-id}/mailboxProtectionUnits",
                "solution.backupRestore.exchangeProtectionPolicy_ListMailboxProtectionUnit",
                "Get", ProfileNames.For("MgSolutionBackupRestoreExchangeProtectionPolicyMailboxProtectionUnit", profile)),
        };

        foreach (var (method, path, operationId, verb, noun) in cases)
        {
            var httpMethod = new HttpMethod(method);
            AssertOperation(document, httpMethod, path, operationId);
            Assert.False(CmdletConfigurator.IsSuppressed(httpMethod, path, config, apiVersion: profile));
            var naming = Naming.Resolve(new OperationInfo(httpMethod, path), config, apiVersion: profile);
            Assert.Equal(verb, naming.VerbName);
            Assert.Equal(noun, naming.Noun);
        }
    }

    [Theory]
    [InlineData("v1.0", true, "Enable", "MgSolutionBackupRestore")]
    [InlineData("v1.0", false, "Invoke", "MgSolutionBackupRestoreEnable")]
    [InlineData("beta", true, "Invoke", "MgSolutionBackupRestoreEnable")]
    [InlineData("beta", false, "Invoke", "MgSolutionBackupRestoreEnable")]
    public async Task ExistingActionRenameAndFunctionNeighborRemainUnchanged(
        string profile, bool useDerivedData, string expectedVerb, string expectedNoun)
    {
        var document = await LoadSpecAsync(profile);
        var config = new GeneratorConfig("Test.Client", "unused", UseCollisionData: useDerivedData);
        const string enablePath = "/solutions/backupRestore/enable";
        AssertOperation(document, HttpMethod.Post, enablePath, "solution.backupRestore_enable");
        var naming = Naming.Resolve(new OperationInfo(HttpMethod.Post, enablePath,
            Kind: OperationKind.Action), config, apiVersion: profile);
        Assert.Equal(expectedVerb, naming.VerbName);
        Assert.Equal(ProfileNames.For(expectedNoun, profile), naming.Noun);
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, enablePath, config, apiVersion: profile));

        const string browsePath = "/solutions/backupRestore/browseSessions/{browseSessionBase-id}/browse";
        const string functionPath = browsePath + "(nextFetchToken='{nextFetchToken}')";
        AssertOperation(document, HttpMethod.Get, functionPath,
            "solution.backupRestore.browseSession.browseSessionBase_browse");
        // The existing v1.0 suppression key retains the named function placeholder;
        // NormalizePathTemplate erases it. Preserve and document that baseline discrepancy.
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, functionPath, config, apiVersion: profile));
        AssertOperation(document, HttpMethod.Post, browsePath,
            "solution.backupRestore.browseSession.browseSessionBase_browse");
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, browsePath, config, apiVersion: profile));
        const string itemPath = "/solutions/backupRestore/browseSessions/{browseSessionBase-id}";
        AssertOperation(document, HttpMethod.Get, itemPath, "solution.backupRestore_GetBrowseSession");
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, itemPath, config, apiVersion: profile));
        Assert.Equal(ProfileNames.For("MgSolutionBackupRestoreBrowseSession", profile),
            Naming.Resolve(new OperationInfo(HttpMethod.Get, itemPath), config, apiVersion: profile).Noun);
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task RealSpecEmissionRetainsExplicitTransportProfile(string profile)
    {
        var document = await LoadSpecAsync(profile);
        var output = Path.Combine(Path.GetTempPath(), "wrapper-generator-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            var config = new GeneratorConfig("Microsoft.Graph.PowerShell.BackupRestore.Client", output);
            var service = new PowerShellWrapperGenerationService(document, config, NullLogger.Instance,
                apiVersion: profile);
            await service.GenerateAsync(CancellationToken.None);

            var sources = Directory.GetFiles(output, "*.g.cs").Select(File.ReadAllText).ToArray();
            Assert.NotEmpty(sources);
            var transportSources = sources.Where(source => source.Contains("GetRequestAdapter(")).ToArray();
            Assert.NotEmpty(transportSources);
            foreach (var source in transportSources)
            {
                Assert.Contains($"GetRequestAdapter(\"{profile}\")", source);
                Assert.DoesNotContain("GetRequestAdapter()", source);
            }

            var patches = sources.Where(source => source.Contains("[GraphRoute(\"PATCH\",")).ToArray();
            Assert.NotEmpty(patches);
            foreach (var source in patches)
            {
                Assert.Contains(".PatchAsync(", source);
                Assert.DoesNotContain(".GetAsync(", source);
                Assert.DoesNotContain("if (result is null)", source);
                Assert.Contains("if (result is not null)", source);
                Assert.Contains("AddRequestHeaders(requestConfiguration.Headers)", source);
                Assert.DoesNotContain("PassThru", source);
                Assert.DoesNotContain("Refetch", source);
            }
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task RealSpecsHaveNoRequiredQueryInputs(string profile)
    {
        var document = await LoadSpecAsync(profile);
        foreach (var path in document.Paths.Values)
        {
            Assert.DoesNotContain(path.Parameters ?? [],
                parameter => parameter.In == ParameterLocation.Query && parameter.Required);
            foreach (var operation in path.Operations!.Values)
                Assert.DoesNotContain(operation.Parameters ?? [],
                    parameter => parameter.In == ParameterLocation.Query && parameter.Required);
        }
    }

    private static void AssertOperation(OpenApiDocument document, HttpMethod method, string path, string operationId)
    {
        Assert.True(document.Paths.TryGetValue(path, out var item), $"Missing real-spec route: {method} {path}");
        Assert.NotNull(item.Operations);
        Assert.True(item.Operations.TryGetValue(method, out var operation), $"Missing real-spec method: {method} {path}");
        Assert.Equal(operationId, operation.OperationId);
    }

    private static async Task<OpenApiDocument> LoadSpecAsync(string profile)
    {
        var path = Path.Combine(FindRepoRoot(), "openApiDocs_KiotaCompat", profile, "BackupRestore.yml");
        using var stream = File.OpenRead(path);
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        var result = await OpenApiDocument.LoadAsync(stream, settings: settings, cancellationToken: CancellationToken.None);
        Assert.NotNull(result.Document);
        return result.Document;
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null
            && !Directory.Exists(Path.Combine(dir.FullName, ".git"))
            && !File.Exists(Path.Combine(dir.FullName, ".git")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Could not locate repository root.");
    }
}
