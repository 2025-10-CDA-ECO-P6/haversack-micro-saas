---
type: reference
title: Conception détaillée
description: Où lire la conception de chaque feature, une partie suivie de bout en bout à travers elles, et la liste des schémas du projet.
---

# Conception détaillée

La conception de chaque feature vit avec elle. Cette page sert d'entrée : elle dit où lire quoi, suit une partie
entière à travers les features, et liste les schémas.

Seuls les comptes sont codés. Le reste est prévu.

## Feature par feature

| Feature | Ce qu'elle protège | Conception |
|---|---|---|
| spaces | Les espaces, leurs membres, les invitations, l'accès des invités | [Domaine](../../features/spaces/domaine.md) |
| library | Les documents, leur visibilité, les dossiers, la corbeille | [Domaine](../../features/library/domaine.md) |
| sessions | Le déroulement d'une séance, les épinglés, la vue du MJ | [Domaine](../../features/sessions/domaine.md) |
| search | Rien : elle interroge les autres | [Domaine](../../features/search/domaine.md) |
| accounts et profiles | Le compte, la connexion, le nom d'affichage | [Domaine](../../features/accounts/domaine.md) |
| local-mode | Le stockage du navigateur et l'import d'un espace | [Domaine](../../features/local-mode/domaine.md) |

