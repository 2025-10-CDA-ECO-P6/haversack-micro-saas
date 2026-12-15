---
type: reference
title: Project layout
description: Where a file goes in this project and what it is called.
---

# Project layout

Where a file goes and what it is called. Every rule on this page is held by a test in
`tests/Architecture/H.Architecture.Tests`, so a misplaced file fails a test there. Why the
layers are drawn this way is [the architecture](../architecture/README.md).

## The folder map

A project's folder is its name with this project's name replaced by its initials, `<Initials>` in
the pages: the capital letters of the name in order, or a part's first letter where the part has
none, so a product named Acme.Shop keeps its project Acme.Shop.Application.Auth in
src/Application/AS.Application.Auth. A module promoted to a project of its own follows the rule, and
a second product goes in a root folder of its own, since the tool finds a project by its
`cleanarch.json`.
A folder named after the whole project would lengthen every path by the product's name, twice for a
test, and a long name checked out a few folders deep reaches the 260 characters Windows allows
without long paths turned on, or the 200 past which NuGet warns NU5123 for a packed file; the
project's name, its assembly and its namespace stay whole.
The root folders `src`, `tests` and `tools` are lowercase, as every other root folder is;
[upgrading](../guides/upgrading.md#a-project-whose-root-folders-are-capitalised) moves those of a
project that has them capitalised.

Every project has the same shape: `Common/` for what knows no feature, `Features/<Feature>/` for the
rest, and a root that holds only the `.csproj`, its composition (a host's `Program.cs` and the
`<Host>Composition.cs` it registers its services through, or the project's
`…Module.cs`) and the folders `Common/`, `Features/`, `Migrations/` and `Properties/`.
`Presentation.Core`'s root also holds `Http/`, what only the hosts serving HTTP take from it.
The authentication application is the one exception: its `Common/` holds the rules its features
share, re-authentication and credential invalidation among them, and they see a feature through its
`Ports` alone, as `FeatureIsolationTests` checks.

Each layer's folder under `src/` holds its projects in a folder per project.

A brace lists every word a project allows at that level; a feature holds only the words it has
content for.

```
src/Domain/
  H.Domain.Core                        Common/{Abstractions,Events,Exceptions,Primitives,Retries}
                                        no Features/
  H.Domain                             Common/{Tagging}
                                        Features/<F>/{Model/{Entities,Events,ValueObjects},Repositories}
src/Application/
  H.Application.Core                   Common/{Collections,Concurrency,Events,Idempotency,Localization,
                                                Policies,Ports,Redaction,Registration,Results,UseCases,
                                                Validation}
                                        Features/<F>/UseCases/Commands/<Operation>
  H.Application                        Common/{Tagging}
                                        Features/<F>/{UseCases/{Commands,Queries}/<Operation>,
                                                      Ports/<Port>,
                                                      Model/{Dtos,Errors,Mapping,Policies},
                                                      Configuration/Options,
                                                      Services/Consumers}
  H.Application.Auth                   Common/{Errors,Policies}
                                        Features/{Accounts,Sessions,TwoFactor,Passkeys,ExternalLogins,
                                                  SecurityEvents}/{UseCases,Ports,Model/{Errors,Policies}}
src/Infrastructure/
  H.Infrastructure.Core                Common/{Caching,Contexts,Options,Registration,Saving,Templating}
                                        no Features/
  H.Infrastructure.Persistence
                                        Common/{Contexts,Idempotency,Leases,Queries}
                                        Features/<F>/{Access/{Queries,Repositories,Stores},
                                                      Rows/{Configurations,Mapping,Models,Tracking},
                                                      Adapters/{Checkpoints,Locks,Observability,Policies}}
                                        Migrations/
  H.Infrastructure.Auth                Common/{Contexts,Identity,Options}
                                        Features/<F>/{Access/{Queries,Tables},
                                                      Adapters/{Directories,Providers,Services},
                                                      Configuration/{Options,Seeding},
                                                      Resources/Templates,
                                                      Rows/{Configurations,Models}}
                                        Migrations/
  H.Infrastructure.Email               Common/{Http,Options,Smtp} Features/<F>/, files side by side
  H.Infrastructure.Storage             Common/Budgets
                                        Features/Files/{Access/Stores,
                                                        Adapters/{Inventories,Providers,Scanners,
                                                                  Services,Transfers},
                                                        Configuration/Options}
  H.Infrastructure.InMemory            Common/Email             Features/<F>/, files side by side
src/Presentation/
  H.Presentation.Core                  Common/{Email,Jobs,Localization,Observability,Outbound,
                                                Security}
                                        Http/{Errors,Security}: what the hosts serving HTTP share
                                        no Features/
  H.Api                                Common/{Caching,Concurrency,Contracts,Controllers,Errors,Hosting,
                                                Idempotency,Jobs,Localization,Observability,OpenApi,
                                                Security}
                                        Features/<F>/{Composition,
                                                      Contracts/{Mapping,Requests,Responses},
                                                      Controllers,Jobs}
src/Web/                                the pnpm workspace: apps/ and packages/
tests/                                  one test project per source project, mirroring its folders,
                                        plus Architecture/, EndToEnd/, Integration/ and Load/
```

## The project file

`cleanarch.json`, at the root, records what this project was generated with and what was added
since. `dotnet cleanarch` finds the root by it and reads the options there; `add feature`
reads `database` to write the test of the feature's table, which a schema holds on PostgreSQL and SQL
Server and which carries the schema in its name on SQLite.

| Key | Holds |
|---|---|
| `template` | the `package` and the `version` that generated the project |
| `name` | the project's name, the prefix of every project under `src` and `tests` |
| `targetFramework` | the .NET the project builds, the `TargetFramework` of `Directory.Build.props`, such as `net10.0`; a file without it, written by a 1.x version, reads as `net10.0` |
| `options` | each generation option that adds no part: `auth`, `database`, `examples`, `files`, `ci`, `sonar`, `agentFiles`, `agentFilesExample`, `aspire` |
| `client` | `true` when the project holds the .NET client of the API |
| `web` | present with the web workspace: its npm `scope`, its `apps` with the `framework`, `audience`, `rendering` and host `port` each was added with, and the `packages` added to it |
| `presentation` | every presentation project under `src/Presentation` but `Presentation.Core` and the .NET client, the API and the worker among them: its `name`, the part of its project's name after this project's name, and its `framework` |

The options are a fact about the day of generation, and no command rewrites them: removing an example
feature leaves `examples` as it was. A part added later is recorded by the command that joins it,
`add web-app` for a web app or package and `add presentation` for a presentation project. A key this
table does not name is kept by every command that writes the file. `ProjectFileTests` fails when the
file and the tree disagree.

The solution beside it is `Haversack.slnx`, in the XML format `dotnet new sln` writes, and no
`.sln` sits beside it or in its place; `ProjectFileTests` holds that too. A project is one
`<Project Path="…" />` line in the folder of its layer, with no GUID and no configuration block, so
adding one is one line to review, and two branches that each add one merge without conflict. The
cost is an IDE older than Visual Studio 2022 17.13, which cannot open it; the pinned SDK reads it
wherever the command line builds. A project generated with an `.sln` moves with
`dotnet sln <Name>.sln migrate`, as [upgrading](../guides/upgrading.md#what-the-report-compares) says.

The API's `Features/Auth/` is one host feature over the authentication features: one route
tree, one composition entry, `AddAuthFeature`, and one folder to delete for a host without local
accounts.

## Code templates

`code-templates/`, at the root, holds this project's copies of the code templates a generator writes
from, which `dotnet cleanarch templates copy` writes once and the team edits:
`code-templates/<generator>/<reference path>.txt`, such as `code-templates/add-use-case/` for
`add use-case`, and `code-templates/<generator>/report.txt` for the report it prints.
`code-templates/manifest.json` beside them is the tool's: it records the version and
the source of each copy, and nobody edits it.
[Changing generated code](../guides/changing-generated-code.md) says how a copy is made and read.

## The worked example

A rich feature's application folder, `H.Application/Features/<Feature>/`:

```
UseCases/Commands/<Operation>/      <Operation>.cs, the command and its handler; its validator
UseCases/Queries/<Operation>/       the same shape on the read side
Ports/<Aggregate>Queries/           the queries port, and the filter that crosses it
Model/Dtos/                         the read models several operations return
Model/Errors/                       the feature's failure codes
Model/Mapping/                      from aggregate to DTO
Model/Policies/                     the sortable whitelist
Services/                           the gate every command loads its aggregate through
Services/Consumers/<Event>/         one folder per event the feature answers
```

What serves one operation stays in its folder, what serves one port stays with the port, and what
serves several moves up to the concept folders.

## Naming

A type's suffix names its nature, and the nature names its folder:

| Suffix | Folder |
|---|---|
| `…Command` and `…CommandHandler`, `…Query` and `…QueryHandler`, an operation's `…Validator` | `UseCases/{Commands,Queries}/<Operation>/`, the message and its handler together in `<Operation>.cs` |
| a port's interface and the messages that cross it, `…Outcome`, `…Status` | `Ports/<Port>/` |
| `…Repository` | `Repositories/` in the domain, `Access/Repositories/` for the adapter |
| `…Event` | `Model/Events/` |
| `…Dto`, an input DTO's `…Validator` | `Model/Dtos/` |
| `…Mapping` (to a DTO), `…Policy` and the `…Decision` it returns, `…Errors` | `Model/Mapping/`, `Model/Policies/`, `Model/Errors/` |
| `…Service` (application), `…Consumer` | `Services/`, `Services/Consumers/` |
| `…Helpers`, `…Extensions` | `Helpers/` |
| `…Store`, `…Queries` with its `…Map`, `…Table` with its `…Grant` | `Access/Stores/`, `Access/Queries/`, `Access/Tables/` |
| `…Record`, `…Configuration`, `…Mapper`, `…Tracker` | `Rows/Models/`, `Rows/Configurations/`, `Rows/Mapping/`, `Rows/Tracking/` |
| `…Service`, `…Factory`, `…Issuer`, `…Log`, `…Verifier` (infrastructure) | `Adapters/Services/` |
| `…Provider`, `…Directory`, `…Scanner`, `…Inventory`, `…Transfer`, `…Lock`, `…Checkpoint` | the matching folder under `Adapters/` |
| `…Policy` (infrastructure), such as an erasure policy | `Adapters/Policies/` |
| `…Diagnostics`, `…Instruments` | `Adapters/Observability/`; a job's, `Jobs/` |
| `…Options`, `…Seeder` | `Configuration/Options/`, `Configuration/Seeding/`; a job's options, `Jobs/` |
| `…Request`, `…Response`, `…Mapping` (wire) | `Contracts/Requests/`, `Contracts/Responses/`, `Contracts/Mapping/` |
| `…Controller` | `Controllers/` |
| `…BackgroundService`, `…Task`, `…Telemetry`, a feature's `…Jobs` | `Jobs/` |
| `…Composition`, a host-supplied `…Directory`, `…Provider` or `…Session` | `Composition/` |

A port carries the nature word and its adapter is the port without its `I`: `IIdempotencyStore` is
implemented by `IdempotencyStore`. A prefix is right when several adapters implement one port
(`MailKitEmailSender`, `PostmarkEmailSender`) or when the technology shows at the call site
(`EfUnitOfWork`, `LeaderLease`). A port's folder keeps the capability name,
`Ports/<Capability>/`, never the interface's: a namespace and a type of one name make every consumer
ambiguous (CS0118).

A word names one notion. `Manager`, `Utils`, `Processor`, a bare `Handler` and `Composer` name
"code" rather than a thing and are not used. `Helpers` holds static classes of pure functions, only
when no more precise nature fits; a `Common/` has none, and a shared helper lives with its subject,
as `ResultExtensions` lives in `Common/Results/`. No layer's vocabulary holds the word until a layer
files its first helper, which then adds `Helpers` to that layer's list in `LayoutConventionTests`.

## Adding a project

A project under `src/` fails `LayoutConventionTests` until that test gives it an entry for each of its
folders, and this page's folder map lists its words: `Common/` takes an entry in the `Common/`
vocabulary, and `Features/` one in the `Features/` vocabulary, unless its features hold their files
side by side, as in Email and InMemory, which the short list of flat projects names instead, where a
subfolder under a feature fails. A project without such a folder has no entry; a vocabulary entry
whose folder is gone fails.

[Adding a project](../guides/adding-a-project.md) walks through every step.
A `.Core` project is marked `IsSdkProject`; an infrastructure project is a module only a host
references. Its folder takes the initials, as [the folder map](#the-folder-map) says, and
`ProjectFolderTests` names the folder a misplaced project belongs in.

Each project under `src/` has one unit test project, `<Name>.UnitTests`, in the same layer folder under
`tests/`, and `TestProjectMirrorTests` names the one that is missing. An app of the web workspace,
the output of an official CLI, goes without one.

## The rules the tests hold

| Rule | Test |
|---|---|
| `cleanarch.json` records the name, the target framework, the options and the parts the tree holds | `ProjectFileTests` |
| A folder even for a single file; a project root holds only its composition file | `LayoutConventionTests.NoProjectRoot_HoldsAnythingButItsModule` |
| No empty folder | `LayoutConventionTests.NoFolderInTheSourceTree_IsEmpty` |
| Namespaces follow folders, without exception | `LayoutConventionTests.EverySourceFile_DeclaresTheNamespaceOfItsFolder` |
| One public type per file, named for the file; a use case's own file holds its message and that message's handler | `LayoutConventionTests.EverySourceFile_DeclaresOnePublicType_NamedForTheFile` |
| The `Common/` and `Features/` words are closed per project | `LayoutConventionTests.EveryCommonFolder_IsNamedFromItsProjectsVocabulary`, `EveryFeatureFolder_IsNamedFromItsLayersVocabulary` |
| Every project folder a rule reads has a vocabulary, or names a flat project | `LayoutConventionTests.EveryProjectFolder_IsEitherListedOrFlat` |
| A project sits in its layer's folder, in `<Initials>.<rest of its name>` | `ProjectFolderTests.EveryProject_SitsInTheFolderItsNameGives` |
| A file carries its folder's suffix, without exemption | `FeatureFolderVocabularyTests.EveryFileUnderAFeature_CarriesItsFoldersNatureWord` |
| Every type under `Helpers/` is a static class | `FeatureFolderVocabularyTests.EveryTypeUnderAHelpersFolder_IsAStaticClass` |
| One use case per operation folder, named for it | `UseCaseConventionTests.EveryUseCaseFolder_HoldsOneUseCase_AndIsNamedForIt` |
| Every message has one handler | `MessageRoutingTests.EveryMessage_HasExactlyOneHandler` |
| Every message is sent by a host or a job, under a short name no other message has, and crosses the validation behaviour | `MessageRoutingTests.EveryMessage_IsSentByAHostOrAJob`, `NoTwoMessages_ShareAShortName`, `ContainerCompositionTests.EveryMessage_PassesThroughTheValidationBehaviour` |
| Every validator targets a message or is taken by the service that runs it | `ValidatorTargetTests.EveryValidator_TargetsAMessageOrIsInjectedWhereItRuns` |
| Every source project has its unit test project, but the exceptions the test names | `TestProjectMirrorTests.EverySourceProject_HasItsUnitTestProject_ExceptTheOnesNamedHere` |
| MediatR, AutoMapper and Mapperly are in no project | `BannedPackageTests.NoProject_ReferencesABannedPackage` |
| A repository contract lives in the domain | `StorageVocabularyTests.EveryRepositoryContract_IsDeclaredInTheDomain` |
| No `Common/` names a feature | `ModuleDependencyTests.EveryModuleCommon_KnowsNoFeature`, `HttpCommonBoundaryTests.TheCommonHttpCode_NamesNoFeature` |
