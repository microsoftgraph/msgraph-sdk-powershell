# WrapperGenerator

Generates the PowerShell **cmdlets** for the Microsoft Graph SDK from Graph's OpenAPI description — the C# classes behind commands like `Get-MgUserMessage` and `New-MgUserMessage`.

## Why this exists

The Microsoft Graph PowerShell SDK is thousands of cmdlets, and customers have scripts that depend on their exact names — `Get-MgUserMessage`, not `Get-MgUsersMessages`. Those names follow conventions, but the conventions are fiddly (singular nouns, a `Mg` prefix, a handful of hand-tuned exceptions), and the SDK's current generator (AutoRest) has quietly dropped cmdlets when names collided.

This tool regenerates those cmdlets from the same OpenAPI description **while reproducing the published names exactly**, so a regenerated module is a drop-in replacement. Because name parity is the hard part, most of the tool is a naming engine; the rest is a straightforward C# code emitter. The one exception to "exactly": a handful of published names are AutoRest naming defects (e.g. `Get-MgSecurityThreatIntelligenceHostWhoi`, where "Whois" lost its `s`) that the generator deliberately corrects — each is pinned by a test, allowlisted in the parity gate, and documented in the edge-case catalog ([docs/edge-cases/naming-edge-cases.md](docs/edge-cases/naming-edge-cases.md), one file per class of issue).

## What it produces

You give it operations from the OpenAPI document; it writes one C# file per cmdlet. For the four Mail operations on messages, the mapping is:

| OpenAPI operation | Cmdlet |
|---|---|
| `GET /users/{user-id}/messages` (a list) | `Get-MgUserMessage` |
| `GET /users/{user-id}/messages/{message-id}` (one item) | `Get-MgUserMessage` |
| `POST /users/{user-id}/messages` | `New-MgUserMessage` |
| `DELETE /users/{user-id}/messages/{message-id}` | `Remove-MgUserMessage` |

Each cmdlet is a `PSCmdlet` subclass that authenticates, binds parameters, and calls Graph through the Kiota-generated C# client. A user runs `Get-MgUserMessage -UserId <id>` and gets their messages back.

## How a cmdlet name is built

This is the core of the tool. A name has three parts: a **verb**, a **noun**, and the `Mg` prefix.

**Verb — from the HTTP method:**

| HTTP | Verb | | HTTP | Verb |
|---|---|---|---|---|
| GET | `Get` | | PUT | `Set` |
| POST | `New` | | DELETE | `Remove` |
| PATCH | `Update` | | | |

**Noun — from the URL path, not the operationId.** The operationId in the spec carries whatever plurality and casing the spec author chose; the URL path is deterministic. So the noun is built by walking the path:

1. Drop the `{parameter}` segments. `/users/{user-id}/messages` → `users` `messages`.
2. Pascal-case and **singularize each remaining segment**: `User`, `Message`.
3. Collapse repeats and stitch together, prefix `Mg`: `MgUserMessage`.

Singularization runs per camel-case word (so `termsAndConditions` → `TermAndCondition`), through an ordered list of rules — first match wins:

| Rule | Example |
|---|---|
| Acronyms / words under 3 letters stay | `OS` → `OS` |
| Irregulars | `Children` → `Child`, `People` → `Person` |
| Invariants (never singularized) | `Windows` → `Windows` |
| `ies` → `y` | `Policies` → `Policy` |
| `uses` → `us` | `Statuses` → `Status` |
| `es` after x/z/ch/sh/ss | `Businesses` → `Business` |
| ends in `ss`/`us`/`is` stays | `Access`, `Status`, `Analysis` |
| trailing `s` drops | `Messages` → `Message` |

A few published names aren't algorithmic, and the spec publishes some routes the SDK never shipped. `CmdletConfigurator.cs` contains the shared matching engine, while each module owns its curated data in `src\<Module>\wrapper\<Module>_cmdletConfigurations.cs` — renames mirroring the SDK's hand-written AutoRest directives, and suppressions for routes that ship nothing — with every entry citing its evidence: the directive when one exists, otherwise the shipped-command inventory. Module ownership is organizational; all configured entries are compiled into the generator and matched globally. Examples: the `GET /users/{id}/calendar` rename to `…UserDefaultCalendar` (Calendar.md), the `Solution` prefix strip under `/solutions/*` with the BackupRestore exception (Bookings.md), and the self-referential `sites/{id}/sites` rename to `SubSite`/`GroupSubSite` (Sites.md) — without which the sub-sites cmdlets would collide with `Get-MgSite` itself. The generator fails loudly on any such file collision rather than silently overwriting.

Curated `OverrideKind.ReplaceVerb` entries use the same `Entry` method/path matching and put the
approved PowerShell verb (for example, `"Invoke"`) in `Value`. Pair one with a separate
`ReplaceNoun` entry when a reviewed shared directive needs both. These entries are unscoped:
they apply with null configuration, with derived data disabled, and in either API profile.
An enabled derived rename remains authoritative, including a null derived verb that preserves
the structural default; curated verbs are only a fallback when no derived rename matches.
Unmatched operations keep their existing verbs. `Naming.Resolve` validates the selected verb
through the existing approved-verb set before emitting the cmdlet attribute and class name.

