---
type: feature
title: "Espaces : besoin"
description: Ce que le MJ veut faire avec ses espaces et ses joueurs, les cas d'utilisation UC-02, UC-11 et UC-15, leurs parcours, et ce qui attend après le MVP.
---

# Espaces : besoin

Deux cas d'utilisation sont au MVP : créer un espace (UC-02) et gérer ses membres (UC-11). Le gel des espaces
(UC-15) vient après. L'entrée du joueur par un lien (UC-09) est décrite dans la feature sessions ; ses règles
d'accès sont [ici](regles.md#accès-invité).

## UC-02 — Créer un espace de jeu

**But** : créer une campagne ou un one-shot pour préparer sa table, sans configuration longue.

**Acteur** : le MJ, avec ou sans compte.

**Préconditions** : l'application est accessible. L'espace personnel existe déjà ; il ne se crée pas ici.

**Scénario nominal**

1. Le MJ ouvre son tableau de bord.
2. Il choisit « Nouvelle campagne ».
3. Il donne un nom. S'il le souhaite, il ajoute une description et un système de jeu. Le type est campagne
   par défaut ; il peut choisir one-shot.
4. Il valide.
5. L'espace est créé et s'ouvre.
6. Quatre dossiers y sont déjà : Personnages, Joueurs, Scénarios et Notes. S'y ajoute « Non classés ».

**Alternatives**

- **A1 — One-shot express** : après le MVP. D'ici là, un one-shot suit le scénario nominal.
- **A2 — Brouillon** : écarté. Avec un seul champ obligatoire, un brouillon n'apporte rien.
- **A3 — Sans système de jeu** : l'espace est générique. C'est le cas conseillé pour un système narratif ou
  maison, ou pour un MJ qui en change.

**Exceptions**

- **E1 — Nom manquant** : la validation est refusée et le nom est signalé comme obligatoire.
- **E2 — Erreur à la création** : un message le dit, la saisie est gardée, et aucun espace à moitié créé ne
  reste.
- **Limite atteinte** : un compte gratuit qui a déjà 3 espaces partagés actifs ne peut pas en créer un autre.
  « Nouvelle campagne » le dit avant le formulaire (RB-02-12), et le serveur vérifie encore à la validation.

**Résultat** : le MJ peut préparer son contenu. Son tableau de bord montre tous les espaces dont il est
propriétaire ou membre, et il passe de l'un à l'autre.

### Archiver, supprimer, restaurer

- **Archiver** met un espace de côté. Il se lit encore, ne se modifie plus, et ne compte plus dans la limite.
  Il faut d'abord clore la session en cours. Le MJ peut désarchiver à tout moment, si la limite le permet.
- **Supprimer** met l'espace en corbeille pendant 30 jours. Une suppression par erreur se rattrape donc.
  Passé ce délai, l'espace est perdu, images comprises.
- **Supprimer son compte** efface aussi ses espaces, aussitôt et sans corbeille (R-SPA-17). Les membres en
  sont prévenus par e-mail (R-SPA-45).

