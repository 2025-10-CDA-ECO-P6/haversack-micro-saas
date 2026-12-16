---
type: guide
title: Vue d'ensemble
description: Ce qu'est ce projet, ce qu'il contient, comment il a été généré et où lire la suite.
---

# Vue d'ensemble

## Ce que c'est

Ce projet est une API HTTP .NET 10 construite en Clean Architecture : un domaine, une couche application faite
de use cases, des modules d'infrastructure derrière des ports, et une couche de présentation mince.
Un espace de travail pnpm, à côté, contient ses applications web.
Il stocke ses données dans PostgreSQL avec EF Core, répond à chaque échec par un document de problème, et
refuse de démarrer sur un réglage qu'il ne peut pas utiliser.

C'est un point de départ. Les modules et les mécanismes qu'il apporte sont faits pour rester ; les features
propres au produit grandissent à côté d'eux, et la documentation grandit avec elles.

## Ce qu'il contient

| Partie | Ici |
|---|---|
| Couches | `src/Domain`, `src/Application`, `src/Infrastructure` et `src/Presentation`, chacune avec son pendant sous `tests/` |
| Modules | Persistence, Auth, Email, Storage, InMemory |
| Fichiers | les fichiers stockés, un store compatible S3 et les passages en arrière-plan qui les inspectent et les récupèrent |
| Tâches de fond | des minuteurs dans le processus de l'API, activés ou non par instance |
| Outils | `dotnet cleanarch`, épinglé dans `.config/dotnet-tools.json` : le build, les barrières, le générateur de features et son annulation, un use case de plus, un réglage validé, un événement du domaine, et ce que change une version plus récente du paquet ; `tools/` contient les commandes ajoutées ou éjectées |
| Web | `src/Web`, un espace de travail pnpm avec deux applications, App et Landing, un client d'API généré et des paquets partagés |
| CI | des workflows GitHub Actions sous `.github/workflows` |

Les générateurs écrivent d'après des templates de code que ce projet peut copier et modifier, comme le dit
[changer le code généré](../guides/changer-le-code-genere.md).

## Comment ce projet a été généré

Ce projet a été généré par la version 10.2.0 de `CleanArch.WebApi.Templates`, le
paquet `dotnet new` qui contient aussi `cleanarch-webapp`, `cleanarch-webpackage` et
`cleanarch-presentation`. `cleanarch.json`, à la racine, enregistre cette version, les valeurs ci-dessous et
chaque partie ajoutée depuis ; [l'organisation du projet](../reference/organisation-du-projet.md#le-fichier-du-projet) dit
ce qu'il contient, et [la mise à niveau](../guides/mettre-a-jour-le-template.md) comment lire ce que change une version plus récente.

Les valeurs ci-dessous ont décidé quelles parties existent. Une partie écartée est absente, pas désactivée : aucun
fichier, réglage, tableau ou test ne la nomme.

| Option | Valeur | Donne |
|---|---|---|
| `--auth` | `local` | des comptes locaux avec jetons d'accès et de rafraîchissement, second facteur, passkeys et rôles |
| `--examples` | `none` | aucune feature d'exemple |
| `--files` | `true` | la feature Files, son module de stockage et le store d'objets dans Compose |
| `--code-host` | `github` | les fichiers de GitHub sous `.github` : Dependabot, les formulaires d'issue, le gabarit de pull request et, avec `--ci`, les workflows |
| `--ci` | `true` | les workflows de build, d'analyse du code, de publication et du web |
| `--sonar` | `true` | l'analyse Sonar, en local et en CI |
| `--aspire` | `false` | pas d'app host Aspire ; Docker Compose fait tourner la pile locale |
| `--web` | `angular` | une application Angular dans `src/Web/apps/App`, créée par sa CLI officielle au bootstrap |
| `--web-audience` | `public` | l'application est un site pour les utilisateurs de l'API |
| `--presentation` | `api` | l'API HTTP dans `src/Presentation`, qui lance aussi les tâches de fond ([Tâches de fond](../features/taches-de-fond.md)) |

Pour changer une valeur, retirer la partie à la main ou l'ajouter :

- [Retirer des features](../guides/retirer-une-feature.md) enlève une partie.
- [Ajouter une feature](../guides/ajouter-une-feature.md) génère une feature à vous.
- `dotnet new cleanarch-webapp` ajoute une autre application web ; [le front web](../features/front-web.md) dit comment.
- `dotnet cleanarch add web-app`, `dotnet cleanarch add web-package` et
  `dotnet cleanarch add presentation`, lancées à la racine du projet, demandent les mêmes parties et les ajoutent
  à ce projet.
- `dotnet new cleanarch-presentation -n <Name> --framework blazor-server --project-name Haversack` ajoute un projet de
  présentation (`mcp`, `avalonia`, `wpf`, ou `worker` avec `-n Worker`, marchent aussi). Donner les valeurs `--auth`,
  `--examples`, `--files` et `--database` de ce projet quand ce ne sont pas celles par défaut ; ensuite, lancer
  `dotnet cleanarch add presentation --name <Name>`. Ici, cette commande s'arrête avant de modifier un fichier
  existant, même si elle rend le code 0, et liste les lignes à placer à la main ([la
  raison](../reference/cli.md#ce-que-loutil-lit-mot-pour-mot)).

## Pourquoi il commence ainsi

Le projet hérite de choix faits avant l'existence de toute feature : la pile technique, les outils, les
fondations livrées avant leur premier usage, la forme du déploiement. Ils sont consignés dans
[la pile technique](../architecture/README.md#la-pile), une ligne chacun avec sa raison. Revenir sur
une ligne est une décision à vous, écrite dans un ADR qui nomme la ligne.

## Où aller ensuite

1. [Premier lancement](premier-lancement.md) : bootstrap, lancement, appel de l'API, ajout d'une feature.
2. [Architecture](../architecture/README.md) : la forme que suit chaque feature.
3. [L'index de la documentation](../README.md) : toutes les pages, et où en ranger une nouvelle.