On top of the curated entries sits a **derived** layer: `tools/Derive-CollisionResolutions.ps1` replays every route from the checked-in collision inventory (`data/collision-inventory.v1.0.txt`, captured with `--no-collision-data`) against the shipped-command inventory and emits `data/collision-suppressions.v1.0.json` and `data/collision-renames.v1.0.json` — one exact-match entry per contested method+route, each carrying its oracle evidence. The files are embedded into the generator at build time (generation never reads the 22 MB oracle), applied only when `GeneratorConfig.UseCollisionData` is set, and the script's `-Validate` mode fails if the checked-in files drift from a fresh derivation. Two routes in all of v1.0 are **deferred cross-path merges** — the published SDK serves `Get-MgGroupPhoto` from both `/photo` and `/photos`, and `Get-MgShareListItem` from both `/listItem` and `/list/items`, as parameter-set variants of one cmdlet; the generator keeps the singleton side and suppresses the collection side until cross-path parameter sets land (see [docs/edge-cases/crosspath-merge-edge-cases.md](docs/edge-cases/crosspath-merge-edge-cases.md)). With the derived data applied, a full v1.0 generation across all 38 configured modules produces zero collisions.

## The one subtle part: list + item GET become one cmdlet

Graph has two GETs for a resource — the collection (`GET …/messages`) and a single item (`GET …/messages/{message-id}`) — but the published SDK exposes **one** cmdlet, `Get-MgUserMessage`, that does both: no `-MessageId` lists them, a `-MessageId` fetches one.

The generator reproduces that. When it finds a list GET and an item GET that share a noun, it emits **three** files:

- `Get-MgUserMessage` — a thin **dispatcher**. It has two parameter sets, `List` (default) and `Get`, and makes no Graph call itself; it just forwards to one of the two cmdlets below.
- `Get-MgUserMessage_List` — the real list implementation.
- `Get-MgUserMessage_Get` — the real single-item implementation.

The dispatcher is small enough to read in full — this is the actual generated output:

```csharp
[Cmdlet(VerbsCommon.Get, "MgUserMessage", DefaultParameterSetName = "List")]
[OutputType(typeof(MessageCollectionResponse), ParameterSetName = new[] { "List" })]
[OutputType(typeof(Message), ParameterSetName = new[] { "Get" })]
public class GetMgUserMessageCommand : PSCmdlet
{
    [Parameter(Mandatory = true, Position = 0)]
    public string UserId { get; set; } = string.Empty;
    [Parameter(Mandatory = true, ParameterSetName = "Get", Position = 1)]
    public string MessageId { get; set; } = string.Empty;
    // ... -Filter/-Top/-Skip/... on the "List" set, -Property/-Expand on both ...

    protected override void ProcessRecord()
    {
        var internalCmdletName = ParameterSetName == "Get" ? "Get-MgUserMessage_Get" : "Get-MgUserMessage_List";
        InvokeCommand.InvokeScript(
            "param($BoundParameters, $CmdletName) & $CmdletName @BoundParameters",
            /* ... */ MyInvocation.BoundParameters, internalCmdletName);
    }
}
```

`-MessageId` belongs only to the `Get` set, so binding it selects that set and the dispatcher calls `Get-MgUserMessage_Get`; otherwise it calls `Get-MgUserMessage_List`. (Standalone GETs with no list/item pair — like a singleton `GET /users/{id}/calendar` — just get one plain cmdlet.)

## What's inside every cmdlet

Whatever the shape, a generated cmdlet has the same skeleton:

- **Path IDs** become mandatory positional parameters (`-UserId`, `-MessageId`).
- **Auth**: every cmdlet takes an optional `-AccessToken`; without it, the cmdlet uses the active
  `Connect-MgGraph` session. (The shared auth helpers are written once per module into `Shared.g.cs`.)
- **GETs** expose the OData query options the operation supports — `-Filter`, `-Property` (alias`-Select`), `-Sort` (alias `-OrderBy`), `-Top`, `-Skip`, `-Count`.
- **`New`/`Update`** bind the request body's properties as parameters. Primitives flatten directly
  (`-Subject`, `-IsRead`, …); a referenced model binds as its kiota type, so
  `New-MgUser -PasswordProfile @{ Password = '...' }` works — PowerShell converts the hashtable on
  binding. Referenced enums bind as the generated enum (`-Importance high`), and formatted strings
  bind as the CLR type kiota uses (`date-time` → `DateTimeOffset`, `uuid` → `Guid`, `base64url` →
  `byte[]`). A property the spec gives no type at all — which kiota emits as `UntypedNode` — takes
  an ordinary PowerShell value (`-Maximum 100`, `-ContentInfo @{ … }`) and is converted on
  assignment. Navigation properties, `id`, `additionalData` and `readOnly` properties are
  deliberately excluded: they are relationships or serializer infrastructure, not body fields.
  `Update` returns a model only when PATCH supplies one. A successful `204 No Content`
  returns no object and never triggers an automatic GET. Retrieve the updated resource
  with a separate explicit `Get-Mg...` command if needed. See
  [PATCH result semantics](docs/patch-results.md) for the offline regression gate.
  See [docs/body-property-binding.md](docs/body-property-binding.md) for the full mapping, the
  `date`/`time` input contract, and what remains unbound.
- **`New`/`Update`/`Remove`** are gated by `ShouldProcess`, so `-WhatIf` and `-Confirm` work.
- **The actual request** is the Kiota client's fluent chain built from the path:
  `client.Users[UserId].Messages[MessageId].GetAsync(...)`.

## What it needs to actually run

The generated files are **source, not a built module**. They reference, by name, a Kiota-generated C# client (an `ApiClient` type and its `Models`) plus the Graph auth helpers. So this tool is step 2
of a two-step build:

```
Filtered OpenAPI (Graph)
   ├─► [1] kiota generate  ─► request builders + models  (the "ApiClient" — run separately)
   └─► [2] WrapperGenerator ─► the cmdlet wrappers        (this tool)
```

