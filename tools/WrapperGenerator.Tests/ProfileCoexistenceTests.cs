using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;
using WrapperGenerator;
using Xunit;

namespace WrapperGenerator.Tests;

public sealed class ProfileCoexistenceTests
{
    [Theory]
    [InlineData("GET", "Get")]
    [InlineData("POST", "New")]
    [InlineData("PATCH", "Update")]
    [InlineData("PUT", "Set")]
    [InlineData("DELETE", "Remove")]
    public void ProfilePrefixAppliesToEveryCrudVerbWithoutChangingStableNames(string method, string verb)
    {
        var operation = new OperationInfo(new HttpMethod(method), "/users/{user-id}");
        var stable = Naming.Resolve(operation, apiVersion: "v1.0");
        var beta = Naming.Resolve(operation, apiVersion: "beta");
        Assert.Equal("MgUser", stable.Noun);
        Assert.Equal("MgBetaUser", beta.Noun);
        Assert.Equal(verb, beta.VerbName);
        Assert.Equal($"{verb}MgBetaUserCommand", beta.ClassName);
        Assert.Equal(stable.BuilderExpression, beta.BuilderExpression);
    }

    [Theory]
    [InlineData("v1.0", "Mg")]
    [InlineData("beta", "MgBeta")]
    public void CuratedVerbsAndNounSuffixesPrecedeTheProfilePrefix(string profile, string prefix)
    {
        var action = Naming.Resolve(new OperationInfo(HttpMethod.Post,
            "/users/{user-id}/changePassword", Kind: OperationKind.Action), apiVersion: profile);
        Assert.Equal("Update", action.VerbName);
        Assert.Equal(prefix + "UserPassword", action.Noun);
        var reference = Naming.Resolve(new OperationInfo(HttpMethod.Delete,
            "/devices/{device-id}/registeredOwners/{directoryObject-id}/$ref"), apiVersion: profile);
        Assert.Equal(prefix + "DeviceRegisteredOwnerByRef", reference.Noun);
    }

    [Fact]
    public async Task GenerationKeepsProfileNamespacesTypedOutputsAndDispatcherTargetsConsistent()
    {
        var root = RepoRoot();
        var output = Path.Combine(Path.GetTempPath(), "wrapper-profile-tests-" + Guid.NewGuid().ToString("N"));
        try
        {
            foreach (var profile in new[] { "v1.0", "beta" })
            {
                var settings = new OpenApiReaderSettings();
                settings.AddYamlReader();
                using var stream = File.OpenRead(Path.Combine(root, "openApiDocs_KiotaCompat", profile, "SchemaExtensions.yml"));
                var read = await OpenApiDocument.LoadAsync(stream, settings: settings,
                    cancellationToken: TestContext.Current.CancellationToken);
                var document = Assert.IsType<OpenApiDocument>(read.Document);
                var ns = profile == "beta" ? "Microsoft.Graph.PowerShell.Beta.SchemaExtensions" : "Microsoft.Graph.PowerShell.SchemaExtensions";
                var noun = profile == "beta" ? "MgBetaSchemaExtension" : "MgSchemaExtension";
                var directory = Path.Combine(output, profile);
                await new PowerShellWrapperGenerationService(document, new GeneratorConfig(ns + ".Client", directory),
                    NullLogger.Instance, profile).GenerateAsync(TestContext.Current.CancellationToken);
                var dispatcher = File.ReadAllText(Path.Combine(directory, "Get" + noun + ".g.cs"));
                Assert.Contains("namespace " + ns, dispatcher);
                Assert.Contains($"\"Get-{noun}_Get\"", dispatcher);
                Assert.Contains($"\"Get-{noun}_List\"", dispatcher);
                Assert.Contains(ns + ".Client.Models.SchemaExtension", dispatcher);
                foreach (var file in Directory.GetFiles(directory, "*.g.cs").Where(p => p.Contains("_Get.") || p.Contains("_List.")))
                    Assert.Contains($"GetRequestAdapter(\"{profile}\")", File.ReadAllText(file));
                var patch = File.ReadAllText(Path.Combine(directory, "Update" + noun + ".g.cs"));
                Assert.Contains(".PatchAsync(", patch);
                Assert.DoesNotContain(".GetAsync(", patch);
            }
        }
        finally { if (Directory.Exists(output)) Directory.Delete(output, recursive: true); }
    }

