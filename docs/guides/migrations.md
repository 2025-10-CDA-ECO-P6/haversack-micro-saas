---
type: guide
title: Migrations
description: Comment créer, vérifier et appliquer les migrations de chaque contexte de base de données.
---

# Migrations

## Quand

Le modèle a changé : une feature, une colonne, un index. Chaque contexte garde son propre historique, et chaque
projet contient exactement un contexte : nommer le projet, c'est donc nommer le contexte.

| Contexte | Projet | Table d'historique |
|---|---|---|
| `AppDbContext`, les schémas métier et `platform` | `src/Infrastructure/H.Infrastructure.Persistence` | `public.__EFMigrationsHistory` |
| `AuthDbContext`, le schéma `identity` | `src/Infrastructure/H.Infrastructure.Auth` | `identity.__EFMigrationsHistory` |

[Le modèle de persistance](../architecture/modele-de-persistance.md) dit pourquoi les données sont réparties ainsi.

## L'outil

`dotnet-ef` est un outil local, épinglé dans `.config/dotnet-tools.json` et restauré par bootstrap. Les fabriques de
conception lisent `ConnectionStrings__Default` dans l'environnement et se rabattent sur l'adresse de la base Compose,
sans identifiants de connexion : ajouter ou vérifier une migration ne demande donc aucun host en marche. `database
update` se connecte : avant de la lancer, donner à `ConnectionStrings__Default` la chaîne de connexion de
`appsettings.Development.json`, ou celle de la base à migrer.

## La migration initiale

La première migration de chaque contexte, `InitialCreate`, est dans le dépôt, dans le dossier `Migrations` de son
projet. `bootstrap` l'a écrite pour le modèle et la base propres à ce projet ; il la recrée si le dossier a été
supprimé :

```bash
dotnet cleanarch bootstrap
```

La migration est écrite pour le fournisseur de base de données de ce projet et n'est pas portable vers un autre. Un
contexte qui a déjà un instantané du modèle est laissé tel quel : un second passage ne change donc rien. Quand la
migration initiale d'un contexte manque, `migrations add`, `database update`, `migrations bundle` et `verify`
refusent, et `PendingModelChangesTests` échoue.

Tant qu'aucune base ne l'a appliquée, la changer plutôt que d'empiler des migrations : supprimer le dossier
`Migrations` du contexte et relancer `bootstrap`. Dès qu'une base l'a appliquée, ajouter plutôt une migration
nommée. La raison pour laquelle la première migration naît ici est une ligne de
[la pile technique](../architecture/README.md#la-pile).

## Ajouter une migration

```bash
dotnet cleanarch migrations add <Name>
```

La commande vise le contexte métier. `--context auth` vise à la place le contexte d'identité :

```bash
dotnet cleanarch migrations add <Name> --context auth
```

Quand le modèle n'a pas changé depuis la dernière migration du contexte, la commande supprime la migration vide
qu'a écrite `dotnet ef`, rétablit l'instantané du modèle et échoue : rien n'est donc écrit. Une nouvelle entité
a d'abord besoin d'une configuration que le contexte applique. Le contexte métier applique chaque
`IEntityTypeConfiguration` de son assembly, trouvée par un balayage. Le contexte d'identité applique celles de
son propre assembly par le même balayage.

Une colonne qui ne peut pas être nulle, ajoutée à une table qui contient déjà des lignes, a besoin de la valeur
que prennent ces lignes. `dotnet ef` écrit la valeur vide du type comme `defaultValue` de son `AddColumn`, et la
règle du champ peut la refuser : une chaîne vide, ou un zéro sous une borne. Mettre dans la migration la valeur
que la règle accepte, avant qu'une base l'applique. `add field` la met lui-même, d'après la valeur par défaut
que déclare chaque champ.

## La vérifier face au modèle

```bash
dotnet ef migrations has-pending-model-changes \
  --project src/Infrastructure/H.Infrastructure.Persistence \
  --startup-project src/Infrastructure/H.Infrastructure.Persistence
dotnet ef migrations has-pending-model-changes \
  --project src/Infrastructure/H.Infrastructure.Auth \
  --startup-project src/Infrastructure/H.Infrastructure.Auth
```

La commande compare l'instantané au modèle et n'a besoin d'aucune base. `verify` la lance pour chaque contexte,
et `PendingModelChangesTests` prouve la même chose dans la suite : c'est ainsi que la CI attrape un écart.
`dotnet cleanarch migrations add --check` la lance pour le contexte métier, ou pour le contexte d'identité avec
`--context auth` ; `add feature` et `add field` la lancent avant d'écrire, pour que la migration d'une feature,
ou d'un champ, ne porte qu'elle ou que lui, et `remove feature --apply` avant de retirer une feature, pour que
`Remove<Features>` ne porte que le retrait.

## Les appliquer

En Development, l'API applique au démarrage les migrations en attente. Elle applique d'abord celles de
l'authentification, parce que le seed écrit dans ses tables. Sous Compose, les services `migrate` les appliquent
en premier, avant le démarrage de tout host : l'API n'en trouve donc plus aucune. Tout autre environnement
démarre sans toucher au schéma ; une mise en production les applique dans une étape à part, comme le décrit
[le déploiement](deploiement.md#les-migrations-à-la-release).

```bash
dotnet cleanarch database update    # le contexte métier, sur ConnectionStrings__Default
```

`database update --context auth` applique de la même façon les migrations du contexte d'identité.

## Données de départ

Le seul seed est un administrateur de développement, désactivé par défaut. Mettre `IdentitySeed:Enabled` à
`true` et définir `IdentitySeed:AdminPassword` dans les secrets utilisateur ; le seeder refuse de se lancer hors
de Development, et un démarrage sans mot de passe échoue.
[Les comptes](../features/comptes.md#données-de-départ-en-développement) donnent les détails.

## Votre propre base

Fournir la chaîne de connexion par les secrets utilisateur ; `src/Presentation/Directory.Build.targets` donne à
chaque host le même `UserSecretsId` : chacun lit donc ce qui est défini ici :

```bash
cd src/Presentation/H.Api
dotnet user-secrets set "ConnectionStrings:Default" "Host=…;Database=…;Username=…;Password=…"
```

Ne jamais mettre un secret dans `appsettings.json` ni dans `appsettings.Development.json` : les deux sont suivis
par git. Un réglage absent ou hors limites fait échouer le host au démarrage, en nommant la clé.
[La référence de configuration](../reference/configuration.md#connectionstrings) liste à côté les réglages
`Database`.

## Quand dotnet ef refuse

Un échec sur `Settings file 'DotnetToolSettings.xml' was not found in the package` vient du cache des outils
locaux, pas du paquet. Installer l'outil globalement et l'appeler par son chemin :

```bash
dotnet tool install --global dotnet-ef
$HOME/.dotnet/tools/dotnet-ef migrations add <Name> --project … --startup-project …
```
