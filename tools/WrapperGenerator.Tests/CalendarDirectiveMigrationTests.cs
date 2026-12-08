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

public sealed class CalendarDirectiveMigrationTests
{
    private static readonly string RepoRoot = FindRepoRoot();
    private static readonly Lazy<OpenApiDocument> V1 = new(() => ReadSpec("v1.0"));
    private static readonly Lazy<OpenApiDocument> Beta = new(() => ReadSpec("beta"));
    private static readonly Lazy<OpenApiDocument> LegacyV1 = new(() => ReadSpec("v1.0", "openApiDocs"));
    private static readonly Lazy<OpenApiDocument> LegacyBeta = new(() => ReadSpec("beta", "openApiDocs"));
    private const string SharingPath = "/users/{user-id}/calendar/allowedCalendarSharingRoles(User='{User}')";

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public void ReviewedLedgerMatchesEveryExactOperationAndOriginalSelector(string profile)
    {
        var spec = Spec(profile);
        using var ledger = ReadLedger();
        var source = File.ReadAllText(Path.Combine(RepoRoot, "src", "Calendar", "Calendar.md"));
        var directives = ledger.RootElement.GetProperty("mappings").EnumerateArray().ToArray();
        Assert.Equal(6, directives.Length);
        Assert.Equal(Enumerable.Range(1, 6), directives.Select(d => d.GetProperty("directiveIndex").GetInt32()));
        foreach (var directive in directives)
        {
            Assert.Contains(directive.GetProperty("sourceContains").GetString()!, source);
            var map = directive.GetProperty("profiles").GetProperty(profile);
            Assert.False(map.GetProperty("absenceExpected").GetBoolean());
            foreach (var operation in map.GetProperty("operations").EnumerateArray())
            {
                var method = new HttpMethod(operation.GetProperty("method").GetString()!);
                var path = operation.GetProperty("path").GetString()!;
                Assert.True(spec.Paths.TryGetValue(path, out var item), $"Missing {profile} {method} {path}");
                Assert.NotNull(item!.Operations);
                Assert.True(item.Operations.TryGetValue(method, out var actual), $"Missing {profile} {method} {path}");
                Assert.Equal(operation.GetProperty("operationId").GetString(), actual!.OperationId);
            }
        }

        var pattern = Regex.Match(source, @"(?m)^\s*- remove-path-by-operation: (.+)\r?$").Groups[1].Value.Trim();
        var regex = new Regex(pattern);
        var legacy = LegacySpec(profile);
        var profileMap = directives[0].GetProperty("profiles").GetProperty(profile);
        Assert.False(profileMap.TryGetProperty("operationIdSource", out _));
        Assert.False(profileMap.TryGetProperty("removedLegacyOperations", out _));
        var matched = legacy.Paths.SelectMany(p => p.Value.Operations!
            .Where(o => regex.IsMatch(o.Value.OperationId!))
            .Select(o => (Method: o.Key, Path: p.Key, Operation: o.Value))).ToArray();
        var operations = profileMap.GetProperty("operations").EnumerateArray().ToArray();
        var reviewed = operations.Select(o =>
                $"{o.GetProperty("method").GetString()} {o.GetProperty("path").GetString()} [{o.GetProperty("operationId").GetString()}]")
            .OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(profile == "v1.0" ? 136 : 137, matched.Length);
        Assert.Equal(matched.Length + (profile == "v1.0" ? 1 : 0), operations.Length);
        var translatedCalls = 0;
        var survivors = matched.Select(old =>
        {
            var oldPath = CmdletConfigurator.NormalizePathTemplate(old.Path);
            var kind = OperationType(old.Operation);
            var parts = old.Path.Split('/');
            var translated = parts[^1].StartsWith("microsoft.graph.", StringComparison.Ordinal);
            if (translated)
            {
                Assert.True(kind is "action" or "function");
                Assert.Equal(kind == "action" ? HttpMethod.Post : HttpMethod.Get, old.Method);
                parts[^1] = parts[^1]["microsoft.graph.".Length..];
                oldPath = CmdletConfigurator.NormalizePathTemplate(string.Join("/", parts));
                translatedCalls++;
            }
            var successor = Assert.Single(spec.Paths
                .Where(p => CmdletConfigurator.NormalizePathTemplate(p.Key) == oldPath
                    && p.Value.Operations!.ContainsKey(old.Method)));
            var current = successor.Value.Operations![old.Method];
            if (translated)
                Assert.Equal(kind, OperationType(current));
            Assert.Equal(old.Operation.OperationId, current.OperationId);
            return $"{old.Method.Method.ToUpperInvariant()} {successor.Key} [{current.OperationId}]";
        }).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(survivors.Length, survivors.Distinct(StringComparer.Ordinal).Count());
        Assert.All(survivors, survivor => Assert.Contains(survivor, reviewed));
        Assert.Equal(profile == "v1.0"
            ? ["GET /users/{user-id}/calendarGroups/{calendarGroup-id}/calendars/delta() [user.calendarGroup.calendar_delta]"]
            : Array.Empty<string>(), reviewed.Except(survivors, StringComparer.Ordinal).ToArray());
        Assert.Equal(profile == "v1.0" ? 53 : 54, translatedCalls);
        var currentLiteralMatches = spec.Paths.SelectMany(p => p.Value.Operations!
            .Where(o => regex.IsMatch(o.Value.OperationId!))
            .Select(o => $"{o.Key.Method.ToUpperInvariant()} {p.Key} [{o.Value.OperationId}]"))
            .OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(reviewed, currentLiteralMatches);
        foreach (var operation in operations)
        {
            Assert.False(operation.TryGetProperty("legacyPath", out _));
            Assert.False(operation.TryGetProperty("legacyOperationId", out _));
            Assert.False(operation.TryGetProperty("legacyPathTranslation", out _));
        }
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public void ReviewedSuppressionsWorkWithAndWithoutDerivedData(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "", useCollisionData);
        using var ledger = ReadLedger();
        foreach (var directive in ledger.RootElement.GetProperty("mappings").EnumerateArray()
                     .Where(d => d.GetProperty("directiveIndex").GetInt32() is 1 or 5 or 6))
        {
            foreach (var operation in directive.GetProperty("profiles").GetProperty(profile).GetProperty("operations").EnumerateArray())
            {
                var method = new HttpMethod(operation.GetProperty("method").GetString()!);
                var path = operation.GetProperty("path").GetString()!;
                Assert.True(CmdletConfigurator.IsSuppressed(method, path, config, apiVersion: profile), $"{profile} {method} {path}");
            }
        }
        Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Post, "/users/{user-id}/calendar/events/{event-id}/cancel", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, "/users/{user-id}/calendar", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, "/users/{user-id}/events/delta()", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, "/users/{user-id}/events/{event-id}/cancel", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, "/groups/{group-id}/calendar/getSchedule", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, "/groups/{group-id}/calendar/events/{event-id}", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Patch, "/groups/{group-id}/calendar/events/{event-id}", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Delete, "/groups/{group-id}/calendar/events/{event-id}", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, "/groups/{group-id}/calendar/events", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, "/users/{user-id}/calendarGroups/{calendarGroup-id}/calendars", config, apiVersion: profile));
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, "/users/{user-id}/calendarGroups/{calendarGroup-id}/calendars", config, apiVersion: profile));
    }

    [Theory]
    [InlineData("v1.0", false)]
    [InlineData("v1.0", true)]
    [InlineData("beta", false)]
    [InlineData("beta", true)]
    public void RenamesStayExactAndStructuralNeighborsNeedNoOverrides(string profile, bool useCollisionData)
    {
        var config = new GeneratorConfig("Test.Client", "", useCollisionData);
        Assert.Equal(ProfileNames.For("MgUserDefaultCalendar", profile), Resolve(HttpMethod.Get, "/users/{user-id}/calendar", config, profile).Noun);
        Assert.Equal(ProfileNames.For("MgUserDefaultCalendarEvent", profile), Resolve(HttpMethod.Get, "/users/{user-id}/calendar/events", config, profile).Noun);
        Assert.Equal(ProfileNames.For("MgUserDefaultCalendarEvent", profile), Resolve(HttpMethod.Post, "/users/{user-id}/calendar/events", config, profile).Noun);
        Assert.Equal(ProfileNames.For("MgUserCalendar", profile), Resolve(HttpMethod.Get, "/users/{user-id}/calendars", config, profile).Noun);
        Assert.Equal(ProfileNames.For("MgUserCalendar", profile), Resolve(HttpMethod.Get, "/users/{user-id}/calendars/{calendar-id}", config, profile).Noun);
        Assert.Equal(ProfileNames.For("MgGroupCalendarEvent", profile), Resolve(HttpMethod.Get, "/groups/{group-id}/calendar/events/{event-id}", config, profile).Noun);
        Assert.Equal(ProfileNames.For("MgUserEvent", profile), Resolve(HttpMethod.Get, "/users/{user-id}/events/{event-id}", config, profile).Noun);

        var sharing = Resolve(HttpMethod.Get, SharingPath, config, profile, OperationKind.Function);
        Assert.Equal(ProfileNames.For("MgCalendarUserCalendarAllowedCalendarSharingRoles", profile), sharing.Noun);
        Assert.Equal("Invoke", sharing.VerbName);
        Assert.Equal(ProfileNames.For("InvokeMgCalendarUserCalendarAllowedCalendarSharingRolesCommand", profile), sharing.ClassName);
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, SharingPath, config, apiVersion: profile));
        Assert.Equal(profile == "v1.0" && useCollisionData ? "Stop" : "Invoke",
            Resolve(HttpMethod.Post, "/users/{user-id}/events/{event-id}/cancel", config, profile, OperationKind.Action).VerbName);
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public void SharingRoleRenameAlsoWorksWithoutAnyGeneratorConfiguration(string profile)
    {
        var naming = Naming.Resolve(new OperationInfo(HttpMethod.Get, SharingPath, Kind: OperationKind.Function), apiVersion: profile);
        Assert.Equal("Invoke", naming.VerbName);
        Assert.Equal(ProfileNames.For("MgCalendarUserCalendarAllowedCalendarSharingRoles", profile), naming.Noun);
        Assert.Equal(ProfileNames.For("InvokeMgCalendarUserCalendarAllowedCalendarSharingRolesCommand", profile), naming.ClassName);
        Assert.Null(CmdletConfigurator.TryGetOverriddenVerb(HttpMethod.Post, SharingPath, null, apiVersion: profile));
        Assert.Null(CmdletConfigurator.TryGetOverriddenVerb(HttpMethod.Get,
            "/users/{user-id}/events/{event-id}/calendar/allowedCalendarSharingRoles(User='{User}')", null, apiVersion: profile));
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public void AlignedLegacyCrudOperationsStaySuppressed(string profile)
    {
        var spec = Spec(profile);
        Assert.DoesNotContain(spec.Paths.Keys, p =>
            p.StartsWith("/users/{user-id}/events/{event-id}/calendar/", StringComparison.Ordinal)
            && p.Contains("allowedCalendarSharingRoles", StringComparison.Ordinal));
        Assert.Equal("user_UpdateCalendar", LegacySpec(profile).Paths["/users/{user-id}/calendar"].Operations![HttpMethod.Patch].OperationId);
        const string groupItem = "/users/{user-id}/calendarGroups/{calendarGroup-id}/calendars/{calendar-id}";
        Assert.Equal("user.calendarGroup_GetCalendar", LegacySpec(profile).Paths[groupItem].Operations![HttpMethod.Get].OperationId);
        Assert.Equal("user.calendarGroup_GetCalendar", spec.Paths[groupItem].Operations![HttpMethod.Get].OperationId);
        Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Get, groupItem, apiVersion: profile));
        Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Get,
            groupItem + "/allowedCalendarSharingRoles(User='{User}')", apiVersion: profile));
        Assert.Equal("user_UpdateCalendar", spec.Paths["/users/{user-id}/calendar"].Operations![HttpMethod.Patch].OperationId);
        Assert.Equal("user.calendar_GetEvent", spec.Paths["/users/{user-id}/calendar/events/{event-id}"].Operations![HttpMethod.Get].OperationId);
        Assert.True(CmdletConfigurator.IsSuppressed(HttpMethod.Patch, "/users/{user-id}/calendar", apiVersion: profile));
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public void ExistingCollisionSuppressionsHaveExactSpecAndBothProfileOracleEvidence(string profile)
    {
        using var ledger = ReadLedger();
        var reconciliation = ledger.RootElement.GetProperty("collisionReconciliation");
        using var derived = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot,
            reconciliation.GetProperty("source").GetString()!.Replace('/', Path.DirectorySeparatorChar))));
        using var oracle = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot,
            "src", "Authentication", "Authentication", "custom", "common", "MgCommandMetadata.json")));
        var operations = reconciliation.GetProperty("profiles").GetProperty(profile).GetProperty("operations").EnumerateArray().ToArray();
        Assert.Equal(6, operations.Length);
        foreach (var operation in operations)
        {
            var method = new HttpMethod(operation.GetProperty("method").GetString()!);
            var path = operation.GetProperty("path").GetString()!;
            var normalized = CmdletConfigurator.NormalizePathTemplate(path);
            Assert.Equal(operation.GetProperty("operationId").GetString(), Spec(profile).Paths[path].Operations![method].OperationId);
            Assert.Contains(derived.RootElement.EnumerateArray(), d =>
                d.GetProperty("method").GetString() == method.Method
                && d.GetProperty("uri").GetString() == normalized
                && d.GetProperty("action").GetString() == "suppress");
            Assert.DoesNotContain(oracle.RootElement.EnumerateArray(), row =>
                row.GetProperty("ApiVersion").GetString() == profile
                && row.GetProperty("Method").GetString() == method.Method
                && row.GetProperty("Uri").GetString() is { } uri
                && CmdletConfigurator.NormalizePathTemplate(uri) == normalized);
            Assert.True(CmdletConfigurator.IsSuppressed(method, path, new GeneratorConfig("Test.Client", ""), apiVersion: profile));
            Assert.True(CmdletConfigurator.IsSuppressed(method, path, apiVersion: profile));
        }
        foreach (var path in new[] { "/groups/{group-id}/calendar/calendarView", "/users/{user-id}/calendar/calendarView" })
        {
            Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Get, path, new GeneratorConfig("Test.Client", ""), apiVersion: profile));
            Assert.Contains(oracle.RootElement.EnumerateArray(), row =>
                row.GetProperty("ApiVersion").GetString() == profile
                && row.GetProperty("Method").GetString() == "GET"
                && row.GetProperty("Uri").GetString() == path);
        }
        Assert.False(CmdletConfigurator.IsSuppressed(HttpMethod.Post, "/users/{user-id}/calendar/permanentDelete",
            new GeneratorConfig("Test.Client", ""), apiVersion: profile));
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task EverySurvivingRequiredRangeContractUsesMandatoryNativeQueryInputs(string profile)
    {
        var source = Spec(profile);
        var config = new GeneratorConfig("Test.Client", "");
        var required = source.Paths.SelectMany(p => p.Value.Operations!.Select(o => (
            Path: p.Key, Item: p.Value, Method: o.Key, Operation: o.Value,
            Queries: EffectiveQueries(p.Value, o.Value).Where(q => q.Required).ToArray())))
            .Where(o => o.Queries.Length > 0).ToArray();
        Assert.Equal(30, required.Length);
        Assert.Equal(60, required.Sum(o => o.Queries.Length));
        var surviving = required.Where(o => !CmdletConfigurator.IsSuppressed(o.Method, o.Path, config, apiVersion: profile)).ToArray();
        Assert.Equal(8, surviving.Length);
        Assert.Equal(16, surviving.Sum(o => o.Queries.Length));
        foreach (var operation in surviving)
        {
            Assert.Equal(HttpMethod.Get, operation.Method);
            Assert.Equal(["endDateTime", "startDateTime"], operation.Queries.Select(q => q.Name).OrderBy(n => n).ToArray());
            Assert.All(operation.Queries, query =>
            {
                Assert.Equal(JsonSchemaType.String, query.Schema!.Type);
                Assert.True(string.IsNullOrEmpty(query.Schema.Format));
            });
        }

        var subset = new OpenApiDocument { Info = source.Info, Components = source.Components, Paths = new OpenApiPaths() };
        foreach (var operation in required)
            if (!subset.Paths.ContainsKey(operation.Path))
                subset.Paths.Add(operation.Path, operation.Item);
        var output = Path.Combine(Path.GetTempPath(), "calendar-required-query-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            await new PowerShellWrapperGenerationService(subset, config with { OutputPath = output },
                NullLogger.Instance, apiVersion: profile).GenerateAsync(CancellationToken.None);
            var emitted = Directory.GetFiles(output, "*.g.cs").ToDictionary(p => Path.GetFileName(p)!, File.ReadAllText);
            foreach (var operation in surviving)
            {
                var kind = OperationType(operation.Operation) == "function" ? OperationKind.Function : OperationKind.Resource;
                var naming = Naming.Resolve(new OperationInfo(operation.Method, operation.Path, Kind: kind), config, apiVersion: profile);
                var text = emitted[$"{naming.VerbName}{naming.Noun}.g.cs"];
                foreach (var name in new[] { "StartDateTime", "EndDateTime" })
                {
                    Assert.Contains($"public string Query{name} ", text);
                    Assert.Contains($"QueryParameters.{name} = Query{name};", text);
                    Assert.Matches($@"\[Parameter\(Mandatory = true,[^\]]*\)\]\s*\[ValidateNotNullOrEmpty\]\s*public string Query{name}", text);
                    Assert.DoesNotContain($"public string {name} ", text);
                }
                Assert.Contains("public string[]? Property ", text);
                Assert.Contains("QueryParameters.Select = Property", text);
                if (kind == OperationKind.Function)
                {
                    Assert.Contains("ParameterSetName = \"DeltaSync\"", text);
                    var continuation = text[text.IndexOf("while (true)", StringComparison.Ordinal)..];
                    Assert.DoesNotContain("QueryParameters.StartDateTime", continuation);
                    Assert.DoesNotContain("QueryParameters.EndDateTime", continuation);
                }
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
    public async Task OrdinaryPatchKeepsItsTypedMutationWithoutAutomaticReadback(string profile)
    {
        var source = Spec(profile);
        var subset = new OpenApiDocument { Info = source.Info, Components = source.Components, Paths = new OpenApiPaths() };
        foreach (var path in new[] { "/users/{user-id}/events/{event-id}", "/groups/{group-id}/calendar/events/{event-id}" })
        {
            var original = source.Paths[path];
            subset.Paths.Add(path, new OpenApiPathItem
            {
                Parameters = original.Parameters,
                Operations = new Dictionary<HttpMethod, OpenApiOperation>
                {
                    [HttpMethod.Patch] = original.Operations![HttpMethod.Patch],
                },
            });
        }
        var output = Path.Combine(Path.GetTempPath(), "calendar-patch-contract-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            await new PowerShellWrapperGenerationService(subset, new GeneratorConfig("Test.Client", output),
                NullLogger.Instance, apiVersion: profile).GenerateAsync(CancellationToken.None);
            var files = Directory.GetFiles(output, "*.g.cs");
            Assert.Equal(2, files.Length);
            foreach (var file in files)
            {
                var text = File.ReadAllText(file);
                Assert.Single(Regex.Matches(text, @"\.PatchAsync\("));
                Assert.DoesNotContain(".GetAsync(", text);
                Assert.DoesNotContain("re-fetch", text);
                Assert.DoesNotContain("QueryStartDateTime", text);
                Assert.DoesNotContain("QueryEndDateTime", text);
                Assert.DoesNotContain("PassThru", text);
                Assert.DoesNotContain("ReadBack", text);
                Assert.Contains("SupportsShouldProcess = true", text);
                Assert.Contains("AddRequestHeaders(requestConfiguration.Headers)", text);
                Assert.Contains("if (result is not null)", text);
                Assert.Contains("WriteObject(result)", text);
                Assert.Contains($"GetRequestAdapter(\"{profile}\")", text);
                Assert.Contains("body.Subject = Subject", text);
                Assert.Contains("[OutputType(typeof(Test.Client.Models.Event))]", text);
            }
        }
        finally { Directory.Delete(output, recursive: true); }
    }

    [Theory]
    [InlineData("v1.0")]
    [InlineData("beta")]
    public async Task TargetedGenerationUsesRealProfileOperationsAndPreservesNeighbors(string profile)
    {
        var source = Spec(profile);
        var subset = new OpenApiDocument
        {
            Info = source.Info,
            Components = source.Components,
            Paths = new OpenApiPaths(),
        };
        string[] paths =
        [
            "/users/{user-id}/calendar",
            "/users/{user-id}/calendar/events",
            "/users/{user-id}/calendar/events/{event-id}/cancel",
            "/users/{user-id}/calendar/events/delta()",
            "/users/{user-id}/calendars/{calendar-id}/events/delta()",
            "/users/{user-id}/calendar/getSchedule",
            "/users/{user-id}/calendars/{calendar-id}/getSchedule",
            "/users/{user-id}/events/delta()",
            "/users/{user-id}/events/{event-id}/cancel",
            "/groups/{group-id}/calendar/events/{event-id}",
            "/groups/{group-id}/calendar/events/{event-id}/cancel",
            "/groups/{group-id}/calendarView",
            "/groups/{group-id}/calendar/calendarView",
            "/users/{user-id}/calendarView",
            "/users/{user-id}/calendar/calendarView",
            "/users/{user-id}/calendars/{calendar-id}/calendarView",
            "/users/{user-id}/calendar/events/$count",
            "/users/{user-id}/calendars/{calendar-id}/events/$count",
            "/users/{user-id}/calendars/{calendar-id}/permanentDelete",
            "/users/{user-id}/calendar/permanentDelete",
            "/users/{user-id}/calendarGroups/{calendarGroup-id}/calendars",
            SharingPath,
        ];
        foreach (var path in paths)
            subset.Paths.Add(path, source.Paths[path]);
        using var ledger = ReadLedger();
        foreach (var operation in ledger.RootElement.GetProperty("mappings")[0]
                     .GetProperty("profiles").GetProperty(profile).GetProperty("operations").EnumerateArray())
        {
            var path = operation.GetProperty("path").GetString()!;
            if (!subset.Paths.ContainsKey(path))
                subset.Paths.Add(path, source.Paths[path]);
        }

        var output = Path.Combine(Path.GetTempPath(), "calendar-directive-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(output);
        try
        {
            var config = new GeneratorConfig("Test.Client", output);
            await new PowerShellWrapperGenerationService(subset, config, NullLogger.Instance, apiVersion: profile)
                .GenerateAsync(CancellationToken.None);
            var files = Directory.GetFiles(output, "*.g.cs").Select(Path.GetFileName).ToArray();
            Assert.Contains(ProfileNames.For("GetMgUserDefaultCalendar.g.cs", profile), files);
            Assert.Contains(ProfileNames.For("GetMgUserDefaultCalendarEvent.g.cs", profile), files);
            Assert.Contains(ProfileNames.For("NewMgUserDefaultCalendarEvent.g.cs", profile), files);
            Assert.Contains(ProfileNames.For("GetMgUserEventDelta.g.cs", profile), files);
            Assert.Contains(profile == "v1.0" ? ProfileNames.For("StopMgUserEvent.g.cs", profile) : ProfileNames.For("InvokeMgUserEventCancel.g.cs", profile), files);
            Assert.Contains(ProfileNames.For("GetMgGroupCalendarEvent.g.cs", profile), files);
            Assert.Contains(ProfileNames.For("GetMgGroupCalendarView.g.cs", profile), files);
            Assert.Contains(ProfileNames.For("GetMgUserCalendarView.g.cs", profile), files);
            Assert.Contains(ProfileNames.For("GetMgUserCalendarGroupCalendar.g.cs", profile), files);
            Assert.Contains(ProfileNames.For("NewMgUserCalendarGroupCalendar.g.cs", profile), files);
            Assert.DoesNotContain(ProfileNames.For("GetMgUserCalendarGroupCalendar_Get.g.cs", profile), files);
            Assert.DoesNotContain(ProfileNames.For("GetMgUserCalendarGroupCalendar_List.g.cs", profile), files);
            Assert.DoesNotContain(files, f => f!.Contains("CalendarGroupCalendarAllowedCalendarSharingRoles", StringComparison.Ordinal));
            Assert.Contains(profile == "v1.0" ? ProfileNames.For("RemoveMgUserCalendarPermanent.g.cs", profile) : ProfileNames.For("InvokeMgUserCalendarPermanentDelete.g.cs", profile), files);
            Assert.DoesNotContain(ProfileNames.For("GetMgUserCalendarEventCount.g.cs", profile), files);
            Assert.DoesNotContain(files, f => f!.Contains("CalendarEventDelta", StringComparison.Ordinal));
            Assert.DoesNotContain(files, f => f!.Contains("CalendarGetSchedule", StringComparison.Ordinal));
            Assert.DoesNotContain(files, f => f!.Contains("CalendarEventCancel", StringComparison.Ordinal));
            Assert.Contains(ProfileNames.For("InvokeMgCalendarUserCalendarAllowedCalendarSharingRoles.g.cs", profile), files);
            foreach (var file in files)
            {
                var emitted = File.ReadAllText(Path.Combine(output, file!));
                if (emitted.Contains("GetRequestAdapter(", StringComparison.Ordinal))
                {
                    Assert.Contains($"GetRequestAdapter(\"{profile}\")", emitted);
                    Assert.DoesNotContain("GetRequestAdapter()", emitted);
                }
            }
            Assert.Contains($"GetRequestAdapter(\"{profile}\")",
                File.ReadAllText(Path.Combine(output, ProfileNames.For("GetMgUserDefaultCalendar.g.cs", profile))));
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    private static CmdletNaming Resolve(HttpMethod method, string path, GeneratorConfig config, string profile,
        OperationKind kind = OperationKind.Resource) =>
        Naming.Resolve(new OperationInfo(method, path, Kind: kind), config, apiVersion: profile);

    private static OpenApiDocument Spec(string profile) => profile == "v1.0" ? V1.Value : Beta.Value;

    private static OpenApiDocument LegacySpec(string profile) => profile == "v1.0" ? LegacyV1.Value : LegacyBeta.Value;

    private static IEnumerable<IOpenApiParameter> EffectiveQueries(IOpenApiPathItem item, OpenApiOperation operation)
    {
        var parameters = new Dictionary<(string?, ParameterLocation?), IOpenApiParameter>();
        foreach (var level in new[] { item.Parameters, operation.Parameters })
            foreach (var parameter in level ?? [])
                parameters[(parameter.Name, parameter.In)] = parameter;
        return parameters.Values.Where(p => p.In == ParameterLocation.Query);
    }

    private static string? OperationType(OpenApiOperation operation) =>
        operation.Extensions is not null
        && operation.Extensions.TryGetValue("x-ms-docs-operation-type", out var extension)
        && extension is JsonNodeExtension node ? node.Node?.ToString().Trim('"') : null;

    private static OpenApiDocument ReadSpec(string profile, string specRoot = "openApiDocs_KiotaCompat")
    {
        var settings = new OpenApiReaderSettings();
        settings.AddYamlReader();
        using var stream = File.OpenRead(Path.Combine(RepoRoot, specRoot, profile, "Calendar.yml"));
        var result = OpenApiDocument.LoadAsync(stream, settings: settings, cancellationToken: CancellationToken.None)
            .GetAwaiter().GetResult();
        Assert.NotNull(result.Document);
        return result.Document;
    }

    private static JsonDocument ReadLedger() =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot, "src", "Calendar", "wrapper", "Calendar_directiveMigrationMap.json")));

    private static string FindRepoRoot()
    {
        var directory = AppContext.BaseDirectory;
        while (directory is not null && !Directory.Exists(Path.Combine(directory, "openApiDocs_KiotaCompat")))
            directory = Path.GetDirectoryName(directory);
        return directory ?? throw new InvalidOperationException("Repository root not found.");
    }
}
