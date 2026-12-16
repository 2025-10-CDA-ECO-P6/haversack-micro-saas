---
type: reference
title: Carte des schémas
description: Où se trouve chaque schéma du projet, rangé par type, des cas d'utilisation aux modèles de données, et celui qui manque encore.
---

# Carte des schémas

Un schéma vit dans la page qui l'explique. Cette page dit où le trouver.

## Cas d'utilisation

Tous dans [les diagrammes de cas d'utilisation](cas-d-utilisation.md) :
[simplifiée](cas-d-utilisation.md#vue-simplifiée), [globale](cas-d-utilisation.md#vue-globale),
[MJ](cas-d-utilisation.md#vue-du-mj), [joueur](cas-d-utilisation.md#vue-du-joueur),
[campagne et one-shot](cas-d-utilisation.md#campagne-et-one-shot), [dépendances](cas-d-utilisation.md#dépendances).

## Données

| Modèle | État | Où |
|---|---|---|
| Conceptuel (MCD) | Fait | [Modèle conceptuel](donnees.md#modèle-conceptuel) |
| Logique (MLD) | Fait, un par feature | [espaces](../../features/espaces/domaine.md#données), [bibliothèque](../../features/bibliotheque/domaine.md#données), [sessions](../../features/sessions/domaine.md#les-données), [comptes](../../features/comptes/domaine.md#données), [mode local](../../features/mode-local/domaine.md#stockage-du-navigateur) |
| Physique (MPD) | **Manque** pour Haversack | Il se tire de la vraie base, après les premières migrations ([pourquoi](donnees.md#modèle-physique)) |

La recherche n'a pas de données à elle.

## Classes et états

| Feature | Classes | États |
|---|---|---|
| spaces | [Agrégats](../../features/espaces/domaine.md#agrégats) | [Espace](../../features/espaces/domaine.md#espace), [invitation](../../features/espaces/domaine.md#invitation), [membre](../../features/espaces/domaine.md#membre), [accès invité](../../features/espaces/domaine.md#accès-invité) |
| library | [Agrégats](../../features/bibliotheque/domaine.md#agrégats) | [Document](../../features/bibliotheque/domaine.md#états) |
| sessions | [Les objets](../../features/sessions/domaine.md#les-objets) | [Session](../../features/sessions/domaine.md#les-états-dune-session) |
| mode local | Aucun : le domaine reste sur le serveur | [Migration](../../features/mode-local/domaine.md#migration-vue-par-le-navigateur) |

Les comptes viennent du socle et la recherche ne fait que lire : ni l'un ni l'autre n'a de diagramme de classes.

## Séquences

| Sujet | Où |
|---|---|
| Une partie entière | [Conception détaillée](conception-detaillee.md#une-partie-de-bout-en-bout) |
| Comptes : inscription, connexion, Google, mot de passe, suppression | [comptes](../../features/comptes/domaine.md) |
| Espaces : création, invitation, liens, personnage, effacement | [espaces](../../features/espaces/domaine.md) |
| Documents : dossiers, scénario, partage, réutilisation | [bibliothèque](../../features/bibliotheque/domaine.md) |
| Session : configuration, lancement, épinglage, fin, vue joueur | [sessions](../../features/sessions/domaine.md) |
| Import d'un espace local | [mode local](../../features/mode-local/domaine.md#import-dun-espace) |
| Recherche | [recherche](../../features/recherche/besoin.md#séquence-de-recherche) |
| Canal en direct | [Temps réel](../../architecture/temps-reel.md#la-séquence) |

## Flux et activités

| Sujet | Où |
|---|---|
| Flux de données et frontières de confiance | [Sécurité](securite.md#flux-de-données-et-frontières-de-confiance) |
| Navigation entre les écrans | [Interface](../interface.md#navigation), en résumé dans [le cahier des charges](cahier-des-charges.md#carte-de-navigation) |
| Déroulement de chaque cas, et parcours des personas | La page `besoin.md` de chaque [feature](../../features/index.md) |
| Gel des espaces, après le MVP | [Espaces, UC-15](../../features/espaces/besoin.md#uc-15--geler-les-espaces-au-retour-en-gratuit) |
| Décision d'accès à un espace | [Accès aux espaces](../../architecture/acces-aux-espaces.md#la-décision) |

## Architecture

| Vue | Où |
|---|---|
| Contexte | [Contexte](dossier-d-architecture.md#contexte) |
| Conteneurs | [Conteneurs](dossier-d-architecture.md#conteneurs) |
| Composants et événements | [Dans l'API](dossier-d-architecture.md#dans-lapi), [événements](dossier-d-architecture.md#événements) |
| Déploiement | [Déploiement](dossier-d-architecture.md#déploiement) |
| Carte des features | [Cahier des charges](cahier-des-charges.md#carte-des-features) |
| Couches du code | [Architecture](../../architecture/README.md) |