The wrappers compile and run only alongside step 1's output. `tools/Build-WrapperModule.ps1` runs both steps and wires the result into one buildable module; the next section is that path end to end.

## Build a module end to end

`tools/Build-WrapperModule.ps1` runs both steps above and everything after them, so one command
takes a module from an OpenAPI document to something `Import-Module` accepts.

**Prerequisites** — the .NET SDK, PowerShell 7+, and the kiota CLI on `PATH`:

```powershell
dotnet tool install --global Microsoft.OpenApi.Kiota
```

**Build one module:**

```powershell
.\tools\Build-WrapperModule.ps1 -Module Mail
```

Everything lands in `src/Mail/wrapper/v1.0/`. Per module the script runs:

| Step | Produces |
|---|---|
| 1. `kiota generate` | `Client/` — the `ApiClient` and its models |
| 2. WrapperGenerator | `Cmdlets/` — one `*.g.cs` per cmdlet, plus `Shared.g.cs` |
| 3–4. project files from `tools/Templates/` | `Client/Client.csproj` and `Microsoft.Graph.Wrapper.Mail.csproj` |
| 5. `dotnet build` | `bin/{Configuration}/netstandard2.0/Microsoft.Graph.Wrapper.Mail.dll` |
| 6. `New-ModuleManifest` | `Microsoft.Graph.Mail.psd1`, next to the dll |
| 7. `dotnet pack` (only with `-Pack`) | `artifacts/Mail/Microsoft.Graph.Mail.{version}.nupkg` |

Steps 1 and 2 read the **same** OpenAPI document, so the wrappers always match the client they
compile against — that is the reason one script owns both rather than two run in sequence.

**Import what you just built:**

```powershell
Import-Module .\src\Mail\wrapper\v1.0\bin\Debug\netstandard2.0\Microsoft.Graph.Mail.psd1
```

Stable modules are installed as `Microsoft.Graph.{Module}` and keep commands such as
`Get-MgUser`. Beta modules are installed as `Microsoft.Graph.Beta.{Module}` and export
`Get-MgBetaUser`, `New-MgBetaUser`, and the corresponding prefixed commands for every verb.
The profile prefix is applied after curated and oracle-derived naming, preserving their
verbs and noun suffixes.

Only the public module identity (manifest name and package ID) omits `Wrapper`. Source
directories remain under `src/{Module}/wrapper/{v1.0|beta}/`, and existing project filenames,
assembly names and CLR namespaces are unchanged to keep the v2 and v3 sources separate.
The manifest's `RootModule` still points to the corresponding wrapper DLL.

Both profiles can be imported in either order in the same PowerShell 7 process. Beta wrapper
and client namespaces start with `Microsoft.Graph.PowerShell.Beta.`, and their assembly names
start with `Microsoft.Graph.Wrapper.Beta.`; stable identities are unchanged. Manifest GUIDs
and package IDs are also distinct. Each command retains its own `v1.0` or `beta` endpoint while
both profiles share Authentication's session and dependency closure.

**The switches you will actually reach for:**

| To | Use |
|---|---|
| build every module configured for the API version | omit `-Module` |
| re-run only the wrappers, reusing the client on disk | `-SkipKiota` |
| build what the gates build | `-Configuration Release` |
| read a different spec root | `-SpecRoot` (default `openApiDocs_KiotaCompat`) |

Automatic beta builds temporarily skip Files because Kiota generation can hang. Files remains
included in automatic v1.0 builds. Explicit `-Module Files -ApiVersion beta` requests still run
for targeted investigation; no Files specifications or generated sources are removed.

`Get-Help .\tools\Build-WrapperModule.ps1 -Full` documents each parameter and why its default is
what it is.

**Package it** — `-Pack` writes one nupkg per module under `artifacts/{Module}/`:

```powershell
.\tools\Build-WrapperModule.ps1 -ApiVersion v1.0 -Pack
```

Packages are `3.0.0` (`-ModuleVersion`) and always carry a prerelease label (`-Prerelease`,
defaulting to `alpha{build id}` in CI and `alpha{UTC timestamp}` locally). Neither default is
cosmetic. The wrappers are the v3 line, not a build of the v2 service-module release train whose
version lives in `config/ModuleMetadata.json`, so a stable-versioned wrapper package would
collide number-for-number with a real SDK release; and two packages sharing an id and version but
not their contents are indistinguishable to a feed and to anyone who already installed one.

Three properties are what make a package installable rather than merely produced, and each is
there because its absence was observed: the nuspec declares `Microsoft.Graph.Authentication` as a
dependency, because `Install-Module` resolves from NuGet metadata and not from the manifest, so
without it a clean machine gets a wrapper that cannot import; the prerelease label is mandatory
rather than optional; and the manifest GUID is derived from the module name — a name-based RFC
4122 UUID, identical on every build — so `Update-Module` keeps its identity across handouts
instead of seeing a new module each time.

### Tag releases to MCR

The v3 pipeline `.azure-pipelines/wrapper-release.yml` runs on new tags matching `v3.*`.
Release tags use `v3.0.0-beta-<alphanumeric id>`, for example `v3.0.0-beta-a1b2c3`.
The version script removes the ref prefix and leading `v`, then splits at the first hyphen
without repeating tag-format validation. The NuGet version is `3.0.0-beta-a1b2c3`: manifest
`ModuleVersion` is `3.0.0` and `PrivateData.PSData.Prerelease` is `beta-a1b2c3`. Tag versions override the
manual `PackageVersion` parameter. Branch pushes and pull requests do not trigger releases.
Manual branch builds retain the `alpha{build id}` label and produce artifacts without publishing.

