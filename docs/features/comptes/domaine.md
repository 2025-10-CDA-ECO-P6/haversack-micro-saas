---
type: feature
title: "Comptes : domaine"
description: Comment l'inscription, la connexion et la suppression se déroulent, ce que chaque feature efface, et où vit le nom d'affichage.
---

# Comptes : domaine

Le compte lui-même est celui du template, sans modèle à ajouter. Deux choses sont à coder : le nom
d'affichage, et la réaction de chaque feature à une suppression. Les noms de types nouveaux sont des
esquisses.

## Qui possède quoi

| Donnée | Où | État |
|---|---|---|
| Adresse, mot de passe, sessions, lien avec Google, langue | Le module d'authentification du template | existe |
| Inscription en attente du code | Le même module | existe |
| Date de la dernière connexion | Le même module | à coder (R-ACC-22) |
| Nom d'affichage | La feature profiles | à coder |
| Rôle dans un espace, limites de l'offre | [espaces](../espaces/domaine.md) | à coder |

Une feature ne connaît un compte que par son identifiant. Aucune clé étrangère ne va vers un compte.

## S'inscrire par e-mail

```mermaid
sequenceDiagram
    actor P as Personne
    participant E as Écran
    participant A as Authentification
    participant M as E-mail
    participant N as profiles
    participant S as espaces

    P->>E: Adresse, mot de passe, 16 ans ou plus
    E->>A: Inscription
    A-->>E: « En attente », toujours
    alt Adresse libre
        A-)M: Code à huit chiffres
    else Adresse déjà connue
        A-)M: Avis au titulaire
    end
    P->>E: Saisit le code
    E->>A: Vérification
    alt Code refusé
        A-->>E: Une seule erreur, quelle que soit la cause
        E-->>P: Ressaisir, ou recevoir un autre code
    else Code accepté
        A->>A: Crée le compte, adresse prouvée
        A-)S: UserAccountCreated
        A-->>E: Connecté
        P->>E: Choisit son nom
        E->>N: Enregistre le nom
        E-->>P: Création d'une campagne, migration, espace ou session
    end
```

