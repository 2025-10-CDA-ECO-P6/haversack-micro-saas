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
- **`Landing`** est aussi en Angular, mais rendue par un serveur Node.js.
- Les deux vivent dans le même espace de travail, sous `src/Web`, et partagent le client de l'API.

La structure des deux apps existe, leurs écrans restent à écrire. La chaîne d'intégration les construit et les teste
([Web front end](../features/web-frontend.md)).

## Alternatives considered

- **Blazor WebAssembly.** Il exécuterait le domaine C# dans le navigateur, ce qui aiderait le mode local. Mais son moteur
  alourdit la première visite, il offre moins de composants d'interface, et moins de personnes le pratiquent.
- **Next.js pour la page publique.** Très bon pour ce besoin, mais deux technologies à apprendre et à mettre à jour pour
  une seule page.
- **Une page publique préparée à la construction, servie par nginx.** Plus légère à faire tourner : ni Node.js, ni calcul
  à chaque visite. Le socle ne la propose pas, car sa protection contre les scripts change à chaque réponse. Elle reste
  la meilleure piste si la page ne change jamais.

## Consequences

- Une seule technologie web à connaître.
- Les contrôles du mode local s'écrivent en TypeScript, à part du domaine ([1000](1000-sans-compte-l-app-marche-sans-serveur.md)).
- La page publique demande un service de plus en production. Elle n'est pas compressée aujourd'hui
  ([mesures](../reference/dossier-projet/ecoconception/mesures.md#lecture)).

## Revisit when

Le contenu de la page publique est écrit et ne dépend d'aucune requête : comparer alors les deux rendus par une mesure.
Ou bien le poids de l'application dépasse son budget sans pouvoir être réduit.
