---
type: decision
title: 1007. Angular pour les deux apps
description: Pourquoi l'application et la page publique sont écrites avec Angular, et non avec Blazor ou deux technologies différentes.
status: Accepted
---

# 1007. Angular pour les deux apps

Status: Accepted

## Context

Haversack a deux faces : une application très interactive, qui marche aussi sans compte, et une page publique que les
moteurs de recherche doivent lire. Le serveur est en .NET. Une seule personne maintient l'ensemble.

## Decision

- **`App`** est une application Angular, exécutée dans le navigateur.
- **`Landing`** est aussi en Angular, produite en fichiers fixes à la construction et servie par nginx, sans serveur
  Node.js.
- Les deux vivent dans le même espace de travail, sous `src/Web`, et partagent le client de l'API.

La structure des deux apps existe, leurs écrans restent à écrire. **Le code rend encore `Landing` par un serveur
Node.js** : les fichiers fixes sont à faire, après la preuve décrite plus bas. La chaîne d'intégration construit et
teste les deux apps ([Web front end](../features/web-frontend.md)).

## Alternatives considered

- **Blazor WebAssembly.** Il exécuterait le domaine C# dans le navigateur, ce qui aiderait le mode local. Mais son moteur
  alourdit la première visite, il offre moins de composants d'interface, et moins de personnes le pratiquent.
- **Next.js pour la page publique.** Très bon pour ce besoin, mais deux technologies à apprendre et à mettre à jour pour
  une seule page.
- **Une page publique rendue par un serveur Node.js.** C'est ce que propose le socle. Mais elle demande un service de
  plus en production et un calcul à chaque visite, pour une page qui ne dépend d'aucune requête.

## Consequences

- Une seule technologie web à connaître.
- Les contrôles du mode local s'écrivent en TypeScript, à part du domaine ([1000](1000-sans-compte-l-app-marche-sans-serveur.md)).
- La protection du socle contre les scripts repose sur un nonce, un code qui change à chaque réponse
  ([détail](../features/web-frontend.md#images-and-headers)). Un fichier fixe ne peut pas le porter. Il demande une
  autre protection : la liste des empreintes des scripts autorisés.
- Cette protection est à prouver au ticket de la `Landing`, avant de retirer Node.js. Tant que la preuve manque,
  Node.js reste.
- La page publique n'est pas compressée aujourd'hui
  ([mesures](../reference/dossier-projet/ecoconception/mesures.md#lecture)).

## Revisit when

La page publique doit afficher un contenu qui dépend de la requête. Ou bien le
poids de l'application dépasse son budget sans pouvoir être réduit.
