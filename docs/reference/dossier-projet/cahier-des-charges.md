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
| Joueur membre | Lire ce qui est partagé, la fiche de son personnage et l'historique des sessions. Il faut un compte |
| Joueur invité | Lire ce qui est partagé et la fiche de son personnage, sans l'historique, pour une session et les 24 heures qui suivent sa fin |

Au MVP, les joueurs n'écrivent rien.

## Les fonctions

Chaque feature a ses pages : le besoin, les règles, les critères d'acceptation, le domaine, les écrans.

| Feature | Cas d'utilisation | Besoin | Règles |
|---|---|---|---|
| Mode local | UC-01 | [besoin](../../features/mode-local/besoin.md) | [règles](../../features/mode-local/regles.md) |
| Espaces | UC-02, UC-11 | [besoin](../../features/espaces/besoin.md) | [règles](../../features/espaces/regles.md) |
| Bibliothèque | UC-03, UC-04, UC-05, UC-13 | [besoin](../../features/bibliotheque/besoin.md) | [règles](../../features/bibliotheque/regles.md) |
| Sessions | UC-06 à UC-09, UC-12 | [besoin](../../features/sessions/besoin.md) | [règles](../../features/sessions/regles.md) |
| Comptes | UC-10 | [besoin](../../features/comptes/besoin.md) | [règles](../../features/comptes/regles.md) |
| Recherche | UC-14 | [besoin](../../features/recherche/besoin.md) | [règles](../../features/recherche/regles.md) |

### Les cas d'utilisation

Priorités lues dans [la matrice](../../../conception/vision/matrice-de-priorites.md). « Indispensable » : le produit
ne sort pas sans. « Important » : prévu au MVP, mais coupé en premier si le temps manque.

| Cas | Nom | Ce que la personne obtient | Priorité |
|---|---|---|---|
| UC-01 | Mode local sans compte | Le MJ prépare et mène sa partie dans son navigateur, sans s'inscrire | Indispensable |
| UC-02 | Créer un espace | Le MJ ouvre une campagne ou un one-shot, prêt à recevoir du contenu | Indispensable |
| UC-03 | Structurer un scénario | Le MJ découpe son histoire en scènes et y relie ses documents | Indispensable |
| UC-04 | Gérer les documents | Le MJ écrit, relie, range, retrouve et supprime ses documents | Indispensable |
| UC-05 | Organiser par dossiers | Le MJ range son contenu à sa façon | Dossiers : indispensable. Types et modèles de dossier : important |
| UC-06 | Vue session | Le MJ mène la partie avec ce qui lui sert sous la main | Indispensable |
| UC-07 | Créer à la volée | Le MJ note une idée ou crée un personnage sans quitter la partie | Indispensable |
| UC-08 | Partager aux joueurs | Le MJ montre un document à tous les joueurs de l'espace, et peut le retirer | Indispensable |
| UC-09 | Entrer par un lien | Un joueur rejoint la session sans créer de compte | Indispensable |
| UC-10 | Compte et passage en ligne | Le MJ crée un compte et y envoie ses espaces locaux | Indispensable |
| UC-11 | Gérer les membres | Le MJ invite, accepte et retire les joueurs d'un espace | Important |
| UC-12 | Vue du joueur | Le joueur lit sa fiche et ce qui est partagé | Important |
| UC-13 | Scénario réutilisable | Le MJ rejoue un scénario avec un autre groupe | Important, hors de la première livraison |
| UC-14 | Rechercher | Le MJ ou le joueur retrouve un document par son titre | Important |
| UC-15 | Gel des espaces | Un compte qui quitte l'offre Pro garde ses espaces en trop, en lecture seule | Après le MVP |

S'y ajoutent trois éléments indispensables sans cas à eux : l'espace personnel, l'export d'un espace et la mesure
d'usage qui vérifie les hypothèses.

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
    ACC -.->|"compte créé ou supprimé"| SPA
    ACC -.->|"compte supprimé"| LIB
    SPA -.->|"espace créé"| LIB
    SES -.->|"session terminée"| SPA
    LIB -.->|"document changé"| SES
```

- `accounts` vient du socle technique. Les autres features sont à coder.
- Le schéma montre l'essentiel. La page de domaine de chaque feature donne la liste complète de ses ports et
  de ses événements, par exemple [celle des espaces](../../features/espaces/domaine.md).
- Aucune feature ne lit les tables d'une autre : elle passe par un port ou un événement
  ([modules et frontières](../../architecture/modules-et-frontieres.md)).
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
    JOUEUR["Surface du joueur<br/>(entrée par un lien, ou par<br/>le tableau de bord avec un compte)"]

    TRANS --> TAB
    TAB --> PREP
    TAB --> PERSO
    TRANS -.->|"noter une idée sans compte"| PERSO
    TAB -->|"reprendre une session"| VUE
    TAB -->|"ouvrir un espace où l'on joue,<br/>ou une session rejointe en invité"| JOUEUR
    PREP -->|"lancer la session, revoir une session passée"| VUE
    VUE -.->|"ce que le MJ partage"| JOUEUR
```

