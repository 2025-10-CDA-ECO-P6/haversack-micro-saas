---
type: reference
title: Cahier des charges
description: Le résumé du produit attendu, de ses fonctions, de ses limites et de ses contraintes, avec la page qui fait foi pour chaque sujet.
---

# Cahier des charges

Cette page donne la vue d'ensemble. Elle ne crée aucune règle : en cas d'écart, la page citée a raison.

## Résumé

Haversack est une application web pour le maître du jeu (MJ). Elle couvre trois besoins :

1. **Préparer** : espaces, dossiers, documents, scénarios découpés en scènes.
2. **Mener la partie** : une vue qui garde sous la main ce qui sert en direct.
3. **Partager** : montrer un document aux joueurs, et seulement celui-là.

On commence sans compte, avec des données qui restent dans le navigateur. Un compte sert à partager, à
sauvegarder et à changer d'appareil. Le MVP couvre les trois besoins d'un coup, pour vérifier cinq
[hypothèses](../../../conception/vision/vision.md#23-ce-que-le-mvp-doit-démontrer).

## Acteurs

| Acteur | Ce qu'il peut faire au MVP |
|---|---|
| MJ sans compte | Préparer et mener une partie sur son appareil |
| MJ avec un compte | Tout ce qui précède, en ligne, et partager |
| Joueur membre | Lire ce qui est partagé et la fiche de son personnage. Il faut un compte |
| Joueur invité | Lire la même chose, pour une session et les 24 heures qui suivent sa fin |

Au MVP, les joueurs n'écrivent rien.

## Les fonctions

Chaque feature a ses pages : le besoin, les règles, les critères d'acceptation, le domaine, les écrans.

| Feature | Cas d'utilisation | Besoin | Règles |
|---|---|---|---|
| Mode local | UC-01 | [besoin](../../features/local-mode/besoin.md) | [règles](../../features/local-mode/regles.md) |
| Espaces | UC-02, UC-11 | [besoin](../../features/spaces/besoin.md) | [règles](../../features/spaces/regles.md) |
| Bibliothèque | UC-03, UC-04, UC-05, UC-13 | [besoin](../../features/library/besoin.md) | [règles](../../features/library/regles.md) |
| Sessions | UC-06 à UC-09, UC-12 | [besoin](../../features/sessions/besoin.md) | [règles](../../features/sessions/regles.md) |
| Comptes | UC-10 | [besoin](../../features/accounts/besoin.md) | [règles](../../features/accounts/regles.md) |
| Recherche | UC-14 | [besoin](../../features/search/besoin.md) | [règles](../../features/search/regles.md) |

Ce qui est indispensable, important ou reporté est dans
[la matrice de priorités](../../../conception/vision/matrice-de-priorites.md).

## Carte des features

Les traits pleins vont de la feature qui demande vers celle qui répond. Les pointillés annoncent un
événement.

```mermaid
flowchart TB
    APP["App web<br/>(mode local dans le navigateur)"]
    ACC["accounts<br/>comptes et connexion"]
    PRO["profiles<br/>nom d'affichage"]
    SPA["spaces<br/>espaces, membres, invitations, accès"]
    LIB["library<br/>documents, dossiers, scénarios"]
    SES["sessions<br/>parties, notes, épinglés"]
    SEA["search<br/>recherche"]

    APP -->|"import confirmé"| SPA
    SPA -->|"noms des membres"| PRO
    SPA -->|"importer, effacer, vérifier un personnage"| LIB
    SPA -->|"importer, effacer, session en cours ?"| SES
    LIB -->|"qui a accès ?"| SPA
    SES -->|"qui a accès ?"| SPA
    SES -->|"lire, créer, partager un document"| LIB
    SEA -->|"qui a accès ?"| SPA
    SEA -->|"titres visibles"| LIB
    SEA -->|"documents de la session"| SES
    ACC -.->|"compte supprimé"| PRO
    ACC -.->|"compte supprimé"| SPA
    ACC -.->|"compte supprimé"| LIB
    SPA -.->|"espace créé"| LIB
    SES -.->|"session terminée"| SPA
    LIB -.->|"document changé"| SES
```

- `accounts` vient du socle technique. Les autres features sont à coder.
- Le schéma montre l'essentiel. La page de domaine de chaque feature donne la liste complète de ses ports et
  de ses événements, par exemple [celle des espaces](../../features/spaces/domaine.md).
- Aucune feature ne lit les tables d'une autre : elle passe par un port ou un événement
  ([modules et frontières](../../architecture/modules-and-boundaries.md)).
- `spaces` décide seule de l'accès à un espace
  ([accès aux espaces](../../architecture/acces-aux-espaces.md)).

## Carte de navigation

```mermaid
flowchart LR
    TRANS["Accueil, connexion,<br/>compte"]
    TAB["Tableau de bord<br/>des espaces"]
    PREP["Préparation<br/>(espace partagé)"]
    PERSO["Espace personnel<br/>(préparation seule)"]
    VUE["Vue session<br/>(configuration, en direct, consultation)"]
    JOUEUR["Surface du joueur<br/>(entrée par un lien)"]

    TRANS --> TAB
    TAB --> PREP
    TAB --> PERSO
    TRANS -.->|"noter une idée sans compte"| PERSO
    TAB -->|"reprendre une session"| VUE
    PREP -->|"lancer la session"| VUE
    VUE -.->|"ce que le MJ partage"| JOUEUR
```

L'espace personnel n'a ni joueurs ni vue session. La surface du joueur est séparée : elle ne montre jamais
que d'autres documents existent. La liste des écrans et les arbitrages sont dans
[l'interface](../interface.md), les dessins dans
[les maquettes](../../../conception/ux/maquettes/README.md).

## Offres et limites

Trois offres : locale, gratuite et Pro. Leur contenu et leurs valeurs sont dans
[la vision](../../../conception/vision/vision.md#3-modèle-de-monétisation). Le MVP applique les limites de
l'offre gratuite ; le paiement vient après. Les limites ne touchent jamais le mode local.

## Contraintes

| Contrainte | Page qui fait foi |
|---|---|
| Performance perçue, hors connexion, accessibilité, langue | [Exigences](../exigences.md) |
| Protection des données et des accès | [Sécurité](securite.md) |
| Données personnelles | [Registre des traitements](rgpd/registre-des-traitements.md), [conservation et effacement](rgpd/conservation-et-effacement.md) |
| Architecture et technologies | [Architecture](../../architecture/README.md) |
| Mise à jour en direct | [Temps réel](../../architecture/temps-reel.md) |
| Preuve de la qualité | [Stratégie de test et de recette](strategie-de-test.md) |

## Livraison et acceptation

Le produit est accepté quand les cas indispensables passent la
[recette](strategie-de-test.md#sortie-de-recette). L'ouverture au public attend en plus la
[validation juridique](rgpd/cadrage-validation-pre-lancement-eu.md). Les étapes sont dans la
[note de cadrage](note-de-cadrage.md#jalons).