    [Fact]
    public void CommittedBetaCorpusUsesDistinctProfileIdentitiesAcrossWorkloads()
    {
        var profiles = Directory.GetDirectories(Path.Combine(RepoRoot(), "src"))
            .Select(module => Path.Combine(module, "wrapper"))
            .Where(Directory.Exists)
            .SelectMany(wrapper => Directory.GetDirectories(wrapper)
                .Where(profile => Path.GetFileName(profile).Equals("beta", StringComparison.OrdinalIgnoreCase)))
            .ToArray();
        Assert.NotEmpty(profiles);
        foreach (var directory in profiles)
        {
            var module = new DirectoryInfo(directory).Parent!.Parent!.Name;
            var assembly = "Microsoft.Graph.Wrapper.Beta." + module;
            var ns = "Microsoft.Graph.PowerShell.Beta." + module;
            var project = Assert.Single(Directory.GetFiles(directory, "*.csproj"));
            Assert.Equal(assembly + ".csproj", Path.GetFileName(project));
            Assert.Equal(assembly, XDocument.Load(project).Descendants("AssemblyName").Single().Value);
            Assert.Equal(assembly + ".Client", XDocument.Load(Path.Combine(directory, "Client", "Client.csproj"))
                .Descendants("AssemblyName").Single().Value);
            using var clientLock = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "Client", "kiota-lock.json")));
            Assert.Equal(ns + ".Client", clientLock.RootElement.GetProperty("clientNamespaceName").GetString());
            foreach (var file in Directory.GetFiles(Path.Combine(directory, "Cmdlets"), "*.g.cs"))
            {
                var source = File.ReadAllText(file);
                Assert.Contains("namespace " + ns, source);
                var attribute = Regex.Match(source, "\\[Cmdlet\\(Verbs\\w+\\.(\\w+), \"(MgBeta[^\"]+)\"");
                Assert.True(attribute.Success, $"Missing beta command identity: {file}");
                Assert.Equal(attribute.Groups[1].Value + attribute.Groups[2].Value + ".g.cs", Path.GetFileName(file));
                Assert.DoesNotMatch(@"""[A-Za-z]+-Mg(?!Beta)", source);
            }
        }
    }

    [Theory]
    [InlineData("Collision")]
    [InlineData("Parity")]
    public async Task BetaOracleDerivationStripsTheEntirePrefixAndRetainsPublishedVerbAndSuffix(string kind)
    {
        var output = Path.Combine(Path.GetTempPath(), "wrapper-profile-data-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            var oracle = Path.Combine(output, "oracle.json");
            File.WriteAllText(oracle, """
                [
                  {"ApiVersion":"beta","Method":"POST","Uri":"/widgets/{id}","Command":"Start-MgBetaPublishedWidgetById"},
                  {"ApiVersion":"beta","Method":"POST","Uri":"/widgets","Command":"Invoke-MgBetaWidget"}
                ]
                """);
            var start = new ProcessStartInfo("pwsh")
            {
                RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false,
            };
            foreach (var argument in new[] { "-NoProfile", "-NonInteractive", "-File",
                Path.Combine(RepoRoot(), "tools", $"Derive-{kind}Resolutions.ps1"),
                "-ApiVersion", "beta", "-OraclePath", oracle, "-OutDir", output })
                start.ArgumentList.Add(argument);
            if (kind == "Collision")
            {
                var inventory = Path.Combine(output, "inventory.txt");
                File.WriteAllText(inventory, "Test :: InvokeMgBetaWidget.g.cs: 'Invoke-MgBetaWidget [/widgets/{}]' collides with already-written 'Invoke-MgBetaWidget [/widgets]'");
                start.ArgumentList.Add("-InventoryPath");
                start.ArgumentList.Add(inventory);
                start.ArgumentList.Add("-LedgerPath");
                start.ArgumentList.Add(Path.Combine(output, "collision-ledger.csv"));
            }
            else
                File.WriteAllText(Path.Combine(output, "parity-input-ledger.beta.csv"), """
                    "ApiVersion","Method","Uri","Command","OracleCommands","Disposition","RouteCount"
                    "beta","POST","/widgets/{}","Invoke-MgBetaWidget","Start-MgBetaPublishedWidgetById","mismatch","1"
                    """);
            using var process = Process.Start(start) ?? throw new InvalidOperationException("Failed to start pwsh.");
            var stdout = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
            var stderr = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
            await process.WaitForExitAsync(TestContext.Current.CancellationToken);
            Assert.True(process.ExitCode == 0, (await stdout) + (await stderr));
            using var result = JsonDocument.Parse(File.ReadAllText(Path.Combine(output, kind.ToLowerInvariant() + "-renames.beta.json")));
            var rename = Assert.Single(result.RootElement.EnumerateArray());
            Assert.Equal("PublishedWidgetById", rename.GetProperty("replacementNoun").GetString());
            Assert.Equal("Start", rename.GetProperty("replacementVerb").GetString());
        }
        finally { Directory.Delete(output, recursive: true); }
    }

    private static string RepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "tools", "Build-WrapperModule.ps1")))
            directory = directory.Parent;
        return directory?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }
}
