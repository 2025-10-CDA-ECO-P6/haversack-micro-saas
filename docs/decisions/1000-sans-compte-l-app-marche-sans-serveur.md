---
type: decision
title: 1000. Sans compte, l'app marche sans serveur
description: Pourquoi l'app sans compte fonctionne entièrement dans le navigateur, avec des contrôles simples, et laisse au serveur la vérification complète.
status: Accepted
---

# 1000. Sans compte, l'app marche sans serveur

Status: Accepted

## Contexte

Un MJ prépare et mène une partie sans créer de compte : c'est une promesse centrale du produit. Ses données restent dans
son navigateur. Or les règles du métier sont écrites en C#, côté serveur, et une seule personne développe le projet. Il
faut dire où ces règles s'exécutent quand il n'y a pas de serveur.

## Décision

- Sans compte, **l'app marche entièrement dans le navigateur** : préparer, chercher, mener une session, exporter. Elle
  n'appelle jamais le serveur, qui ne sert qu'à la partie en ligne.
- Les données vivent dans IndexedDB. Le navigateur ne porte pas une copie du domaine.
- Ses contrôles sont simples, comme un titre rempli ou une structure de blocs lisible. Il n'en invente aucun que le
  serveur n'a pas. Seule exception, annoncée à l'écran : pas d'image sans compte (R-LOC-33).
- Le domaine C# reste la seule autorité. Tout ce qui vient du navigateur est revalidé à l'import
  ([1001](1001-passer-au-compte-est-un-import.md)).

Rien n'est codé. Deux contrôles tiendront la décision : une règle de lint qui réserve IndexedDB aux services d'accès, et
les tests d'import qui refusent un contenu invalide. Le détail est dans
[le domaine du mode local](../features/mode-local/domaine.md#deux-régimes).

## Solutions écartées

- **Appliquer dans le navigateur toutes les règles utiles à un MJ seul.** L'app ne laisserait passer aucun état
  incohérent. Mais ces règles seraient écrites deux fois, et des cas de test communs devraient les garder égales. C'est
  l'étape suivante si les contrôles simples ne suffisent pas.
- **Réécrire tout le domaine en TypeScript.** Deux versions des mêmes règles, dans deux langages, finiraient par diverger. Une
  personne seule ne peut pas les tenir égales.
- **Exécuter le domaine C# dans le navigateur, avec Blazor WebAssembly.** Cela éviterait la copie, mais impose le choix du
  front ([1007](1007-angular-pour-les-deux-apps.md)).
- **Commencer par le compte, et ajouter le mode local plus tard.** Plus simple à construire, mais le produit perdrait ce
  qui le distingue : essayer sans rien donner.

## Conséquences

- Le mode local est plus permissif que le serveur. Un espace accepté dans le navigateur peut être refusé à l'import : le
  MJ reçoit alors les raisons, et garde sa copie.
- L'interface se construit sans attendre le serveur, sur une doublure des services d'accès.
- Un contrôle du navigateur qui refuse ce que le serveur accepte est un défaut, sauf pour l'image : on le retire du
  navigateur.
- Le navigateur peut effacer ses données. L'export est la seule sauvegarde.

## À revoir quand

Des imports sont refusés à cause d'un état que l'app a laissé passer, ou un MJ sans compte se retrouve avec des données
incohérentes. Ajouter alors les règles qui manquent, avec des cas de test joués des deux côtés.