Les ports et les événements qui les relient sont réunis dans
[le dossier d'architecture](dossier-d-architecture.md#les-features-et-leurs-échanges).

## Ce qui traverse plusieurs features

| Sujet | Page |
|---|---|
| Décider qui lit et qui écrit | [Accès aux espaces](../../architecture/acces-aux-espaces.md) |
| Prévenir les joueurs et le MJ en direct | [Temps réel](../../architecture/temps-reel.md) |
| Effacer un espace après sa corbeille | [Espaces](../../features/spaces/domaine.md#supprimer-puis-effacer-un-espace) |
| Effacer un compte | [Comptes](../../features/accounts/domaine.md#supprimer-le-compte) |
| Passer du mode local au compte | [Mode local](../../features/local-mode/domaine.md#import-dun-espace) |

## Une partie, de bout en bout

Le MJ a préparé sa campagne. Il lance la session, une personne sans compte la rejoint, il lui montre un document,
puis il termine.

```mermaid
sequenceDiagram
    actor MJ
    actor J as Joueur invité
    participant SE as sessions
    participant SP as spaces
    participant LI as library
    participant RT as Canal en direct

    MJ->>SE: Lancer la session
    SE->>SP: Accès à l'espace ?
    SP-->>SE: MJ, espace modifiable
    SE->>SE: Créer la session LIVE
    SE-->>MJ: Vue session
    MJ->>RT: Ouvrir le canal

    MJ->>SP: Créer un lien de session
    SP->>SE: Cette session est-elle dans cet espace ?
    SE-->>SP: Oui
    SP-->>MJ: Lien à envoyer
    MJ-->>J: Envoie le lien

    J->>SP: Ouvrir le lien, donner son nom
    SP->>SP: Créer un accès invité personnel
    SP-->>J: Entrée dans la session
    SP--)RT: GuestAccessCreated
    RT--)MJ: Signal : la vue a changé
    J->>SE: Lire la vue joueur
    SE->>SP: Accès ?
    SP-->>SE: Invité de cette session
    SE->>LI: Documents visibles pour cet accès
    LI-->>SE: Documents partagés
    SE-->>J: Vue joueur
    J->>RT: Ouvrir le canal

    MJ->>LI: Partager un document
    LI->>LI: Visibilité PUBLIC, enregistrée
    LI-->>MJ: Document partagé
    LI--)SE: DocumentVisibilityChanged
    SE--)RT: Prévenir les joueurs de la session
    RT->>SP: Accès toujours valide ?
    SP-->>RT: Oui
    RT--)J: Signal : la vue a changé
    J->>SE: Relire la vue joueur
    SE-->>J: Le document apparaît

    MJ->>SE: Terminer
    SE->>SE: Session CLOSED
    SE--)SP: SessionClosed
    SP->>SP: Fin de l'accès dans 24 heures
    SE--)RT: Fermer les connexions
    Note over J,SP: Pendant 24 heures, l'invité relit encore la session
```

- Chaque lecture redemande l'accès. Le signal ne porte aucun contenu.
- Si un événement se perd, la vue du joueur se relit seule à intervalle régulier, et un passage de fond fixe la
  fin de l'accès.
- Les refus et les cas limites sont dans la page de domaine de chaque feature.

## Les schémas du projet

Chaque schéma vit dans une seule page.

### Besoin

| Sujet | Page |
|---|---|
| Cas d'utilisation par acteur, dépendances | [Cas d'utilisation](cas-d-utilisation.md) |
| Carte d'expérience, déroulement et stories | La page « besoin » de chaque feature : [mode local](../../features/local-mode/besoin.md), [espaces](../../features/spaces/besoin.md), [bibliothèque](../../features/library/besoin.md), [sessions](../../features/sessions/besoin.md), [comptes](../../features/accounts/besoin.md), [recherche](../../features/search/besoin.md) |
| Enchaînement des écrans | [Interface](../interface.md#navigation), et en résumé [le cahier des charges](cahier-des-charges.md#carte-de-navigation) |

### Structure

| Sujet | Page |
|---|---|
| Contexte, conteneurs, intérieur de l'API, événements, déploiement | [Dossier d'architecture](dossier-d-architecture.md) |
| Carte des features | [Cahier des charges](cahier-des-charges.md#carte-des-features) |
| Couches et projets | [Architecture](../../architecture/README.md#four-layers-and-the-dependency-rule) |
| Frontières de confiance | [Sécurité](securite.md#flux-de-données-et-frontières-de-confiance) |
| Classes | [Espaces](../../features/spaces/domaine.md#agrégats), [bibliothèque](../../features/library/domaine.md#agrégats), [sessions](../../features/sessions/domaine.md#les-objets) |

### États

| Objet | Page |
|---|---|
| Espace, invitation, membre, accès invité | [Espaces](../../features/spaces/domaine.md#états) |
| Document, visibilité et corbeille | [Bibliothèque](../../features/library/domaine.md#états) |
| Session | [Sessions](../../features/sessions/domaine.md#les-états-dune-session) |
| Espace local pendant la migration | [Mode local](../../features/local-mode/domaine.md#migration-vue-par-le-navigateur) |

### Échanges dans le temps

| Sujet | Page |
|---|---|
| Créer un espace, inviter, rejoindre, convertir un invité, associer un personnage, effacer | [Espaces](../../features/spaces/domaine.md#flux) |
| Dossiers de départ, vie d'un document, scénario, partage | [Bibliothèque](../../features/library/domaine.md#flux) |
| Vue, lancement, épinglage, création à la volée, fin, entrée du joueur | [Sessions](../../features/sessions/domaine.md#les-flux) |
| Chercher | [Recherche](../../features/search/besoin.md#séquence-de-recherche) |
| Inscription, connexion, Google, mot de passe, suppression | [Comptes](../../features/accounts/domaine.md) |
| Import d'un espace | [Mode local](../../features/local-mode/domaine.md#import-dun-espace) |
| Décision d'accès | [Accès aux espaces](../../architecture/acces-aux-espaces.md#la-décision) |
| Diffusion en direct | [Temps réel](../../architecture/temps-reel.md#la-séquence) |
| Gel des espaces, après le MVP | [Espaces, UC-15](../../features/spaces/besoin.md#uc-15--geler-les-espaces-au-retour-en-gratuit) |

### Données

| Sujet | Page |
|---|---|
| Modèle conceptuel, dictionnaire | [Modèle de données](donnees.md) |
| Tables de chaque feature | [Modèle de données](donnees.md#modèle-logique) |