L'espace personnel n'a ni joueurs ni vue session. La surface du joueur est séparée : elle ne montre jamais
que d'autres documents existent. La liste des écrans et les arbitrages sont dans
[l'interface](../interface.md), les dessins dans
[les maquettes](../../../conception/ux/maquettes/README.md).

## Offres et limites

Valeurs lues dans [la vision](../../../conception/vision/vision.md#3-modèle-de-monétisation) ; l'absence d'image et de
corbeille sans compte, dans [les règles du mode local](../../features/mode-local/regles.md).

| Façon d'utiliser | Pour entrer | Ce qu'elle permet | Limites |
|---|---|---|---|
| Mode local, qui n'est pas une offre | Rien | Préparer, mener une session, créer à la volée | La place du navigateur, environ 50 à 100 Mo ; un seul appareil ; ni partage, ni image, ni corbeille |
| Offre gratuite | Une adresse et un mot de passe, ou Google | Tout ce qui précède en ligne, le partage, plusieurs appareils | 3 espaces partagés actifs, 6 joueurs par session, 500 Mo de fichiers |
| Offre Pro, environ 7 € par mois | Un abonnement | Espaces et joueurs sans limite | 5 Go de fichiers ou plus |

Le MVP applique les limites de l'offre gratuite ; la vente de Pro vient après. L'espace personnel ne compte pas
dans les trois espaces. Les limites du compte ne touchent jamais le mode local.

## Exigences de qualité

Énoncés, raisons et critères dans [les exigences](../exigences.md). Une ligne de ce tableau n'en est que le titre.

| Exigence | Ce qu'elle demande |
|---|---|
| NFR-PERF-01 | En session, le MJ retrouve un document sans pause perceptible à table |
| NFR-PERF-02 | L'application est utilisable dès l'ouverture |
| NFR-PERF-03 | Créer, épingler ou partager en session ne gèle pas l'écran |
| NFR-PERF-04 | Les résultats de recherche suivent la frappe |
| NFR-OFF-01 | Le mode local marche entièrement sans réseau |
| NFR-OFF-02 | Les données locales se retrouvent intactes à l'ouverture suivante |
| NFR-OFF-03 | Un risque de perte est annoncé avant, avec une action pour l'éviter |
| NFR-OFF-04 | Une coupure pendant une session en ligne ne fait rien perdre |
| NFR-OFF-05 | Une coupure pendant la préparation en ligne ne fait rien perdre |
| NFR-CONF-01 | Un joueur ne voit jamais ce que le MJ garde privé ; seule exception, la fiche de son personnage |
| NFR-CONF-02 | En mode local, rien ne quitte l'appareil sans une action explicite |
| NFR-CONF-03 | Supprimer son compte supprime réellement ses données personnelles |
| NFR-CONF-04 | Le mode local dit que toute personne utilisant l'appareil peut lire les données |
| NFR-ACC-01 | Tout se fait au clavier |
| NFR-ACC-02 | Un lecteur d'écran suffit pour utiliser l'application |
| NFR-ACC-03 | L'écran reste lisible en faible éclairage |
| NFR-ACC-04 | Le texte se lit à la distance d'un écran posé sur la table |
| NFR-I18N-01 | L'interface est en français |
| NFR-I18N-02 | Une langue s'ajoute sans refaire l'application |
| NFR-I18N-03 | Le contenu s'écrit dans toutes les langues |
| NFR-ECO-01 | Une page reste légère, sous un budget fixé |
| NFR-ECO-02 | Les textes envoyés sont compressés |
| NFR-ECO-03 | Une seconde visite ne retélécharge pas l'application |
| NFR-ECO-04 | Une session calme ne sollicite presque pas le réseau |
| NFR-ECO-05 | Une image est envoyée à la taille utile |
| NFR-ECO-06 | L'essentiel marche sur un ordinateur de dix ans et un réseau lent |
| NFR-ECO-07 | Aucun service tiers inutile, peu de polices |
| NFR-ECO-08 | Chaque donnée a une fin de vie |

## Contraintes

| Contrainte | Page qui fait foi |
|---|---|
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
