---
type: feature
title: "Comptes : besoin"
description: Pourquoi quelqu'un crée un compte Haversack, comment il y entre, ce qu'il y règle et comment il le supprime (UC-10).
---

# Comptes : besoin

Cette page décrit UC-10, ses stories (US-UC-10) et son parcours UJ-UC-10. Le serveur sait déjà
créer un compte, connecter, réinitialiser un mot de passe et supprimer : c'est dans
[Comptes](../comptes.md) et [Authentification](../authentification.md). Restent à coder les écrans, le nom
d'affichage, l'e-mail de suppression, la fin des comptes inactifs et ce que chaque feature efface.

## UC-10 — Créer un compte et y passer ses espaces

**But** : sauvegarder son travail en ligne, partager avec ses joueurs, retrouver ses espaces sur un autre
appareil.

**Acteurs** : un MJ ou un joueur.

| Persona | D'où vient la demande |
|---|---|
| Émilie | Travaille en mode local et veut partager ou sauvegarder |
| Thomas | Veut ses campagnes sur plusieurs appareils, dès le départ |
| Lucas | Arrive par un lien d'invitation et veut garder son accès |

Le compte répond à un besoin concret. Il n'est jamais imposé au démarrage.

**Préconditions** : aucune pour s'inscrire. Un compte pour se connecter.

### S'inscrire par e-mail

1. La personne ouvre l'inscription, directement ou depuis une invite du mode local.
2. Elle saisit son adresse et un mot de passe de 12 caractères au moins, et atteste avoir 16 ans ou plus.
3. Le système répond toujours la même chose : un code à huit chiffres arrive par e-mail. Aucun compte
   n'existe encore.
