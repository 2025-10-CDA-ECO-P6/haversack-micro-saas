---
type: guide
title: Retirer une feature
description: Comment supprimer une feature, un exemple ou une autre partie dont ce projet n'a plus besoin.
---

# Retirer une feature

## Quand

Quand une partie a fait son temps, cette page supprime :

- une feature générée avec `add feature`
- Files, quand le produit ne stocke aucun fichier
- les comptes locaux, quand un fournisseur d'identité les remplace

Supprimer, c'est trois choses dans tous les cas : supprimer les dossiers de la feature, supprimer ses
enregistrements, et changer la migration métier.

## Supprimer une feature générée

```bash
dotnet cleanarch remove feature <Features>           # fait un rapport, n'écrit rien
dotnet cleanarch remove feature <Features> --apply   # la supprime, modifiée ou non
```

Le rapport lit `.feature-manifest/<Features>.json` et trie ce que la suppression de la feature implique :

- ce que `--apply` supprime : les fichiers que les générateurs ont écrits et que personne n'a changés depuis, dont les
  fichiers changés par les champs que `add field` a ajoutés, la page de la feature, et chaque modification que le
  manifeste consigne, dont celles de `add use-case`, `add setting` et `add event`, chacune défaite exactement comme
  elle a été faite. Une page renommée en français et une ligne traduite ne sont plus reconnues : le rapport les range
  avec ce qui a déjà disparu, et elles se suppriment à la main d'après sa liste ;
- ce qu'il supprime bien que cela ait changé depuis : un fichier de la feature modifié, ou un fichier ajouté à ses
  dossiers ;
- ce qui a déjà disparu, qu'il laisse tel quel ;
- les événements du domaine qui perdent leur dernier consommateur, quand la feature porte le seul consommateur d'un
  événement déclaré sous `src/Domain/` : `DomainEventTests` échoue tant que l'événement n'a pas de nouveau un
  consommateur ou n'est pas listé dans `DomainEventTests._deliberatelyUnconsumed` avec sa raison. Le rapport nomme
  chacun d'eux et les deux issues, avec l'entrée à ajouter à cette liste ; `--apply` les affiche de nouveau une fois
  terminé et laisse cette liste telle quelle ;
- ce qui reste à faire à la main, avec son fichier et sa ligne : ce qui nomme encore la feature en dehors d'elle et
  qu'aucun manifeste ne consigne. Du code qui utilise ses types, son espace de noms ou son enregistrement arrête
  `--apply`, puisque le build casse une fois la feature partie.
  Les clés de ses réglages dans les fichiers de réglages des hosts, `.env.example` et Compose, leurs sections dans
  [la référence de la configuration](../reference/configuration.md), les liens vers sa page, et ses routes et codes
  d'erreur dans [la référence de l'API](../reference/api.md) et les exemples `.http` ne cassent rien et deviennent
  périmés : le rapport les liste, et `--apply` les affiche de nouveau une fois terminé.