The release keeps the v3 build: Kiota client generation, WrapperGenerator cmdlet generation,
compilation, and nupkg packaging through `Build-WrapperModule.ps1` for both `v1.0` and `beta`.
It does not invoke v2's AutoRest generation or workload build templates.
The adapted Authentication module receives the same release version, avoiding reuse of the public v2
Authentication package, which does not contain this branch's loader changes. Wrapper manifests
require its numeric version; their NuGet dependencies include its full prerelease version.
An offline packaged-module check imports both profiles in both orders before signing the
NuGet packages. Tag builds require signing. MCR is the only publishing destination; there is
no PowerShell Gallery or internal-feed publishing stage.

Strong-name, Authenticode, and NuGet signing use `EsrpCodeSigning@6`, which declares
Node 20 and Node 24 handlers. The agent selects the task runner without a pipeline runtime override.

Like v2, the release uses `ACR Images Push Service Connection` to publish signed nupkgs with
PSResourceGet 1.1.1 or later into `msgraphprodregistry.azurecr.io/public/psresource/<lowercase package id>`.
Authentication is published first, existing versions are skipped for deployment retries, and
the publisher verifies every tag in ACR. MCR ingestion exposes these as
`mcr.microsoft.com/psresource/<lowercase package id>`; no v3 gallery publish, rollup packages,
or gallery-backed Docker image is produced. V3 tags are excluded from the legacy GitHub Docker
workflow so they cannot replace the stable image's `latest` tag with v2 gallery content.

Only v2's release infrastructure is ported from `sdk-release.yml`: the 1ES and signing
connections, ACR service connection, registry, package prefix, and `Deploy_to_ACR` stage.
The PSResource publisher is unchanged from v2 and uses the existing MCR ingestion path;
no new registry, service connection, or MCR setup is introduced. V3's entry point remains
`wrapper-release.yml`, not `sdk-release.yml`. Pushing a v3 tag starts the wrapper release
build and ACR deployment; public MCR visibility follows the existing ingestion process.
To install a released workload (not the v2 gallery package):

```powershell
Register-PSResourceRepository -Name MCR -Uri https://mcr.microsoft.com -Trusted
Install-PSResource -Name Microsoft.Graph.Mail -Version '3.0.0-beta-a1b2c3' `
    -Repository MCR -Prerelease -Scope CurrentUser
```

PSResourceGet must be version 1.1.1 or later on the installing machine as well.

The adapted Authentication module (2.41.2 in local builds, versioned with v3 for tag releases)
owns the complete Kiota dependency closure and bridges its typed contracts to the generated
modules. Wrapper packages must carry only their own assemblies, not copies or
preloads of Authentication/Kiota dependencies. `tools/Test-WrapperAuthentication.ps1` verifies
normally unpacked SchemaExtensions packages in both profiles using real offline Connect sessions,
authenticated HTTP capture, typed JSON, session invalidation, and assembly-identity checks.
`tools/Test-WrapperProfileCoexistence.ps1` verifies both installed SchemaExtensions packages
together, including item/list dispatch, typed CRUD, PATCH204 without readback, reconnect,
request-context changes, and dependency ownership:

```powershell
.\tools\Build-WrapperModule.ps1 -Module SchemaExtensions -ApiVersion v1.0 -SkipKiota -Pack
.\tools\Build-WrapperModule.ps1 -Module SchemaExtensions -ApiVersion beta -SkipKiota -Pack
# Put the locally packaged Authentication module on PSModulePath first.
pwsh -NoProfile -File .\tools\Test-WrapperProfileCoexistence.ps1 `
    -StablePackagePath <stable.nupkg> -BetaPackagePath <beta.nupkg> -ImportOrder StableFirst
pwsh -NoProfile -File .\tools\Test-WrapperProfileCoexistence.ps1 `
    -StablePackagePath <stable.nupkg> -BetaPackagePath <beta.nupkg> -ImportOrder BetaFirst
