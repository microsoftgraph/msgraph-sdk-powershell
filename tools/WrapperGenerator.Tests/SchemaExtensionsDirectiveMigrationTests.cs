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

public sealed class SchemaExtensionsDirectiveMigrationTests
{
    [Theory]
    [InlineData("v1.0", true)]
    [InlineData("beta", true)]
    [InlineData("v1.0", false)]
    [InlineData("beta", false)]
    public async Task EmptySharedConfigurationPreservesAllCompatibleOperations(string profile, bool useCollisionData)
    {
        var root = FindRepoRoot();
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(root, "openApiDocs_KiotaCompat", profile, "SchemaExtensions.yml"));
        var result = await OpenApiDocument.LoadAsync(stream, settings: settings, cancellationToken: CancellationToken.None);
        var document = Assert.IsType<OpenApiDocument>(result.Document);
        Assert.Equal(6, document.Paths.Values.Sum(path => path.Operations!.Count));

        var expectedOperations = new[]
        {
            (HttpMethod.Get, "/schemaExtensions", "schemaExtension_ListSchemaExtension", "Get", ProfileNames.For("MgSchemaExtension", profile), ProfileNames.For("GetMgSchemaExtension_List.g.cs", profile)),
            (HttpMethod.Post, "/schemaExtensions", "schemaExtension_CreateSchemaExtension", "New", ProfileNames.For("MgSchemaExtension", profile), ProfileNames.For("NewMgSchemaExtension.g.cs", profile)),
            (HttpMethod.Get, "/schemaExtensions/{schemaExtension-id}", "schemaExtension_GetSchemaExtension", "Get", ProfileNames.For("MgSchemaExtension", profile), ProfileNames.For("GetMgSchemaExtension_Get.g.cs", profile)),
            (HttpMethod.Patch, "/schemaExtensions/{schemaExtension-id}", "schemaExtension_UpdateSchemaExtension", "Update", ProfileNames.For("MgSchemaExtension", profile), ProfileNames.For("UpdateMgSchemaExtension.g.cs", profile)),
            (HttpMethod.Delete, "/schemaExtensions/{schemaExtension-id}", "schemaExtension_DeleteSchemaExtension", "Remove", ProfileNames.For("MgSchemaExtension", profile), ProfileNames.For("RemoveMgSchemaExtension.g.cs", profile)),
            (HttpMethod.Get, "/schemaExtensions/$count", "schemaExtension_GetCount", "Get", ProfileNames.For("MgSchemaExtensionCount", profile), ProfileNames.For("GetMgSchemaExtensionCount.g.cs", profile)),
        };

        var output = Path.Combine(Path.GetTempPath(), "wrapper-generator-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            var config = new GeneratorConfig("Microsoft.Graph.PowerShell.SchemaExtensions.Client", output,
                UseCollisionData: useCollisionData);
            foreach (var (method, path, operationId, verb, noun, _) in expectedOperations)
            {
                Assert.Equal(operationId, document.Paths[path].Operations![method].OperationId);
                Assert.False(CmdletConfigurator.IsSuppressed(method, path, config, apiVersion: profile));
                var naming = Naming.Resolve(new OperationInfo(method, path), config, apiVersion: profile);
                Assert.Equal(verb, naming.VerbName);
                Assert.Equal(noun, naming.Noun);
            }

            var service = new PowerShellWrapperGenerationService(document, config, NullLogger.Instance,
                apiVersion: profile);
            await service.GenerateAsync(CancellationToken.None);

            var expectedFiles = new[]
            {
                ProfileNames.For("GetMgSchemaExtension.g.cs", profile),
                ProfileNames.For("GetMgSchemaExtensionCount.g.cs", profile),
                ProfileNames.For("GetMgSchemaExtension_Get.g.cs", profile),
                ProfileNames.For("GetMgSchemaExtension_List.g.cs", profile),
                ProfileNames.For("NewMgSchemaExtension.g.cs", profile),
                ProfileNames.For("RemoveMgSchemaExtension.g.cs", profile),
                ProfileNames.For("UpdateMgSchemaExtension.g.cs", profile),
            };
            Assert.Equal(expectedFiles.OrderBy(name => name, StringComparer.Ordinal),
                Directory.GetFiles(output, "*.g.cs").Select(Path.GetFileName).OrderBy(name => name, StringComparer.Ordinal));
            foreach (var (method, path, _, _, _, file) in expectedOperations)
            {
                var source = File.ReadAllText(Path.Combine(output, file));
                Assert.Contains($"[GraphRoute(\"{method.Method}\", \"{path}\")]",
                    source);
                Assert.Contains($"GetRequestAdapter(\"{profile}\")", source);
                Assert.DoesNotContain("GetRequestAdapter()", source);
                if (method == HttpMethod.Patch)
                {
                    Assert.Contains(".PatchAsync(", source);
                    Assert.DoesNotContain(".GetAsync(", source);
                    Assert.Contains("if (result is not null)", source);
                    Assert.Contains("AddRequestHeaders(requestConfiguration.Headers);", source);
                    Assert.DoesNotContain("QueryParameters", source);
                    Assert.DoesNotContain("public string[]? Property", source);
                    Assert.DoesNotContain("PassThru", source);
                    Assert.DoesNotContain("ReadBack", source);
                    Assert.DoesNotContain("Refetch", source);
                }
            }
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    private static string FindRepoRoot()
    {
        var directory = AppContext.BaseDirectory;
        while (directory is not null &&
            !File.Exists(Path.Combine(directory, "src", "SchemaExtensions", "SchemaExtensions.md")))
            directory = Path.GetDirectoryName(directory);
        return directory ?? throw new InvalidOperationException("Repo root not found from test base directory.");
    }
}