Le détail des limites (durée du code, essais, renvois) est dans
[Comptes](../comptes.md#inscription-et-confirmation-de-ladresse-e-mail).

La naissance d'un compte, par e-mail ou avec Google, s'annonce par un événement, `UserAccountCreated`. La feature
espaces crée alors l'espace personnel. Si l'annonce se perd, il est créé à la première ouverture (R-SPA-05). Le
template n'a pas cet événement : il s'ajoute à côté de `UserAccountDeleted`.

## Se connecter et rester connecté

```mermaid
sequenceDiagram
    actor P as Personne
    participant E as Écran
    participant A as Authentification

    P->>E: Adresse et mot de passe
    E->>A: Connexion
    alt Refus, quelle que soit la cause
        A-->>E: Une seule erreur
    else Accepté
        A-->>E: Jeton d'accès court, jeton de renouvellement
        E-->>P: Tableau de bord, ou l'espace ou la session dont le lien a été ouvert
    end
    loop Quand le jeton d'accès expire
        E->>A: Présente le jeton de renouvellement
        alt Jeton jamais utilisé
            A-->>E: Nouvelle paire de jetons
        else Jeton déjà utilisé
            A->>A: Termine toutes les sessions du compte
            A-->>E: Refus
        else Connexion de plus de 30 jours
            A-->>E: Refus, se connecter de nouveau
        end
    end
```

## Entrer avec Google

```mermaid
sequenceDiagram
    actor P as Personne
    participant E as Écran
    participant G as Google
    participant A as Authentification
    participant S as espaces

    P->>E: « Continuer avec Google »
    E->>G: Demande d'identité
    G-->>E: Jeton d'identité
    E->>A: Jeton d'identité
    A->>A: Vérifie le jeton et la preuve de l'adresse
    alt Jeton refusé, ou adresse non prouvée
        A-->>E: Refus, aucun compte créé ni relié
    else Compte prouvé à cette adresse
        A->>A: Relie Google au compte
        A-->>E: Connecté
        E-->>P: Tableau de bord, ou l'espace ou la session dont le lien a été ouvert
    else Aucun compte prouvé
        A->>A: Crée le compte et met fin aux inscriptions en attente
        A-)S: UserAccountCreated
        A-->>E: Connecté, compte créé
        E-->>P: Confirmer le nom d'affichage, attester 16 ans ou plus
    end
```

## Réinitialiser le mot de passe

```mermaid
sequenceDiagram
    actor P as Personne
    participant E as Écran
    participant A as Authentification
    participant M as E-mail

    P->>E: « Mot de passe oublié ? », adresse
    E->>A: Demande de lien
    A-->>E: Même réponse, compte ou non
    opt Un compte existe
        A-)M: Lien, valable 15 minutes
    end
    P->>E: Ouvre le lien, choisit un mot de passe
    E->>A: Adresse, jeton, mot de passe
    alt Jeton expiré ou dépassé
        A-->>E: Refus
        E-->>P: Demander un autre lien
    else Jeton valable
        A->>A: Change le mot de passe, termine toutes les sessions
        A-->>E: Fait
        E-->>P: Connexion
    end
```

## Supprimer le compte

```mermaid
sequenceDiagram
    actor P as Personne
    participant E as Écran
    participant S as espaces
    participant A as Authentification
    participant M as E-mail
    participant F as Chaque feature

    P->>E: Ouvre la suppression
    E->>S: Mes espaces qui ont d'autres membres
    S-->>E: Liste, peut-être vide
    E-->>P: Conséquences, et espaces à régler d'abord
    P->>E: Preuve d'identité et confirmation
    E->>A: Suppression
    alt Preuve refusée
        A-->>E: Refus, rien n'est changé
    else Preuve acceptée
        A->>M: E-mail de confirmation
        A->>A: Supprime le compte et ses sessions
        A-->>E: Fait
        E-->>P: Accueil, déconnecté
        A-)F: UserAccountDeleted, après l'enregistrement
        F->>F: Vérifie que le compte n'existe plus, puis efface ou anonymise
    end
    loop Balayage régulier
        F->>F: Applique la même politique aux comptes disparus
    end
```

- **L'e-mail part avant**, car l'adresse disparaît avec le compte. Le template n'envoie rien à cette
  étape : l'envoi s'ajoute entre la preuve et la suppression. Un envoi qui échoue ne doit pas retenir la
  suppression, qui est un droit.
- **La suppression ne dépend d'aucune autre feature.** C'est pourquoi le serveur ne vérifie pas les
  espaces (RB-10-17).
- **Aucun compte fantôme** ne reste : ni état « supprimé », ni adresse remplacée. L'adresse est libre
  pour un nouveau compte, qui repart vide.

## Supprimer un compte sans demande

Un passage régulier, à ajouter aux [tâches de fond](../taches-de-fond.md), supprime deux sortes de comptes :

| Compte | Ce que fait le passage |
|---|---|
| Créé avec Google depuis plus de 7 jours, sans profil (R-ACC-17) | Il le supprime. Sans nom enregistré, il n'y a pas d'attestation non plus (R-ACC-15) |
| Sans connexion depuis 24 mois (R-ACC-22) | Il envoie l'e-mail et note la date d'envoi. Trente jours plus tard, il supprime le compte, sauf connexion entre-temps |

Chaque suppression publie `UserAccountDeleted`, comme une suppression demandée. Le module d'authentification doit donc
garder trois données de plus : la naissance par Google, la dernière connexion et la date de l'e-mail. Une connexion
efface cette dernière.

## Ce que chaque feature fait

| Feature | Supprime | Garde, sous une identité anonyme |
|---|---|---|
| profiles | Le nom d'affichage | — |
| [espaces](../espaces/regles.md) | Les espaces dont le compte est propriétaire, corbeille comprise ; ses appartenances et ses accès invités dans les espaces des autres ; le registre de ses imports (`SpaceImports`) | — |
| [bibliothèque](../bibliotheque/regles.md) | Le contenu des espaces supprimés, images comprises ; après le MVP, les documents `PLAYER_PRIVATE` dont il est l'auteur, partout | La fiche de son personnage ; après le MVP, ses documents `PUBLIC` et `GM_ONLY` dans les espaces des autres |
| [sessions](../sessions/regles.md) | Les sessions des espaces supprimés | Les sessions des espaces des autres |
| recherche | Rien : elle ne possède aucune donnée | — |
| Fichiers, du template | Les fichiers du compte | — |
| Journal de sécurité, du template | Rien tout de suite | Les événements, par identifiant de compte et sans adresse, jusqu'à leur purge |

- « Après le MVP » : d'ici là, personne n'écrit dans l'espace d'un autre, et il n'y a rien à effacer ni à garder.
- Les espaces du compte sont effacés sans passer par la corbeille : plus personne ne pourrait les
  restaurer. La feature espaces prévient les autres membres actifs par e-mail (R-SPA-45).
- Les features bibliothèque et sessions apprennent la fin d'un espace par la feature espaces, pas par le compte.
- Le template efface l'auteur des lignes partagées (`CreatedBy`, `LastModifiedBy`). La feature bibliothèque ne peut
  donc pas s'y fier pour retrouver les documents privés d'un compte : elle garde l'auteur dans une donnée à elle.
- Une ligne sans auteur s'affiche « Compte supprimé » (R-ACC-12).

## La feature profiles

Un profil est un nom relié à un compte. Il n'a pas d'état à protéger au-delà de la forme du nom, donc la
[forme simple](../../architecture/formes-d-une-feature.md) suffit.

| Opération | Qui | Effet |
|---|---|---|
| Lire son profil | Le titulaire | Son nom, ou rien s'il n'en a pas encore |
| Enregistrer son nom | Le titulaire | Crée ou remplace le nom |

**Port offert** : donner le nom de plusieurs comptes à partir de leurs identifiants. La feature espaces s'en sert pour
la liste des membres, et pour le nom du MJ sur l'écran d'un lien utilisable. Un compte sans profil est rendu sans nom.
L'appelant du port a déjà vérifié l'accès à l'espace, ou que le lien est utilisable (R-ACC-09).

**Événement reçu** : `UserAccountDeleted`, qui supprime le profil.

**Événement émis** : aucun. Comme personne ne copie le nom, personne n'a besoin d'apprendre qu'il change
(R-ACC-08).

Le nom d'un invité n'est pas un profil : il vit avec son accès, dans [espaces](../espaces/domaine.md).

## Données

```mermaid
erDiagram
    ACCOUNT ||..o| PROFILE : "même identifiant, sans clé étrangère"
    ACCOUNT ||--o{ EXTERNAL_LOGIN : "relié à"
    ACCOUNT ||--o{ SESSION_FAMILY : "ouvre"
    ACCOUNT {
        uuid id PK
        text email UK
        text password_hash "vide avec Google seul"
        text language
        timestamptz created_at
        bool born_from_google "à ajouter"
        timestamptz last_signed_in_at "à ajouter"
        timestamptz inactivity_notice_at "à ajouter, nullable"
    }
    EXTERNAL_LOGIN {
        text provider PK
        text subject PK
        uuid account_id
    }
    SESSION_FAMILY {
        uuid id PK
        uuid account_id
        timestamptz created_at
    }
    PROFILE {
        uuid OwnerId PK
        varchar DisplayName "100 caractères au plus"
        timestamptz CreatedAt
        timestamptz LastModifiedAt
    }
```

Seule la table `PROFILE` est à créer, avec trois colonnes sur `ACCOUNT`. Le reste résume les tables du template,
dont les noms et les colonnes exacts sont dans ses migrations.