Les règles sont dans [Archiver](regles.md#archiver) et
[Supprimer et restaurer](regles.md#supprimer-et-restaurer).

## Parcours de création (UJ-UC-02)

| Persona | Attente |
|---|---|
| Nadia, une séance par mois | Créer sa première campagne sans y passer la soirée |
| Antoine, plusieurs campagnes | Créer la troisième et l'adapter à son système |
| Sonia, 3 à 5 one-shots par mois | Être prête en moins de 30 secondes (après le MVP) |
| Émilie, improvisatrice | Ne rien devoir configurer avant de commencer |
| Thomas, organisé | Créer un espace sans devoir importer ses notes |

```mermaid
journey
    title Créer un espace de jeu
    section Arrivée
      Ouvrir le tableau de bord: 4: Nadia, Antoine
      Ouvrir le tableau de bord: 5: Sonia
    section Création d'une campagne
      Choisir Nouvelle campagne: 4: Nadia, Antoine
      Saisir le nom: 5: Nadia, Antoine
      Valider la création: 5: Nadia, Antoine
    section One-shot express, après le MVP
      Choisir Lancer un one-shot: 5: Sonia
      Saisir un titre de scénario: 5: Sonia
      Arriver dans l'éditeur ou la vue session: 5: Sonia
    section Prise en main
      Découvrir les dossiers de départ: 4: Nadia
      Renommer les dossiers: 5: Antoine
      Commencer à ajouter du contenu: 4: Nadia, Antoine
```

```mermaid
flowchart TD
    A([Tableau de bord]) --> B{Choix}
    B --> C[Nouvelle campagne]
    B -.->|après le MVP| D[Lancer un one-shot]

    C --> E{Compte gratuit avec<br/>3 espaces partagés actifs ?}
    E -->|Non, ou mode local| F[Saisir le nom<br/>description et système facultatifs<br/>type campagne ou one-shot]
    E -->|Oui| H[Refus expliqué<br/>invitation à passer à Pro]
    F --> I[Validation]
    I --> V{Encore sous la limite ?<br/>vérifié par le serveur}
    V -->|Non| H
    V -->|Oui, ou mode local| J[Espace ouvert<br/>dossiers de départ présents]
    J --> K[Ajouter du contenu]
    J --> L[Renommer les dossiers]

    D -.-> M{Scénario ?}
    M -.->|Nouveau| N[Saisir un titre]
    N -.-> O[Éditeur de scénario]
    M -.->|Existant| P[Choisir dans sa bibliothèque]
    P -.-> Q[Vue session]
```

| Friction | Réponse |
|---|---|
| Ne pas savoir par où commencer à la première visite | Une action de création visible, et un espace personnel déjà prêt |
| Un formulaire qui paraît long | Seul le nom est demandé |
| Un nom vide refusé sans explication | Le message est sous le champ, sans rechargement |
| Aucun signe après la validation | L'espace s'ouvre tout de suite |
| Des dossiers qui semblent imposés | Ils se renomment en un geste, une fois l'espace créé |
| La limite atteinte au moment de créer | Un refus clair ; rien n'est supprimé |

**Opportunités** : la première campagne créée installe la confiance. Pouvoir renommer les dossiers montre à
Antoine que l'outil accepte tous les systèmes. La limite est le moment naturel pour présenter Pro.

## Stories de UC-02

| Story | Sujet | Quand |
|---|---|---|
| US-02-00 | Disposer d'un espace personnel | MVP |
| US-02-01 | Créer une campagne ou un one-shot | MVP |
| US-02-02 | Lancer un one-shot en express | Après le MVP |
| US-02-03 | Être bloqué et guidé à la limite | MVP |
| US-02-04 | Lancer un one-shot depuis un scénario | Après le MVP |
| US-02-05 | Garder un brouillon | Écartée |

```mermaid
flowchart TD
    A[MJ au tableau de bord] --> B{Action choisie}
    B -- Nouvelle campagne --> G{Limite atteinte ?}
    G -- Oui --> H[Refus et invitation à passer à Pro<br/>US-02-03]
    G -- Non --> C[Formulaire<br/>nom obligatoire]
    B -. Lancer un one-shot, après le MVP .-> D{Scénario existant ?}
    C --> E{Nom présent ?}
    E -- Non --> F[Message sous le champ]
    F --> C
    E -- Oui --> V{Encore sous la limite ?<br/>vérifié par le serveur}
    V -- Non --> H
    V -- Oui --> I[Espace créé]
    I --> J[La feature library crée<br/>4 dossiers et Non classés]
    I --> K[Ouverture du nouvel espace]
    D -. Non .-> L[Saisie du titre]
    D -. Oui .-> P[Choix dans la bibliothèque<br/>US-02-04]
    L -.-> M{Limite atteinte ?}
    P -.-> M
    M -. Oui .-> H
    M -. Non, nouveau scénario .-> O[Éditeur de scénario]
    M -. Non, scénario existant .-> S[Vue session]
```

```mermaid
flowchart LR
    US0200["US-02-00<br/>Espace personnel"]
    US0201["US-02-01<br/>Créer une campagne"]
    US0202["US-02-02<br/>One-shot express<br/>après le MVP"]
    US0203["US-02-03<br/>Refus à la limite"]
    US0204["US-02-04<br/>One-shot depuis un scénario<br/>après le MVP"]
    UC13["UC-13<br/>Scénario réutilisable<br/>après le MVP"]
    US0201 --> US0203
    US0202 --> US0203
    UC13 --> US0202
    UC13 --> US0204
    US0202 --> US0204
```

Ordre conseillé : US-02-00, US-02-01, puis US-02-03 sans attendre, car une création sans limite serait
difficile à reprendre.

## UC-11 — Gérer les membres d'un espace partagé

**But** : décider qui entre dans son espace. Inviter des joueurs, leur associer un personnage, retirer un
accès.

**Acteurs** : le MJ propriétaire ; les joueurs invités.

**Préconditions** : un espace partagé en ligne existe, et le MJ en est propriétaire.

**Scénario nominal — Inviter un joueur**

1. Dans la vue campagne, le MJ choisit « Inviter des joueurs » : les paramètres de la campagne s'ouvrent.
2. Il choisit « Créer un lien ».
3. S'il le souhaite, il fixe une date d'expiration et un nombre maximal d'utilisations.
4. Le lien est créé. C'est un lien d'espace : il fait entrer un membre, dans la durée.
5. Le MJ copie le lien et le partage où il veut : Discord, WhatsApp, e-mail.
6. Le joueur ouvre le lien, se connecte ou crée son compte, et devient membre aussitôt.

Le lien pour une seule séance se crée depuis la vue session (UC-09). Les autres gestes partent de la gestion des
membres, qui s'ouvre depuis les paramètres.

**Alternatives**

- **A1 — Associer un personnage** : le MJ choisit un membre et un personnage, existant ou nouveau. Le joueur
  lit alors la fiche, même privée MJ.
- **A2 — Révoquer une invitation** : le lien ne sert plus.
- **A3 — Retirer un membre** : il perd l'accès tout de suite. Son personnage reste.
- **A4 — Joueur sans compte** : il entre par un lien de session, comme invité (UC-09). Le MJ lui associe un
  personnage à son arrivée : toute la table partage le même lien, qui ne peut donc en viser aucun (R-SPA-43).

**Exceptions**

- **E1 — Joueur déjà membre** : le lien ouvre simplement l'espace, sans doublon.
- **E2 — Invitation expirée** : elle ne se réactive pas. Le MJ en crée une autre.
- **E3 — Espace archivé** : ses liens ne servent plus tant qu'il est archivé. Ses membres le lisent encore.
- **E4 — Limite de 6 joueurs atteinte** : le lien n'ouvre rien, et une demande ne peut pas être acceptée (RB-09-21).

**Résultat** : le lien est utilisable, ou le membre est retiré, ou le joueur a son personnage.

## Parcours de gestion des membres (UJ-UC-11)

Émilie veut inviter en 30 secondes. Thomas gère une table stable et suit ses accès.

```mermaid
journey
    title Gérer les membres d'un espace partagé
    section Émilie crée un lien en 30 secondes
        Cliquer sur Inviter des joueurs: 5: Émilie
        Arriver dans les paramètres: 5: Émilie
        Cliquer sur Créer un lien: 5: Émilie
        Copier le lien et le coller dans Discord: 5: Émilie
    section Thomas règle une invitation
        Ouvrir les paramètres: 5: Thomas
        Fixer la date d'expiration: 4: Thomas
        Fixer le nombre d'utilisations: 3: Thomas
        Créer et copier le lien: 5: Thomas
    section Thomas associe un personnage
        Voir que le joueur a rejoint: 5: Thomas
        Ouvrir le membre dans la liste: 4: Thomas
        Choisir le personnage: 4: Thomas
        Confirmer: 5: Thomas
    section Thomas révoque une invitation
        Repérer le lien en trop: 4: Thomas
        Cliquer sur Révoquer: 5: Thomas
        Confirmer: 4: Thomas
        Voir le lien révoqué: 5: Thomas
    section Thomas retire un membre
        Repérer le membre inactif: 4: Thomas
        Cliquer sur Retirer: 4: Thomas
        Confirmer le retrait: 3: Thomas
        Voir que le personnage reste: 4: Thomas
```

```mermaid
flowchart TD
    Start[MJ dans les paramètres de campagne] --> Action{Quelle action ?}
    Action -->|Suivre les accès| Membres[Gestion des membres]

    Action -->|Créer un lien| Options[Date et nombre d'utilisations<br/>facultatifs]
    Action -.->|Inviter pour une séance| LienSession[Depuis la vue session<br/>lien de session, UC-09]
    Options --> Lien[Lien d'espace créé<br/>US-11-01]
    Lien --> Copie[Le MJ copie et partage]
    Copie --> Ouvre{Le joueur ouvre le lien}
    Ouvre -->|Avec un compte| Place{Moins de 6 joueurs ?}
    Place -->|Oui| Membre[Membre ACTIVE, vue UC-12]
    Place -->|Non| Plein[Refus sobre<br/>le MJ voit la limite]
    Ouvre -->|Sans compte| Compte[Création du compte, UC-10]
    Compte --> Place
    Ouvre -->|Déjà membre| E1[L'espace s'ouvre<br/>aucun doublon]
    Ouvre -->|Expiré, révoqué<br/>ou espace archivé| Mort[Ce lien n'est pas utilisable<br/>rien n'est dit de l'espace]

    Membres -->|Révoquer| Rev[Confirmation<br/>US-11-02]
    Rev --> Revoquee[Invitation REVOKED]
    Revoquee -.-> Mort

    Membres -->|Retirer| Ret[Confirmation<br/>US-11-03]
    Ret --> Retire[Membre REMOVED<br/>personnage conservé]
    Retire --> Encore{Réinviter ?}
    Encore -->|Oui| Options
    Encore -->|Non| Fin[Fin]

    Membres -->|Associer| Choix[Choisir un membre et un personnage<br/>US-11-04]
    Choix --> Unique{Déjà associé ?}
    Unique -->|Oui| Refus[Refus, avec le nom du joueur]
    Unique -->|Non| Fait[Le joueur lit la fiche<br/>RB-12-01]
```

| Friction | Persona | Réponse |
|---|---|---|
| « Lien d'espace » et « lien de session » parlent technique | Émilie | Dire « Accès durable à la campagne » et « Accès pour une session » |
| Devoir quitter la session pour inviter | Émilie | Le lien de session se crée dans la vue session |
| Ne pas savoir si le joueur a rejoint | Thomas | La liste montre chaque membre et les utilisations restantes |
| Associer un personnage sans savoir si le joueur l'a vu | Thomas | Le joueur voit sa fiche dès l'association ; pas de notification au MVP |
| Craindre de tout perdre en retirant quelqu'un | Thomas | Écrire : « Le personnage de ce joueur reste dans l'espace. Seul l'accès est retiré. » |
| Ne pas savoir combien de fois le lien sert | Thomas | Le formulaire affiche « illimité » par défaut |

**Opportunités** : copier en un clic, avec un retour discret ; réinviter depuis la fiche d'un membre retiré ;
réunir membres, invitations et membres retirés dans un seul panneau.

## Stories de UC-11

```mermaid
flowchart TD
    MJ[MJ dans les paramètres de campagne] --> A{Action}
    A -->|Créer un lien| B[Créer un lien d'espace<br/>US-11-01]
    A -.->|Inviter pour une séance| E[Vue session<br/>lien de session, US-09-01]
    B --> G{Le joueur ouvre le lien}
    G -->|Avec un compte| P{Moins de 6 joueurs ?}
    P -->|Oui| H[Membre ACTIVE]
    P -->|Non| R[Refus sobre<br/>le MJ voit la limite]
    G -->|Sans compte| I[Compte créé, UC-10]
    I --> P
    G -->|Lien expiré ou épuisé| J[Invitation EXPIRED<br/>en créer une autre]
    A -->|Suivre les accès| S[Gestion des membres]
    S -->|Révoquer une invitation| L[REVOKED<br/>US-11-02]
    S -->|Retirer un membre| M[REMOVED, données gardées<br/>US-11-03]
    S -->|Associer un personnage| K[Membre et personnage<br/>US-11-04]
```

```mermaid
flowchart LR
    US1101["US-11-01<br/>Créer un lien"]
    US1102["US-11-02<br/>Révoquer un lien"]
    US1103["US-11-03<br/>Retirer un membre"]
    US1104["US-11-04<br/>Associer un personnage"]
    UC09["UC-09<br/>Accès du joueur"]
    UC12["UC-12<br/>Vue du joueur"]
    US1101 --> US1102
    US1101 --> US1103
    US1101 --> US1104
    US1101 --> UC09
    US1101 --> UC12
    US1104 --> UC12
```

Ordre conseillé : US-11-01, US-11-02, US-11-03, US-11-04.

## Après le MVP

| Sujet | Ce qui est prévu |
|---|---|
| US-02-02, one-shot express (A1) | « En tant que MJ, je veux lancer un one-shot avec un titre seul, afin de ne pas perdre de temps en configuration avant une partie. » Depuis le tableau de bord, un titre suffit (RB-02-07) et le MJ arrive dans l'éditeur en moins de 30 secondes. Attend UC-13 |
| US-02-04, one-shot depuis un scénario (A1) | « En tant que MJ, je veux lancer un one-shot depuis un scénario de ma bibliothèque, afin de démarrer sans ressaisir le titre ni chercher l'espace. » Le nom est repris du scénario et reste modifiable (RB-02-15), le MJ arrive dans la vue session sans étape (RB-02-16), et la limite s'applique (RB-02-17) |
| Offre Pro | Un compte Pro n'est jamais bloqué par la limite d'espaces (RB-02-14, CR-UC02-12) |
| Transfert de propriété | Donner son espace à un autre membre, par exemple avant de supprimer son compte |
| Rôle `GM` | Un co-MJ pourra inviter et retirer des joueurs ([UC-F08](../../../conception/vision/exclusions.md#uc-f08--rôle-gm-co-mj)) |
| Lien d'invité par personnage | Un lien propre à un personnage, pour qu'un joueur sans compte retrouve sa fiche d'une séance à l'autre sans que le MJ la lui associe de nouveau |
| Invitation par e-mail | Le MJ envoie lui-même son lien au MVP |
| Notification et journal | Savoir quand un lien sert, et qui a rejoint quand ([matrice](../../../conception/vision/matrice-de-priorites.md#notification-au-mj-à-lutilisation-dune-invitation-uc-11)) |
| Notes du joueur | Au MVP, un joueur n'écrit rien. Ce qui est fixé est dans [sessions](../sessions/besoin.md#après-le-mvp). Retirer un membre ou le dissocier de son personnage gardera ses notes, qu'il sera seul à pouvoir lire |

### UC-15 — Geler les espaces au retour en gratuit

**But** : savoir ce que deviennent les espaces en trop quand un compte Pro repasse en gratuit, et quand il
revient à Pro.

**Acteur** : le système. Le changement d'offre vient de la facturation ; le MJ le subit et en est prévenu.

**Préconditions** : un compte en ligne. Pour geler, il a plus d'espaces partagés actifs que la limite. Pour
dégeler, il a au moins un espace gelé.

**Gel** : le système compte les espaces partagés actifs du compte, puis gèle ceux qui dépassent, du plus
récent au plus ancien, jusqu'à revenir à la limite.

**Dégel** : au retour en Pro, il dégèle les espaces dans la limite de la nouvelle offre. Pro étant illimité,
tous le sont.

| Règle | Énoncé | Cas de recette |
|---|---|---|
| RB-15-01 | Les espaces partagés en trop sont gelés, les plus récents d'abord, jusqu'à revenir à la limite | CR-UC15-01 |
| RB-15-02 | L'espace personnel n'est jamais compté ni gelé | CR-UC15-02 |
| RB-15-03 | Un espace gelé se lit sans se modifier. Rien n'y est supprimé | CR-UC15-03 |
| RB-15-04 | Une offre supérieure dégèle les espaces, dans la limite de cette offre | CR-UC15-04 |
| RB-15-05 | Geler puis dégeler ne perd rien | CR-UC15-05 |
| RB-15-06 | Le propriétaire est prévenu à chaque gel et à chaque dégel | CR-UC15-06 |

```mermaid
sequenceDiagram
    participant F as Facturation
    participant C as Comptes
    participant S as Feature spaces
    participant MJ

    F->>C: Abonnement terminé ou repris
    C->>C: Changer l'offre du compte et valider
    C--)S: AccountTierChanged (compte, ancienne offre, nouvelle offre)
    S->>S: Compter les espaces partagés actifs, sans l'espace personnel
    alt Retour en gratuit, au-delà de la limite
        loop Espaces en trop, du plus récent au plus ancien
            S->>S: Freeze(), l'espace passe FROZEN
        end
        S--)MJ: Prévenir du gel (SpaceFrozen)
    else Passage à une offre supérieure
        loop Espaces FROZEN, dans la limite de la nouvelle offre
            S->>S: Unfreeze(), l'espace repasse ACTIVE
        end
        S--)MJ: Prévenir du dégel (SpaceUnfrozen)
    end
    Note over C,S: Un passage régulier compare offres et espaces,<br/>car l'événement peut se perdre
```

À décider : l'ordre de dégel si une offre intermédiaire, avec une limite, apparaît un jour.

## Questions pour les entretiens

- Les MJ séparent-ils vraiment « campagne » et « one-shot » ? Faut-il les séparer au tableau de bord ?
- Sonia crée-t-elle un espace par one-shot, ou pense-t-elle en scénarios ?
- Archiver un one-shot automatiquement aiderait-il, ou ferait-il perdre le contrôle ?
- L'espace personnel paraît-il naturel au tableau de bord ?
- L'invitation par e-mail apporterait-elle plus qu'un lien collé dans un message ?
- Faut-il montrer qu'un lien a été ouvert sans que le joueur ait rejoint ?
- Le retrait d'un joueur doit-il être visible des autres ?