4. Elle saisit le code. Le compte est créé, à l'offre gratuite, et elle est connectée.
5. Elle choisit son nom d'affichage.
6. Elle arrive au bon endroit, selon [où elle arrive](#où-lon-arrive).

### S'inscrire ou se connecter avec Google

1. La personne choisit « Continuer avec Google », depuis l'inscription ou la connexion.
2. Google l'authentifie et prouve son adresse.
3. Le système trouve ou crée le compte :
   - aucun compte à cette adresse : il en crée un, sans mot de passe ni code ;
   - un compte à cette adresse : il y relie Google et la connecte.
4. Au premier accès, elle confirme son nom d'affichage, prérempli avec celui de Google, et
   atteste avoir 16 ans ou plus (R-ACC-15).
5. Elle arrive au bon endroit.

### Se connecter

1. La personne saisit son adresse et son mot de passe.
2. Le système la connecte et ouvre le tableau de bord, ou l'espace ou la session dont elle a ouvert
   le lien.

### Où l'on arrive

| Situation | Arrivée |
|---|---|
| Nouveau compte, sans donnée locale | La création d'une campagne, sans écran de bienvenue |
| Nouveau compte, avec des données locales | La confirmation de migration, puis le tableau de bord |
| Nouveau compte, depuis un lien d'espace | L'espace qui l'invite (A3) |
| Nouveau compte, depuis l'écran d'un lien de session | La session, avec l'accès relié à son compte, sans demande au MJ |
| « Créer un compte » depuis la vue joueur, que le compte soit neuf ou retrouvé | La session qu'elle suivait, et une demande au MJ pour devenir membre (R-SPA-53) |
| Compte existant, depuis un lien d'espace | L'espace qui l'invite, dont elle devient membre (A3) |
| Compte existant, depuis l'écran d'un lien de session | La session, avec l'accès relié à son compte, sans demande au MJ |
| Compte existant, sinon | Le tableau de bord |

La migration, son échec (E5) et sa reprise sont décrits par la feature mode local.

### Alternatives

- **A1, mot de passe oublié** : la personne demande un lien depuis la connexion. La réponse est la même
  si l'adresse est inconnue. Le lien vaut 15 minutes. Un compte créé avec Google peut s'en servir pour se
  donner un premier mot de passe.
- **A2, profil** : elle change son nom d'affichage, ou son mot de passe en donnant l'actuel.
- **A3, joueur invité** : avec un lien d'espace, elle se connecte ou crée son compte, et devient membre, car
  le lien vaut l'accord du MJ. La limite de joueurs de l'offre gratuite vaut aussi (RB-09-21). Depuis l'écran d'un
  lien de session, elle entre dans la session avec un accès relié à son compte. Depuis la vue joueur, « Créer un
  compte » garde son accès et envoie une demande au MJ ; elle devient membre quand le MJ l'accepte (R-SPA-53). Ces
  règles sont dans [espaces](../espaces/regles.md).
- **A4, suppression du compte** :
  1. Elle ouvre son profil et demande la suppression.
  2. L'écran montre ce qui sera effacé, ce qui restera, et qu'une copie peut rester 30 jours dans les sauvegardes.
  3. Si des espaces à elle ont d'autres membres, il les liste et demande de les régler d'abord.
  4. Elle prouve son identité et confirme.
  5. Le système envoie un e-mail de confirmation, supprime le compte, puis chaque feature efface ou rend
     anonyme ce qu'elle détient.
  6. Elle est déconnectée et revient à l'accueil.
- **A5, déconnexion** : elle se déconnecte depuis son profil et revient à l'accueil (R-ACC-16). Si une saisie n'est pas
  encore envoyée, l'écran la prévient : elle reste, ou part et perd cette saisie (R-ACC-18).

### Exceptions

- **E1, adresse déjà connue** : l'écran ne le dit pas. Le titulaire reçoit un e-mail qui l'oriente vers
  la connexion ou la réinitialisation.
- **E2, identifiants refusés** : un seul message, quelle que soit la cause.
- **E3, lien de réinitialisation refusé** : l'écran propose d'en demander un nouveau.
- **E4, espaces avec d'autres membres** : un avertissement, pas un refus.
- **E5, migration échouée** : le compte existe quand même, et les données locales restent intactes.
- **E6, compte Google sans nom ni attestation** : il est supprimé après 7 jours (R-ACC-17).
- **E7, compte inactif** : après 24 mois sans connexion, un e-mail prévient. Sans connexion dans les 30 jours, le compte
  est supprimé (R-ACC-22).

**Résultat** : la personne a un compte et elle est connectée. Après une suppression, le compte n'existe
plus, et rien ne permet de revenir en arrière.

Exigences liées : NFR-CONF-03, NFR-ACC-01, NFR-ACC-02, NFR-I18N-01 ([exigences](../../reference/exigences.md)).

## Déroulement

```mermaid
flowchart TD
    A1[Émilie, en mode local,<br/>veut partager ou sauvegarder] --> B[Invite à créer un compte]
    A2[Thomas veut ses campagnes<br/>sur plusieurs appareils] --> C[Inscription]
    A3[Lucas ouvre<br/>un lien d'invitation] --> C
    B --> C
    C --> F{Méthode}
    F -->|E-mail| E[Adresse, mot de passe,<br/>16 ans ou plus]
    E --> K[Code à huit chiffres<br/>reçu par e-mail]
    K --> V{Code accepté ?}
    V -->|Non| K2[Ressaisir,<br/>ou demander un autre code]
    K2 --> K
    V -->|Oui| N[Compte créé et connecté]
    F -->|Google| G{Compte à cette adresse ?}
    G -->|Non| N
    G -->|Oui| O{Venue d'un lien<br/>ou de la vue joueur ?}
    O -->|Non| T[Tableau de bord]
    O -->|D'un lien de session| SE
    O -->|De la vue joueur| DE
    O -->|D'un lien d'espace| J[L'espace qui invite]
    N --> D[Nom d'affichage,<br/>et 16 ans ou plus avec Google]
    D --> S{Situation}
    S -->|Lien d'espace| J
    S -->|Lien de session| SE[La session,<br/>accès relié au compte]
    S -->|Vue joueur| DE[La session suivie,<br/>et une demande au MJ]
    S -->|Données locales| M[Confirmation de migration]
    S -->|Aucune donnée locale| R[Création d'une campagne]
    M --> T
    L[Connexion] --> W{Identifiants acceptés ?}
    W -->|Oui| O
    W -->|Non| X[Message unique,<br/>lien « Mot de passe oublié »]
    X --> Y[Demande de lien]
    Y --> Z{Lien utilisé<br/>dans les 15 minutes ?}
    Z -->|Oui| NP[Nouveau mot de passe]
    Z -->|Non| Y
    NP --> L
    T --> P[Profil]
    P --> P1[Nom ou mot de passe modifié]
    P --> P2[Suppression du compte]
    P --> P3[Déconnexion,<br/>retour à l'accueil]
```

## Carte d'expérience

```mermaid
journey
    title Créer un compte et y passer ses espaces
    section Déclencher l'inscription
        Voir l'invite en mode local: 4: Émilie
        Vouloir un autre appareil: 5: Thomas
        Ouvrir un lien d'invitation: 5: Lucas
    section S'inscrire
        Ouvrir l'inscription: 5: Émilie, Thomas
        Saisir adresse et mot de passe: 4: Émilie, Thomas, Lucas
        Aller chercher le code reçu: 3: Émilie, Thomas, Lucas
        Choisir son nom d'affichage: 4: Émilie, Thomas, Lucas
    section Migrer ses données locales
        Reconnaître et confirmer ses espaces: 5: Émilie
        Retrouver son travail en ligne: 5: Émilie
    section Revenir
        Saisir adresse et mot de passe: 4: Émilie
        Se connecter avec Google: 5: Thomas
        Arriver au tableau de bord: 5: Émilie, Thomas
    section Gérer son compte
        Réinitialiser son mot de passe: 3: Émilie
        Changer son nom: 4: Émilie, Thomas
```

La note de l'étape du code est une estimation, à vérifier en entretien.

**Frictions**

- L'invite du mode local peut passer inaperçue. Le bon moment est la première tentative de partage.
- Le code oblige à quitter l'écran pour la boîte de réception. Lucas peut abandonner là.
- Un mot de passe à inventer freine quelqu'un qui vient de jouer sans compte.
- Un lien de 15 minutes expire si l'e-mail est lu tard.
- Le message unique de connexion n'aide pas la personne qui s'est trompée de bonne foi.

**Opportunités**

- Google en premier sur l'inscription et la connexion : ni code, ni mot de passe.
- Dire où l'on va : « Vous rejoignez la campagne de … » quand on vient d'un lien d'espace.
- Garder l'écran du code ouvert, accepter un code collé, et proposer d'en renvoyer un.
- Mettre « Mot de passe oublié ? » à côté du message de refus.

## Stories

| Story | Titre | Couvre |
|---|---|---|
| US-10-01 | S'inscrire avec une adresse et un mot de passe | Inscription, A3, E1 |
| US-10-02 | Se connecter avec une adresse et un mot de passe | Connexion, A5, E2 |
| US-10-03 | Entrer avec Google | Inscription et connexion Google, E6 |
| US-10-04 | Réinitialiser son mot de passe | A1, E3 |
| US-10-05 | Mettre à jour son profil | A2 |
| US-10-06 | Supprimer son compte | A4, E4, E7 |

```mermaid
flowchart LR
    UC01[UC-01<br/>Mode local] --> US1001[US-10-01<br/>S'inscrire]
    UC09[UC-09<br/>Accès à une session] --> US1001
    UC09 --> US1003[US-10-03<br/>Entrer avec Google]
    US1001 --> US1002[US-10-02<br/>Se connecter]
    US1002 --> US1004[US-10-04<br/>Réinitialiser le mot de passe]
    US1001 --> US1005[US-10-05<br/>Profil]
    US1002 --> US1006[US-10-06<br/>Supprimer le compte]
    US1001 --> UC11[UC-11<br/>Membres d'un espace]
    US1001 --> UC12[UC-12<br/>Vue joueur]
```

La priorité est dans la [matrice](../../../conception/vision/matrice-de-priorites.md).

## Après le MVP

- Discord comme second fournisseur. Avant d'en ajouter un, vérifier qu'il prouve l'adresse et qu'il donne la vraie :
  une adresse de relais, comme Apple en propose, ne retrouve pas un compte existant et en crée un second.
- Voir ses sessions de connexion, appareil par appareil, et les fermer.
- Transférer la propriété d'un espace avant de supprimer son compte.
- Garder ses notes de session en passant d'invité à membre.
- Offrir à l'écran la double authentification et les passkeys, que le serveur sait déjà gérer.
- Changer d'adresse depuis le profil, que le serveur sait déjà faire.
