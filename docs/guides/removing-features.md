---
type: guide
title: Removing features
description: How to remove a feature, an example or another part this project no longer needs.
---

# Removing features

## When

When a part has served its purpose, this page removes:

- a feature you generated with `add feature`
- Files, when the product stores no file
- the local accounts, when an identity provider replaces them

Removing is three things in every case: delete the feature's folders, delete its registrations, and
change the business migration.

## Remove a generated feature

```bash
dotnet cleanarch remove feature <Features>           # reports, writes nothing
dotnet cleanarch remove feature <Features> --apply   # removes it, edited or not
```

The report reads `.feature-manifest/<Features>.json` and sorts what removing the feature involves:

- what `--apply` removes: the files the generators wrote and nobody changed since, the files the
  fields `add field` added changed among them, the feature page, and each edit the manifest records,
  those `add use-case`, `add setting` and `add event` made among them, each undone exactly as it was
  made;
- what it removes though it changed since: a file of the feature edited, or one added to its folders;
- what is already gone, which it leaves as it is;
- the domain events that lose their last consumer, when the feature holds the only consumer of an
  event declared under `src/Domain/`: `DomainEventTests` fails until the event has a consumer again
  or is listed in `DomainEventTests._deliberatelyUnconsumed` with its reason. The report names each
  one and both ways out, with the entry to add to that list; `--apply` prints them again once done
  and leaves that list as it is;
- what is left to you, with its file and line: what still names the feature outside it and no
  manifest records. Code that uses its types, its namespace or its registration stops `--apply`,
  since the build breaks once the feature is gone.
  The keys of its settings in the hosts' settings files, `.env.example` and Compose, their
  sections in [the configuration reference](../reference/configuration.md), the links to its page,
  and its routes and error codes in [the API reference](../reference/api.md) and the `.http` samples
  break nothing and go stale: the report lists them, and `--apply` prints them again once done.

A line is listed when it names the feature where a name means something: an identifier in code, with
its strings and comments set aside, a key in a settings file, a heading of the configuration
reference, a link to the feature's page, its route or its error code. The feature's name in a
sentence refers to nothing, so the report leaves it out.
It reads neither the solution, the `.props` and `.targets` files nor `tools/`, nor what is written
again from the code: the generated clients, the web workspace's API schema, the OpenAPI reference and
the migrations.
It removes what the manifest records whatever code templates its files were written from, and leaves
this project's copies under `code-templates/` as they are, as
[changing generated code](changing-generated-code.md#what-the-feature-records) says.

`--apply` changes nothing while a file it would delete or edit is not committed as it stands, since
only `git restore` gives back what it removes, while a model change waits for a migration
(`migrations add --check`), or while code outside the feature uses it.
It then deletes and undoes everything or nothing, writes the documentation index again without the
feature's page, builds once, and from that build adds the `Remove<Features>` migration, as
[below](#migrations) says, and rewrites the OpenAPI reference and what is written from it.
With a web workspace, that rewrite includes `pnpm api <reference>` in `src/Web`, which needs Node.js and pnpm.
An edit is found by its lines, beside the line it was placed beside or, when another feature's lines
came between, wherever its lines stand once; an edit whose lines changed since stops `--apply`, naming
the file, until they are put back or removed by hand and committed. The first feature that holds an
account's id, an owner feature or a shared aggregate, holds the account-deletion files later ones
share, so it goes last, and a feature another one uses goes after it.

## Remove Files

Files is a working capability: a product that stores files re-points it at its own bucket. To remove
it, delete `Features/Files/` in every layer with its test mirrors, the integration folders `Files/` and
`Storage/`, and the projects `src/Infrastructure/H.Infrastructure.Storage` and
`tests/Infrastructure/H.Infrastructure.Storage.UnitTests` with their solution entries. Then
edit:

- the Files options and their validator in `src/Application/H.Application/ApplicationModule.cs`, and
  `AddStorageModule` in each host's `<Host>Composition.cs`;
- the storage reference in `Haversack.Api.csproj`;
- the file instruments of the background jobs;
- the `Files` and `Jobs:Files` settings, and the object store in Compose and `.env.example`;
- [the Files page](../features/files.md), then `docs-index`, which drops it from the index.

## Migrations

Removing a business feature changes the business migration only; authentication has its own.
While no database has applied the initial migration, recreate it as
[migrations](migrations.md#the-initial-migration) shows. Once a database has applied it, add a
migration that drops the tables, and review it line by line.
Where no database has applied `Add<Features>` or `Remove<Features>`, neither is needed: delete the
context's `Migrations` folder and run `bootstrap` again, as
[migrations](migrations.md#the-initial-migration) shows, and the first migration holds the model
without the feature.

`remove feature --apply` leaves `Add<Features>`, the migration `add feature` added, and each
`Add<Field>To<Features>` that `add field` added, as they are, since a database may have applied them,
and adds `Remove<Features>` after them: it drops the feature's tables, and its schema when
`Add<Features>` created one, and its `Down` puts them back. A database that applied the others
applies it next; one that applied none applies them all and ends without the feature.

## Remove authentication

Delete `src/Application/H.Application.Auth`, `src/Infrastructure/H.Infrastructure.Auth`
and `src/Presentation/H.Api/Features/Auth` with their tests and solution entries, and the
`AddAuthFeature` line in `ApiComposition.cs`; the `identity` migration goes with its project. The host then
owes an authentication scheme of its own and the `Administrator` policy.

Once it is gone, `ContainerCompositionTests` builds each host without it under strict validation.

## Verify

```bash
dotnet cleanarch verify
docker build --build-arg PROJECT=src/Presentation/H.Api .
```

The build catches the unused usings, the tests the counts, lists and migration, and the image build
proves the host still publishes in its container.
