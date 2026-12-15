---
type: reference
title: Écoconception
description: Ce que le projet fait et ne fait pas pour réduire son empreinte, sans démarche ni mesure engagée à ce jour.
---

# Écoconception

**Aucune démarche d'écoconception n'est engagée.** Aucune empreinte n'a été mesurée, aucun référentiel n'est
suivi et aucune exigence du produit ne porte sur ce sujet. Cette page ne doit pas servir à affirmer le
contraire.

## Des choix qui limitent les ressources

Ces choix ont été faits pour d'autres raisons : confidentialité, coût, simplicité. Leur effet n'est pas mesuré.

| Choix | Effet attendu | État |
|---|---|---|
| Le mode local n'appelle pas le serveur ([règles](../../features/local-mode/regles.md#rien-ne-sort-du-navigateur)) | Pas de transfert ni de stockage en ligne pour ces personnes | Prévu |
| Le canal en direct n'envoie qu'un signal ([temps réel](../../architecture/temps-reel.md#ce-que-le-canal-transporte)) | Messages très courts ; le contenu n'est lu que si besoin | Prévu |
| La corbeille est vidée après 30 jours, l'offre gratuite est limitée en volume | Pas d'accumulation sans fin | Prévu |
| Un seuil de poids fait échouer la construction d'une app trop lourde | Pages légères au premier chargement | Fait, aux valeurs par défaut d'Angular : `src/Web/apps/App/angular.json`, `src/Web/apps/Landing/angular.json` |
| Ni publicité, ni outil de mesure externe | Pas de scripts tiers | Prévu |

## À décider

- Engager ou non une démarche. Si oui, choisir un référentiel, par exemple le référentiel général
  d'écoconception de services numériques (RGESN).
- Le [budget de poids](../exigences.md#cibles-mesurables) commun aux deux apps.
- Ce qu'il faut mesurer en premier. Proposition : le poids et le nombre de requêtes de la vue session et de la
  vue du joueur.
- La place de l'énergie dans le choix de l'hébergeur.
