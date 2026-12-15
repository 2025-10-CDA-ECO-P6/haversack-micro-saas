---
type: guide
title: Migrations
description: How to create, check and apply the migrations of each database context.
---

# Migrations

## When

The model changed: a feature, a column, an index. Each context keeps its own history, and each
project holds exactly one context, so naming the project names the context.

| Context | Project | History table |
|---|---|---|
| `AppDbContext`, the business schemas and `platform` | `src/Infrastructure/H.Infrastructure.Persistence` | `public.__EFMigrationsHistory` |
| `AuthDbContext`, the `identity` schema | `src/Infrastructure/H.Infrastructure.Auth` | `identity.__EFMigrationsHistory` |

[The persistence model](../architecture/persistence-model.md) says why the data is split this way.

## The tool

`dotnet-ef` is a local tool, pinned in `.config/dotnet-tools.json` and restored by bootstrap. The
design-time factories read `ConnectionStrings__Default` from the environment and fall back to the
Compose database's address without credentials, so adding or checking a migration needs no running
host. `database update` connects: set `ConnectionStrings__Default` to the connection string of
`appsettings.Development.json`, or of the database you migrate, before running it.

## The initial migration

This project ships no migration. `bootstrap` creates each context's first one, `InitialCreate`,
under its project's `Migrations` folder, for this project's own model and database; commit it. Its
step is a command of its own:

```bash
dotnet cleanarch bootstrap
```

The migration is written for this project's database provider and is not portable to another one.
A context that already has a model snapshot is left alone, so a second run changes nothing. Until the
initial migration exists, `migrations add`, `database update`, `migrations bundle` and `verify` refuse,
and `PendingModelChangesTests` fails.

While no database has applied it, change it rather than stacking migrations: delete the context's
`Migrations` folder and run `bootstrap` again. Once a database has applied it, add a named migration
instead. Why the first migration is born here is a row of [the stack](../architecture/README.md#the-stack).

## Add a migration

```bash
dotnet cleanarch migrations add <Name>
```

The command targets the business context.
`--context auth` targets the identity context instead:

```bash
dotnet cleanarch migrations add <Name> --context auth
```

When the model has not changed since the context's last migration, the command deletes the empty
migration `dotnet ef` wrote, restores the model snapshot and fails, so nothing is written: a new entity
needs a configuration the context applies first. The business context applies every
`IEntityTypeConfiguration` of its assembly, found by a scan.
The identity context applies those of its own assembly by the same scan.

A column that cannot be null, added to a table that already holds rows, needs the value those rows
take. `dotnet ef` writes the type's empty value as the `defaultValue` of its `AddColumn`, which the
field's rule may refuse, an empty string or a zero below a bound: set the one the rule accepts in
the migration before a database applies it.
`add field` sets it itself, from the default each field declares.

## Check it against the model

```bash
dotnet ef migrations has-pending-model-changes \
  --project src/Infrastructure/H.Infrastructure.Persistence \
  --startup-project src/Infrastructure/H.Infrastructure.Persistence
dotnet ef migrations has-pending-model-changes \
  --project src/Infrastructure/H.Infrastructure.Auth \
  --startup-project src/Infrastructure/H.Infrastructure.Auth
```

It compares the snapshot with the model and needs no database. `verify` runs it for every context,
and `PendingModelChangesTests` proves the same inside the suite, which is how CI catches drift.
`dotnet cleanarch migrations add --check` runs it for the business context, or for the
identity context with `--context auth`; `add feature` and `add field` run it before they
write, so the migration of a feature, or of a field, carries it alone, and `remove feature --apply`
before it removes a feature, so `Remove<Features>` carries the removal alone.

## Apply them

In Development, the API applies pending migrations at start.
It applies authentication's first, because the seed writes to its tables.
Under Compose, the `migrate` services apply them first, before any host starts, so the API finds
none left.
Every other environment starts without touching the schema; a release applies them as its own step,
as [deployment](deployment.md#migrations-at-release) describes.

```bash
dotnet cleanarch database update    # the business context, against ConnectionStrings__Default
```

`database update --context auth` applies the identity context's migrations in the same way.

## Seeding

The only seed is a development administrator, off by default. Set `IdentitySeed:Enabled` to `true`
and `IdentitySeed:AdminPassword` in user secrets; the seeder refuses to run outside Development, and
starting without a password fails. [Accounts](../features/accounts.md#development-seed) has the details.

## Your own database

Supply the connection string through user secrets; `src/Presentation/Directory.Build.targets`
gives every host the same `UserSecretsId`, so each one reads what you set here:

```bash
cd src/Presentation/H.Api
dotnet user-secrets set "ConnectionStrings:Default" "Host=…;Database=…;Username=…;Password=…"
```

Never put a secret in `appsettings.json` or `appsettings.Development.json`: both are tracked. A
missing or out-of-range setting fails the host at start, naming the key.
[The configuration reference](../reference/configuration.md#connectionstrings) lists the `Database`
settings beside it.

## When dotnet ef refuses

A failure on `Settings file 'DotnetToolSettings.xml' was not found in the package` is the local tool
cache, not the package. Install the tool globally and call it by its path:

```bash
dotnet tool install --global dotnet-ef
$HOME/.dotnet/tools/dotnet-ef migrations add <Name> --project … --startup-project …
```