```

Supply both `-StableUsersPackagePath` and `-BetaUsersPackagePath` to also exercise
`Get-MgUser` and `Get-MgBetaUser` with typed, authenticated requests. Repeat with
`-Environment USGov` to check a sovereign Graph endpoint without live requests.

`-SkipKiota` requires the existing client's namespace to match the requested profile. If it
does not, regenerate without that switch. The package smoke test selects the requested
`-ApiVersion` even when stable and beta packages share an artifacts directory.

**Check it** — the smoke test reads the **package**, not `bin/`, in a fresh pwsh process per
module. Importing build output proves the compiler ran; it does not prove the artifact a user
installs carries the assembly, its dependencies and a manifest that agrees with them. So pack
first:

```powershell
.\tools\Build-WrapperModule.ps1 -Module Mail -Pack
.\tools\Test-WrapperModule.ps1 -Module Mail
```

It refuses a package packed before any of its compile inputs under `src` — a green run cannot be
a stale one — and reports `n/a` rather than a pass for a shape the module never binds. The full
gate set, in order and with a population reported per gate, is `.\tools\Invoke-WrapperGates.ps1`.

## The source files

| File | What it does |
|---|---|
| `Program.cs` | CLI entry point: load the spec, filter paths, run the generator |
| `IncludePathFilter.cs` | Trims the spec to the requested `--include-path` paths/methods |
| `PowerShellWrapperGenerationService.cs` | The orchestrator: walks the paths, pairs list/item GETs, writes the files |
| `CmdletNaming.cs` | Verb + noun + the `client.X[Y].Z` request chain |
| `Singularizer.cs` | The per-word singularization rules |
| `CmdletConfigurator.cs` | Shared matching engine for curated cmdlet renames and suppressions |
| `src\<Module>\wrapper\<Module>_cmdletConfigurations.cs` | Module-owned cited rename/suppression data mirroring the shipped SDK surface |
| `CmdletEmitter.cs` | The C# templates for each cmdlet shape (the actual code text) |
| `SchemaProperties.cs` | Which body properties become `New`/`Update` parameters |
| `OperationInfo.cs`, `EmitContext.cs`, `GeneratorConfig.cs` | Small data/config carriers |
| `GeneratorExtensions.cs` | String + schema helper methods |
| `DerivedCollisionResolutions.cs` | Loads the derived rename/suppression data files embedded at build time |
| `GeneratorConstants.cs`, `StderrLogger.cs` | Noun prefix and other fixed values; diagnostics writer |
| `data/` | The derived naming data the generator consumes — see [The derived data files](#the-derived-data-files) |

## The derived data files

`data/` holds the naming answers that are neither hand-written nor generated: they are derived
from the shipped SDK's own command inventory
(`src/Authentication/Authentication/custom/common/MgCommandMetadata.json`, the oracle) and
checked in as reviewable JSON/CSV. The generator embeds them at build time, so a generation run
never reads the 22 MB oracle itself.

| File | Produced by | What it is |
|---|---|---|
| `collision-inventory.v1.0.txt` | `Build-WrapperModule.ps1 -NoCollisionData` | Every route pair that collides on a name when no resolution data is applied |
| `collision-renames.v1.0.json`, `collision-suppressions.v1.0.json` | `tools/Derive-CollisionResolutions.ps1` | The oracle's answer for each collision: the published name, or nothing shipped |
| `collision-resolution-ledger.v1.0.csv` | same | Audit trail: one row per resolved route with its evidence |
| `parity-renames.v1.0.json`, `parity-suppressions.v1.0.json` | `tools/Derive-ParityResolutions.ps1` | Full-surface oracle-derived renames beyond the collision set; a rename carries the published verb as well as the noun |
| `parity-input-ledger.v1.0.csv`, `parity-resolution-ledger.v1.0.csv` | same | The gate ledger the derivation consumed, and what it resolved |

Both derivation scripts have a `-Validate` mode that fails when the checked-in files drift from
a fresh derivation; `tools/Update-WrapperParityData.ps1` re-runs the parity derivation end to
end after a docs or oracle refresh. When the shipped SDK's inventory changes, these files are
**regenerated, not edited** — a hand edit is indistinguishable from drift and the validate mode
will flag it.

## Run the generator on its own

Step 2 by itself — for changing the generator, or emitting a handful of operations without
building a whole module.

**Build:**

```powershell
dotnet build tools/WrapperGenerator
```

**Run** — generate the Mail message cmdlets (the `--include-path` args pick which operations):

```powershell
dotnet run --project tools/WrapperGenerator -- `
  -d openApiDocs_KiotaCompat/v1.0/Mail.yml `
  -o <output-folder> `
  -n Microsoft.Graph.PowerShell.Mail.Client `
  --include-path '/users/{user-id}/message[s]#GET,POST' `
  --include-path '/users/{user-id}/messages/{message-id}*#GET,DELETE'
```

`-d` is the spec, `-o` the output folder, `-n` the namespace of the step-1 client the wrappers call. Each `--include-path` is a glob with an optional `#METHOD,METHOD` filter; omit them to generate every operation in the document. Output: `Shared.g.cs`, one `*.g.cs` per cmdlet (in a namespace derived from `-n` by dropping its trailing `.Client`, e.g. `-n Microsoft.Graph.PowerShell.Mail.Client` emits into `Microsoft.Graph.PowerShell.Mail`), and a small `kiota-lock.json` noting the source spec.

## The committed output

The generated modules are checked in under `src/{Module}/wrapper/{v1.0|beta}/`, two projects per
module and API version:

```
src/Mail/wrapper/v1.0/
    Client/                             kiota client (models + request builders)
        Client.csproj                   -> Microsoft.Graph.Wrapper.Mail.Client.dll
    Cmdlets/                            the wrapper cmdlets, one *.g.cs each, plus Shared.g.cs
    Microsoft.Graph.Wrapper.Mail.csproj -> Microsoft.Graph.Wrapper.Mail.dll, references the client
```

The API version sits **under** `wrapper/`, not above it. AutoRest owns `src/{Module}/{version}/`
and is configured with `clear-output-folder`, so anything committed there is deleted the next
time the AutoRest modules are generated — including, as observed, an entire wrapper tree.
`src/{Module}/` itself is not cleared, so this layout survives while both generators coexist.

Both projects target `netstandard2.0`. The compatibility contract comes from the module every
wrapper references — `src/Authentication/Authentication/Microsoft.Graph.Authentication.psd1`
declares `PowerShellVersion 5.1` and `CompatiblePSEditions Core, Desktop` — and a manifest binds a
single un-conditioned dll path, so one framework has to satisfy both editions: `net472` covers
Desktop only, `net6.0`/`net8.0`/`net10.0` cover Core only. `Microsoft.Kiota.Bundle` ships a
`netstandard2.0` asset, so the generated sources compile against it and the produced package
imports in both PowerShell 7 and Windows PowerShell 5.1.

Everything needed to build is committed, so a clean checkout builds with only the .NET SDK —
kiota is needed to regenerate, never to compile:

```powershell
dotnet build src/Mail/wrapper/v1.0                       # produces the dll + psd1 under bin/
Import-Module .\src\Mail\wrapper\v1.0\bin\Release\netstandard2.0\Microsoft.Graph.Mail.psd1
```

To regenerate it after a generator change — this rewrites the committed folder in place, so the
diff shows exactly what the change did to the output:

```powershell
.\tools\Build-WrapperModule.ps1 -Module Mail -Configuration Release
.\tools\New-WrapperOutputManifest.ps1        # refresh docs/WrapperCmdlets-V1.0*.csv
```

The switches are the same ones described under [Build a module end to end](#build-a-module-end-to-end).

`docs/WrapperCmdlets-V1.0.csv` is the reviewable inventory of that output — one row per emitted
cmdlet with its module, verb, noun and request path — with per-module totals in
`docs/WrapperCmdlets-V1.0-Summary.csv`. The generated tree is far larger than GitHub renders in
a diff, so those two files, not the tree, are what a reviewer reads.

**Test** — the front door is the gate runner: it runs every layer below plus the
operation-inventory diff, reports each with the population it examined, and prints a validation
block to paste into a PR. A gate that could not run reports NOT-RUN, never PASS, and the overall
verdict is then INCOMPLETE — distinct from FAILED.

```powershell
.\tools\Invoke-WrapperGates.ps1                                 # all gates, one verdict
.\tools\Invoke-WrapperGates.ps1 -InventoryBaseline before.csv   # include the inventory diff
```

The individual layers, for running one at a time — each proves something the others cannot:

```powershell
# 1. Naming and classification rules pinned to published Microsoft.Graph names
dotnet test tools/WrapperGenerator.Tests
#    => Passed! - Failed: 0, Passed: 180, Total: 180

# 2. Parity gate: generate, then check every cmdlet name against Graph's own command inventory
.\tools\Compare-WrapperCmdletNames.ps1 -GeneratedPath <output-folder>
#    => Mail [v1.0]: 4 of 4 cmdlets match the oracle ...  EXIT CODE: 0

# 3. Compile gate: every module builds against the kiota client it was generated with
.\tools\Build-WrapperModule.ps1 -Module <names> -Configuration Release

# 4. Omission oracle: every settable kiota body member is bound or cited by a named policy
.\tools\Test-BodyBindingCoverage.ps1

# 5. Runtime gate: the module imports and each bound shape accepts what a person would type
.\tools\Test-WrapperModule.ps1 -Module <names>          # needs -Pack output; see above
```

The unit tests guard the naming and classification rules (their expected values are real published names from `src/Authentication/Authentication/custom/common/MgCommandMetadata.json`). The parity gate checks actual generated output against that same inventory; names on the deliberate-corrections list ([docs/edge-cases/naming-edge-cases.md](docs/edge-cases/naming-edge-cases.md)) are reported as `[CORRECTED]` instead of failing.

The generated cmdlets **are** compiled: `Build-WrapperModule.ps1` builds each module against the kiota client it was generated with, the only authority on whether an emitted parameter's CLR type matches the member it assigns. Compilation cannot see an *omitted* member, so the omission oracle exists separately; neither can see whether PowerShell converts a value at runtime, so the runtime gate exists separately again. Naming parity is enforced independently by `Compare-WrapperCmdletNames.ps1`. The runtime gate reads the packed artifact rather than `bin/`, and refuses one packed before any of its compile inputs under `src`, so it cannot validate a stale build and report green.

## Refresh both v3 profiles

Refresh the Kiota-compatible inputs before regenerating the clients and wrappers:

```powershell
.\tools\UpdateOpenApiKiotaCompat.ps1
.\tools\UpdateOpenApiKiotaCompat.ps1 -BetaGraphVersion
.\tools\Build-WrapperModule.ps1 -ApiVersion v1.0 -Configuration Release
.\tools\Build-WrapperModule.ps1 -ApiVersion beta -Configuration Release
```

The refresh projects singularized PowerShell operation IDs onto each Plain document by exact
method/path, then applies `TweakOpenApi.ps1 -OperationIdsOnly` before deprecation pruning.
Run both steps for every refresh so new operations receive the same ID transformations as
existing operations and remain discoverable by operation-ID directives. The legacy
`openApiDocs` inputs are not used for v3 generation. Compliance is retired and is no longer
in the module mapping or either profile's source/specification population.

## Migrate module AutoRest directives

Curated entries in `src/<Module>/wrapper/<Module>_cmdletConfigurations.cs` apply to whichever
module/profile ingests them. Neither `GeneratorConfig`, curated entries nor variant groups
take an API version; do not duplicate a shared definition for v1.0 and beta. Rules act only
on matching input operations. The run's `--api-version` still selects the correct embedded
oracle-derived data through the generation service, independently of authored rules.
`SuppressOperation` prevents cmdlet emission, not Kiota HTTP client generation or OpenAPI
input retention; Bookings uses shared exact-path rules for its retired root-level routes
while preserving `/solutions/...` cmdlets.

`CmdletConfigurator` owns the variant records and registrations. For compatible parameter-set
variants, use `GroupVariants(new OperationVariantGroup(...))` in the module's configuration
array; do not pass operation groups through `GeneratorConfig`, which holds only run settings.
[`OperationVariant` parameter documentation and examples](docs/edge-cases/crosspath-merge-edge-cases.md#exact-reviewed-configuration)
explain exact methods/paths, maintainer-chosen `FamilyName` labels, and `DefaultFamily`.
One shared list/item/parent definition can produce `Get-MgWidget`, `Get-MgWidget -WidgetId`
and `Get-MgWidget -ParentId` without a route selector.

Cmdlet removals and renames in the shared `src/<Module>/<Module>.md` file are migrated one
module at a time. Profile-specific directives (including `src/<Module>/beta/readme.md` and
`src/<Module>/v1.0/readme.md`) and all directives in `src/readme.graph.md` are explicitly out
of scope. Parameter aliases/transforms and schema/response directives remain `Deferred`.
Inventory shared directives without changing the worktree:

```powershell
.\tools\Get-WrapperDirectiveMigrationInventory.ps1 -Module Applications |
    Format-Table Module,DirectiveIndex,Classification,Status,Implementation
.\tools\Test-WrapperDirectiveMigrationInventory.ps1
```

`remove-path-by-operation` regexes identify operation-ID candidates in both Kiota-compatible
specifications; a regex match alone is never a reviewed migration. AutoRest `where` selectors
operate on generated subjects and variants, so an unreviewed selector remains `Unresolved`
instead of being guessed. Both kinds use the same reviewed ledger,
`src/<Module>/wrapper/<Module>_directiveMigrationMap.json`, keyed by module and the shared
file's one-based directive ordinal. A reviewed operation-ID suppression becomes `Mapped`, not
an unused ledger entry or a `Resolved`/`Candidate`. `ExistingCoverage` distinguishes reviewed
configuration, structural naming, and unrelated or not-yet-reconciled configuration entries.

For each reviewed directive:

1. Record `classification`, an exact `sourceContains` anchor, and an `implementation` disposition,
   preserving the reviewed mapping format. Declare both `v1.0` and `beta` under
   `profiles`, each with an explicit `operations` array and boolean `absenceExpected` unless
   explicitly excluded for a missing compatible specification as described below. Every
   operation needs exact `method`, case-sensitive `path`, and case-sensitive `operationId`
   evidence from that profile. An absent profile requires `operations: []` and
   `absenceExpected: true`; it cannot also declare operations. Operation-ID suppressions must
   cover exactly the regex's matched operation set in each profile, not a reviewed subset.
   Both profiles may declare reviewed absence when neither has matching operations.
2. Add only configuration the wrapper naming rules cannot already produce. Pin structural naming
   behavior in `NamingTests` instead of adding redundant overrides.
3. Keep the AutoRest directive active and annotate it with its wrapper disposition until the
   service-module pipeline is retired.
4. Run the inventory validation and WrapperGenerator tests. Generate committed profile output
   only in a separately reviewed profile-specific change.

When moving an existing parity rule into module configuration, remove the corresponding
`parity-renames`/`parity-suppressions` JSON entry and mark the reviewed mapping's
`implementation` as `CmdletConfigurator` with `replacesParityData: true`.
`Derive-ParityResolutions.ps1` records those explicitly transferred exact
method/path operations as `module-configuration` instead of recreating their parity entries;
the frozen input ledger remains unchanged. Pin the module's behavior with derived data disabled,
including any required verb override, and run parity derivation's `-Validate` gate.

When `openApiDocs_KiotaCompat/<profile>/<Module>.yml` is unavailable, use an explicit profile
exclusion rather than claiming the API operations are absent:

```json
"beta": {
  "excluded": true,
  "operations": [],
  "notes": "Missing compatible spec; no API-operation absence assertion."
}
```

An excluded profile must have an empty operations array, explanatory notes, and no
`absenceExpected` property. Exclusion fails if the compatible specification exists, even if
it contains no matching operations. Nonexcluded profiles retain the existing exact evidence
and `absenceExpected` requirements. Exclusions appear in inventory notes and do not expand
the shared-directive-only scope. A spec added later invalidates the exclusion until reviewed.
Quoted YAML function keys are decoded before exact path comparison, so doubled single quotes
in a key such as `User=''{User}''` become the literal `User='{User}'` in ledger evidence.

Use the existing switch as a **reviewed completion gate** after reconciling a module's ledger:

```powershell
.\tools\Get-WrapperDirectiveMigrationInventory.ps1 -Module <Module> -FailOnUnresolved
```

`-FailOnUnresolved` now requires every non-deferred directive to be `Mapped`: it rejects
`Resolved` candidates as well as `Unresolved` selectors. Deferred directives do not block this
cmdlet-only gate. Invalid, stale, duplicate, or unused mappings fail even without the switch.
Source/classification drift, missing profile evidence, changed operation IDs, and incomplete
operation-ID suppression coverage require renewed review, not an automatic regex-based pass.
Pruned operations can invalidate an existing ledger, including a pilot; reconcile these in
the owning module audit rather than inventing replacement operations.

A module with no shared directives (or an empty `directive:` block) returns zero rows and
passes the completion gate without a ledger. Record that empty inventory as the module's audit
disposition in its review; do not add fake overrides or operation mappings. Ignored profile-local
or global directives do not change that result. The validation script uses isolated exact
fixtures for retired Compliance and operation-ID mappings, including stale-evidence rejection,
plus read-only live inventory checks; passing those tests does not certify a live module ledger.

The inventory command is read-only unless `-OutputPath` is supplied. JSON and CSV are supported
for review artifacts; it never rewrites module markdown or configuration files.
- **The runtime base exists; the polish around it does not.** `src/GraphWrapperRuntime/` ships `GraphClientCmdlet` with session-keyed request adapters over the shipped Authentication module's session, `-AccessToken` support, paging with a truncation warning and `-All`, delta-link validation against the session's service root, Ctrl+C cancellation, and one `GraphRequestFailed` error shape. Still open: per-cmdlet help and examples, a `SupportsShouldProcess` audit on destructive cmdlets, and an automated Windows PowerShell 5.1 gate leg (the dll targets it; the gates run on PowerShell 7 only).
- **Body binding covers every shape reaching the classifier** — the omission oracle reports 0 failures across 2,235 body-writing cmdlets (24,003 members seen, 15,838 bound). That is a statement about the operations that generate, not about v1.0: see the coverage figure below. Classifications for shapes that do not occur (inline objects and enums, genuine unions, dictionaries, unresolvable references, unknown formats) are retained so a future corpus change is reported rather than silently mis-bound; [docs/edge-cases/body-binding-edge-cases.md](docs/edge-cases/body-binding-edge-cases.md) records each with its exit criteria.
- **73.6% of v1.0 operations generate, deliberately.** Of 14,115 operations across the 38 specs (the DirectoryObjects re-slice removes the 16 publicKeyInfrastructure operations it double-declared with Identity.DirectoryManagement): 10,385 become cmdlets, 3,173 are suppressed because the published SDK ships no cmdlet for them (oracle-derived), and 557 are unsupported — 345 call segments on operations the spec does not class as an action or function, 125 routes that call a parameterized function before their final segment, 42 whose content response is neither a stream nor a resolvable entity, 24 with no wrapper emitter for the HTTP method, 13 OData parameter aliases, 6 unresolvable collection schemas, 2 missing request schemas. The three populations sum to 14,115 by construction. The rise from 61.3% is the OData `$`-segments — `$count`, `$ref` and `$value` were 2,304 unsupported operations and now have emitters of their own — plus PUT and the media/content downloads.
- **Naming parity: every generated cmdlet is now compared.** The generator stamps each emitted class with a `[GraphRoute(method, path)]` attribute carrying the operation's route exactly as the spec declares it, and the gate reads that attribute out of the module's **compiled assembly**. Nothing is excluded: of 12,355 cmdlet files on the refreshed corpus, 9,537 match, 1,431 are GET dispatchers verified through their `_List`/`_Get` workers, 396 mismatch, 985 have no oracle row (new surface from the late-August docs refresh), and 6 are documented deliberate corrections. Numbers in this file are snapshots; the ledger is the authority — regenerate it any time with `Compare-WrapperCmdletNames.ps1 -GeneratedPath src\<Module>\wrapper\v1.0\Cmdlets -OutLedger <csv>` per module. Before this the gate reconstructed the route from the generated C#, which cannot work for a parameterized function (the builder member keeps the argument names but not the OData argument syntax) or a namespace-qualified action (kiota keeps the qualifier, the route does not) — so it excluded **1,669 cmdlets** from comparison and reported them as skipped. Those names were never wrong-free; they were unexamined. Renames and suppressions are derived from the oracle by `tools/Derive-ParityResolutions.ps1` — data, not rules — alongside the small curated per-module sets consumed by `CmdletConfigurator` and the comparer's deliberate-corrections table, each entry cited. A derived rename carries the published **verb** as well as the noun, because the SDK chooses an action's verb per operation (`sendMail` ships `Send-`, `checkMemberGroups` ships `Confirm-`, and `applyHold`/`removeHold` share one noun and differ only by verb).
- **The 362 unresolved name mismatches fall into six families**, measured from the ledger on the refreshed corpus. Five resolve as derived-data updates (extend the parity derivation to cover the pattern); none require generator code changes; the last is a decision to make, not a bug to fix.

  | Family | Count | Example (generated vs published) | Resolution path |
  |---|---|---|---|
  | Function-with-params | 142 | `…GetAuditActivityTypesWithCategory` vs `…AuditActivityType` — published collapses `GetX…WithY` decorations | derived rename |
  | Cast-shape | 80 | published drops intermediate segments in cast chains (`…EventFlowConditionApplicationIncludeApplication` vs `…EventFlowIncludeApplication`) | derived rename |
  | Case-only | 72 | `AsIosLobApp` vs `AsiOSLobApp` | derived rename or casing invariant |
  | Embedded-Get | 27 | `…SensorGetDeploymentAccessKey` vs `…SensorDeploymentAccessKey` — published strips a `Get` inside function names | derived rename (cousin of family 1) |
  | Verb remap | 23 | `Invoke-…RecoveryJobCancel` vs `Stop-…RecoveryJob` | derived rename (verb carried) |
  | Io-defect | 18 | `AsIosStoreApp` vs shipped `AsIoStoreApp` — the **shipped** name is truncated | maintainer decision: adopt for compatibility, or correct like the existing five documented corrections |
- **Emitted files are not operations.** 11,719 files include 1,334 GET dispatchers that issue no request of their own, leaving 10,385 that correspond to an operation. Any coverage figure derived from file counts, or by subtracting only the unsupported from the total, is wrong in a way that flatters the result. The same trap applies to the file *names*: `BaseName` of `GetMgApplication_List.g.cs` is `GetMgApplication_List.g`, because only the last extension is stripped, so an orphan check written against `BaseName -match '_(List|Get)$'` examines nothing and passes vacuously. Strip `\.g\.cs$` explicitly; the corrected check examines 2,668 workers and finds 0 orphans.
- **`DeviceManagement.Actions` has no `openApiDocs_KiotaCompat` spec**, so its operations are never read and appear in none of the counts above. It also has no entry in `config/ModulesMapping.jsonc` — the mapping was removed in `659db09e81` ("modules that are causing duplicate cmdlets") — and the published inventory has no `DeviceManagement.Actions` rows for v1.0 at all: those operations ship from four modules that already existed (DeviceManagement, Reports, DeviceManagement.Administration, DeviceManagement.Enrollment), all of which generate them. 38 modules are configured for v1.0, not 39.
- **OData actions and functions generate**, as a general operation class keyed off `x-ms-docs-operation-type`: bound and unbound, entity/collection/singleton targets, inline request bodies, value-wrapping and no-content responses, and parameterized functions. [docs/edge-cases/action-function-edge-cases.md](docs/edge-cases/action-function-edge-cases.md) records the kiota naming rules each shape depends on and the two shapes still deferred (OData parameter aliases; routes that call a parameterized function part-way along).