Une ligne est listée quand elle nomme la feature là où un nom veut dire quelque chose : un identifiant dans le code,
ses chaînes et ses commentaires mis à part, une clé dans un fichier de réglages, un titre de la référence de la
configuration, un lien vers la page de la feature, sa route ou son code d'erreur. Le nom de la feature dans une
phrase ne renvoie à rien, donc le rapport le laisse de côté.
Il ne lit ni la solution, ni les fichiers `.props` et `.targets`, ni `tools/`, ni ce qui est réécrit à partir du
code : les clients générés, le schéma d'API de l'espace de travail web, la référence OpenAPI et les migrations.
Il supprime ce que le manifeste consigne, quels que soient les templates de code dont ses fichiers sont issus, et
laisse telles quelles les copies de ce projet sous `code-templates/`, comme le dit
[changer le code généré](changer-le-code-genere.md#ce-que-la-feature-consigne).

`--apply` ne change rien tant qu'un fichier qu'il supprimerait ou modifierait n'est pas committé dans son état actuel,
puisque seul `git restore` rend ce qu'il supprime, ni tant qu'un changement de modèle attend une migration
(`migrations add --check`), ni tant que du code extérieur à la feature l'utilise.
Il supprime et défait ensuite tout ou rien, réécrit l'index de la documentation sans la page de la feature, compile
une fois, et à partir de ce build ajoute la migration `Remove<Features>`, comme le dit
[la suite](#migrations), puis réécrit la référence OpenAPI et ce qui en est tiré.
Avec un espace de travail web, cette réécriture comprend `pnpm api <reference>` dans `src/Web`, qui demande Node.js
et pnpm.
Une modification est retrouvée par ses lignes, à côté de la ligne près de laquelle elle a été placée ou, quand les
lignes d'une autre feature se sont glissées entre elles, là où ses lignes n'apparaissent qu'une fois ; une
modification dont les lignes ont changé depuis arrête `--apply`, qui nomme le fichier, jusqu'à ce qu'elles soient
remises ou retirées à la main et committées. La première feature qui porte l'identifiant d'un compte, une feature à
propriétaire ou un agrégat partagé, contient les fichiers de suppression de compte que partagent les suivantes : elle
part donc en dernier, et une feature qu'une autre utilise part après celle-ci.

## Supprimer Files

Files est une capacité qui fonctionne : un produit qui stocke des fichiers la fait pointer vers son propre bucket.
Pour la supprimer, effacer `Features/Files/` dans chaque couche avec ses miroirs de test, les dossiers d'intégration
`Files/` et `Storage/`, et les projets `src/Infrastructure/H.Infrastructure.Storage` et
`tests/Infrastructure/H.Infrastructure.Storage.UnitTests` avec leurs entrées dans la solution. Puis modifier :

- les options de Files et leur validateur dans `src/Application/H.Application/ApplicationModule.cs`, et
  `AddStorageModule` dans le `<Host>Composition.cs` de chaque host ;
- la référence au stockage dans `Haversack.Api.csproj` ;
- les instruments de fichiers des tâches de fond ;
- les réglages `Files` et `Jobs:Files`, et le stockage d'objets dans Compose et `.env.example` ;
- [la page de Files](../features/fichiers.md), puis `docs-index`, qui la retire de l'index.

## Migrations

Supprimer une feature métier ne change que la migration métier ; l'authentification a la sienne.
Tant qu'aucune base n'a appliqué la migration initiale, la recréer comme le montrent
[les migrations](migrations.md#la-migration-initiale). Une fois qu'une base l'a appliquée, ajouter une migration qui
supprime les tables, et la relire ligne par ligne.
Là où aucune base n'a appliqué `Add<Features>` ni `Remove<Features>`, aucune des deux n'est nécessaire : supprimer le
dossier `Migrations` du contexte et relancer `bootstrap`, comme le montrent
[les migrations](migrations.md#la-migration-initiale), et la première migration contient le modèle sans la feature.

`remove feature --apply` laisse telles quelles `Add<Features>`, la migration que `add feature` a ajoutée, et chaque
`Add<Field>To<Features>` que `add field` a ajoutée, puisqu'une base a pu les appliquer, et ajoute `Remove<Features>`
après elles : celle-ci supprime les tables de la feature, et son schéma quand `Add<Features>` en a créé un, et son
`Down` les remet. Une base qui a appliqué les autres l'applique ensuite ; une base qui n'en a appliqué aucune les
applique toutes et finit sans la feature.

## Supprimer l'authentification

Supprimer `src/Application/H.Application.Auth`, `src/Infrastructure/H.Infrastructure.Auth` et
`src/Presentation/H.Api/Features/Auth` avec leurs tests et leurs entrées dans la solution, et la ligne
`AddAuthFeature` dans `ApiComposition.cs` ; la migration `identity` part avec son projet. Le host doit alors fournir
son propre schéma d'authentification et la politique `Administrator`.

Une fois qu'elle est partie, `ContainerCompositionTests` construit chaque host sans elle sous validation stricte.

## Vérifier

```bash
dotnet cleanarch verify
docker build --build-arg PROJECT=src/Presentation/H.Api .
```

Le build attrape les `using` inutilisés, les tests les décomptes, les listes et la migration, et la construction de
l'image prouve que le host se publie toujours dans son conteneur.
