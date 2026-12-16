---
type: guide
title: Ajouter un projet
description: Comment ajouter un projet à la solution pour qu'il compile, parte dans l'image de chaque host, ait ses tests et soit lu par chaque règle de structure.
---

# Ajouter un projet

## Quand

Une capacité a besoin d'un projet à elle : le plus souvent, un module d'infrastructure sur une technologie que les
modules existants ne portent pas. À la fin, le projet compile dans la solution et dans l'image de chaque host, a son
projet de tests unitaires, et chaque règle de structure le lit.

Un module porte toute la technologie d'une seule capacité, et la couture qui achète la portabilité est le port qu'il
implémente, une couche plus à l'intérieur, comme le disent
[les modules et leurs frontières](../architecture/modules-et-frontieres.md#une-infrastructure-par-capacité).
Un nouveau dossier dans un projet existant n'est pas un nouveau projet.

## Étapes

1. Le nommer `Haversack.<Layer>.<Capability>` et le mettre sous `src/<Layer>/`, dans un dossier qui porte les
   initiales du produit à la place de son nom, `<Initials>.<Layer>.<Capability>`, comme les dossiers voisins
   ([la carte des dossiers](../reference/organisation-du-projet.md#la-carte-des-dossiers)) ;
   `ProjectFolderTests` nomme le dossier où va un projet mal placé.
2. Écrire son fichier de projet d'après celui d'un voisin : des packages sans version, que
   `Directory.Packages.props` fixe, et seulement les références que sa couche permet. Un module d'infrastructure
   référence les projets d'application dont il implémente les ports et `Haversack.Infrastructure.Core`, jamais un
   autre module ; `ModuleDependencyTests` le garantit. Il ouvre ses types internes à ses tests unitaires par un
   élément `InternalsVisibleTo`.
3. L'ajouter à la solution, dans le dossier de solution de sa couche : `dotnet sln Haversack.slnx add --solution-folder src/Infrastructure <path to the project file>`, et `--solution-folder tests/Infrastructure` pour ses tests unitaires.
   La solution est un `.slnx` : le changement tient donc en une ligne `<Project>` sans GUID, comme le dit
   [le fichier de projet](../reference/organisation-du-projet.md#le-fichier-du-projet).
4. Lui donner sa classe d'enregistrement à sa racine, `<Capability>Module`, avec une méthode d'extension
   `Add<Capability>Module` : c'est le seul fichier source que porte la racine d'un projet. Ses adaptateurs sont
   internes, donc un host ne les compose que par cette méthode ; `AdapterVisibilityTests` le garantit.
   Pour un module d'infrastructure, la méthode écrit ce qu'un réglage ou un builder décide, puis se termine par
   `AddAdapters(typeof(<Capability>Module).Assembly)`, qui enregistre ses dossiers d'adaptateurs par
   [convention](../architecture/couches-et-projets.md#enregistrement-par-convention).
5. Le référencer depuis chaque host qui le compose, et appeler `Add<Capability>Module` dans le
   `<Host>Composition.cs` de ce host. Seul un host référence un module d'infrastructure.
6. Écrire son projet de tests unitaires, `tests/<Layer>/<Initials>.<Layer>.<Capability>.UnitTests/`, d'après celui
   d'un voisin, et l'ajouter à la solution ; `TestProjectMirrorTests` nomme un projet qui n'en a pas.
7. Référencer le projet depuis `tests/Architecture/H.Architecture.Tests`, qui référence chaque module : les règles
   chargent par son nom chaque projet d'une couche, et refusent de s'exécuter sur un projet qu'il ne référence pas
   lui-même, même quand une autre référence l'amène.
8. Lui donner une entrée dans `LayoutConventionTests` pour chaque dossier qu'il a : ses mots sous `Common/` dans
   `_commonVocabulary`, et ses mots sous `Features/` dans `_vocabulary`, ou, quand ses features posent leurs fichiers
   côte à côte, son chemin dans `_flatFeatureProjects`.
   `EveryProjectFolder_IsEitherListedOrFlat` échoue tant qu'elles n'existent pas, et les règles de dossiers
   vérifient chaque mot dans les deux sens et refusent une entrée dont le dossier a disparu.
9. Donner à ses réglages obligatoires une valeur dans `ValidSettings` de `HostComposition`, pour que
    `ContainerCompositionTests`, qui construit la composition propre à chaque host, résolve ses ports sous
    validation stricte.
10. Écrire ses mots dans la carte des dossiers de
    [la disposition du projet](../reference/organisation-du-projet.md#la-carte-des-dossiers), sa ligne dans
    [les couches et les projets](../architecture/couches-et-projets.md) et, pour un module, dans le tableau des
    modules de [modules et frontières](../architecture/modules-et-frontieres.md#les-modules).
    Un réglage qu'il lit suit [ajouter un réglage](ajouter-un-reglage.md).

`ModuleDependencyTests` lit les modules d'infrastructure dans l'arborescence, donc un module rejoint ses règles sans
liste à modifier ; `TheModuleLists_ReadTheModulesTheyAreAssertedOver` échoue quand il n'en lit aucun.

Un projet `.Core`, la moitié SDK que la couche partage, pose aussi `IsSdkProject`, comme le dit
[ajouter un projet](../reference/organisation-du-projet.md#ajouter-un-projet) dans la disposition du projet.

## Vérifier

`dotnet cleanarch test --no-integration` passe, et `docker build` de chaque host qui référence le projet, comme le
montre [le déploiement](deploiement.md#limage), le restaure à partir des fichiers de projet que le `Dockerfile`
copie par motif.

## Annuler

Retirer le projet et son projet de tests unitaires de la solution et du disque, puis chaque référence, appel, entrée
de liste et ligne que les étapes ont ajoutés.
