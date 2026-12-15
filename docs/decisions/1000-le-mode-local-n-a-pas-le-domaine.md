---
type: decision
title: 1000. Le mode local n'a pas le domaine
description: Pourquoi le navigateur garde les données sans compte avec des contrôles simples, et laisse les règles du métier au serveur.
status: Proposed
---

# 1000. Le mode local n'a pas le domaine

Status: Proposed

## Context

Un MJ prépare et mène une partie sans créer de compte : c'est une promesse centrale du produit. Ses données restent dans
son navigateur. Or les règles du métier sont écrites en C#, côté serveur, et une seule personne développe le projet. Il
faut dire où ces règles s'exécutent quand il n'y a pas de serveur.

## Decision

- Sans compte, le navigateur **enregistre et relit** des données dans IndexedDB. Il ne porte pas le domaine.
- Ses contrôles sont simples, comme un titre rempli ou une structure de blocs lisible. Il n'en invente aucun que le
  serveur n'a pas.
- Le domaine C# reste la seule autorité. Tout ce qui vient du navigateur est revalidé à l'import
  ([1001](1001-passer-au-compte-est-un-import.md)).

Rien n'est codé. Deux contrôles tiendront la décision : une règle de lint qui réserve IndexedDB aux services d'accès, et
les tests d'import qui refusent un contenu invalide. Le détail est dans
[le domaine du mode local](../features/local-mode/domaine.md#deux-régimes).

## Alternatives considered

- **Réécrire le domaine en TypeScript.** Deux versions des mêmes règles, dans deux langages, finiraient par diverger. Une
  personne seule ne peut pas les tenir égales.
- **Exécuter le domaine C# dans le navigateur, avec Blazor WebAssembly.** Cela éviterait la copie, mais impose le choix du
  front ([1007](1007-angular-pour-les-deux-apps.md)).
- **Commencer par le compte, et ajouter le mode local plus tard.** Plus simple à construire, mais le produit perdrait ce
  qui le distingue : essayer sans rien donner.

## Consequences

- Le mode local est plus permissif que le serveur. Un espace accepté dans le navigateur peut être refusé à l'import : le
  MJ reçoit alors les raisons, et garde sa copie.
- L'interface se construit sans attendre le serveur, sur une doublure des services d'accès.
- Un contrôle du navigateur qui refuse ce que le serveur accepte est un défaut : on le retire du navigateur.
- Le navigateur peut effacer ses données. L'export est la seule sauvegarde.

## Revisit when

Les refus à l'import deviennent fréquents, ou une règle du métier devient indispensable sans compte.
