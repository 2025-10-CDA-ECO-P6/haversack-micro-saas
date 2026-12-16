---
type: feature
title: "Sessions : domaine"
description: Les objets de la feature sessions, leurs états, leurs échanges avec les autres features et leurs données.
---

# Sessions : domaine

**Rien n'est codé.** Les noms de types, de ports et de tables sont des propositions, à fixer avec le code.
Les règles citées sont dans [les règles](regles.md).

## Les objets

```mermaid
classDiagram
    class Session {
        +identifiant id
        +identifiant spaceId
        +texte title
        +SessionStatus status
        +identifiant scenarioId
        +identifiant[] pinnedDocumentIds
        +SessionNote[] sessionNotes
        +texte summary
        +horodatage startedAt
        +horodatage closedAt
        +horodatage lastGameMasterActionAt
        +booléen closedAutomatically
        +Start(spaceId, title, scenarioId)$
        +Import(spaceId, session)$
        +Rename(title)
        +Close()
        +Archive()
        +PinDocument(documentId)
        +UnpinDocument(documentId)
        +AttachNote(documentId)
        +UpdateSummary(text)
        +ForgetDocument(documentId)
    }
    class SessionViewConfig {
        +identifiant id
        +identifiant spaceId
        +SessionViewFolder[] focusedFolders
        +Create(spaceId, folderIds)$
        +AddFolder(folderId, position)
        +RemoveFolder(folderId)
        +ReorderFolders(folderIds)
    }
    class SessionViewFolder {
        <<valueObject>>
        +identifiant folderId
        +entier position
    }
    class SessionNote {
        <<valueObject>>
        +identifiant documentId
        +horodatage localCreatedAt
    }
    class SessionStatus {
        <<enumeration>>
        LIVE
        CLOSED
        ARCHIVED
    }
    Session --> SessionStatus
    Session "1" *-- "0..*" SessionNote : sessionNotes
    SessionViewConfig "1" *-- "0..*" SessionViewFolder : focusedFolders
```

**`Session`** est l'agrégat d'une séance. L'espace, le scénario et les documents n'y figurent que par leur
identifiant.

| Méthode | Permise en | Fait |
|---|---|---|
| `Start` | — | Crée la session en `LIVE` (RB-06-01, RB-06-02) |
| `Import` | — | Recrée une session `CLOSED` ou `ARCHIVED` venue du mode local, avec ses dates, si elles sont cohérentes (R-LOC-21), et la date locale de ses notes (R-LOC-40) |
| `Close` | `LIVE` | La termine (RB-06-18), à la demande du MJ ou 24 heures après sa dernière action (R-SES-32) |
| `Rename` | `LIVE`, `CLOSED` | Corrige le titre (R-SES-33) |
| `Archive` | `CLOSED` | La fige (RB-06-20) |
| `PinDocument`, `UnpinDocument` | `LIVE`, `CLOSED` | Change les épinglés (R-SES-12). Épingler une note de la session est refusé (RB-06-17) |
| `AttachNote` | `LIVE`, `CLOSED` | Rattache une note de session (R-SES-16) |
| `UpdateSummary` | `CLOSED` | Écrit le résumé (R-SES-04) |
| `RecordGameMasterAction` | `LIVE` | Note la date d'une action du MJ faite par la bibliothèque : une note de la session écrite ou modifiée, un partage ou son retrait (R-SES-32) |
| `ForgetDocument` | tous | Retire les références d'un document effacé (R-SES-29). Le système l'appelle, jamais le MJ |

`LastGameMasterActionAt` est posée par `Start`, puis par `Rename`, `PinDocument`, `UnpinDocument`, `AttachNote` et
`RecordGameMasterAction`. `ForgetDocument` ne la change pas : ce n'est pas un geste du MJ.

**`SessionViewConfig`** est l'agrégat de la vue : une liste ordonnée de dossiers, une par espace partagé.
Colonnes, onglets ou accordéon sont l'affaire de l'écran.

Deux règles dépassent un agrégat. « Une seule session `LIVE` par espace » (R-SES-02) est vérifiée par le use
case et garantie par un index unique, pour deux lancements simultanés. « Le dossier est du même espace »
(R-SES-08) demande la feature bibliothèque.

**La note de session** n'est pas un objet d'ici. C'est un document de type `LIVE_NOTE`, que la feature
bibliothèque possède ; la session garde son identifiant et, si elle vient du mode local, sa date locale
(R-LOC-40).

## Les états d'une session

```mermaid
stateDiagram-v2
    [*] --> LIVE : Start
    LIVE --> CLOSED : Close, par le MJ ou après 24 heures sans action
    CLOSED --> ARCHIVED : Archive, par le MJ
    ARCHIVED --> [*]
    note right of LIVE
        Notes, épinglés, création à la volée
        Partage avec épinglage automatique
        Vue joueur en direct
        Une coupure ne change pas l'état
    end note
    note right of CLOSED
        Notes, épinglés, création à la volée
        Résumé
        Partage sans épinglage automatique
    end note
    note right of ARCHIVED
        Lecture seule, notes comprises
    end note
```

La fin automatique est un passage régulier, sous un [bail](../taches-de-fond.md#baux). Il lit les sessions `LIVE`
par la date de la dernière action du MJ (`LastGameMasterActionAt`), appelle `Close`, et les mêmes événements
partent. Le délai est un réglage. `ClosedAutomatically` garde que la fin n'est pas du MJ : la vue le dit tant que la
session est `CLOSED`, sans rien retenir de plus. En mode local, l'app fait de même à son ouverture, et note comme
date de fin la dernière action plus 24 heures (R-SES-32).

Aucun retour n'est possible. « Rouvrir » une session terminée veut dire la compléter, pas la relancer.

## Les échanges

Une feature en atteint une autre par ses ports ou ses événements, et le port appartient à la feature qui possède la
donnée ([features et ports](../../architecture/modules-et-frontieres.md#les-features-se-rencontrent-par-des-ports-et-des-événements)).

### Ports demandés

| À la feature | Pour |
|---|---|
| espaces | Savoir ce que l'appelant peut faire dans l'espace, par `ISpaceAccess` ; connaître le nom des joueurs qui ont accès à la session |
| bibliothèque | Lire les documents visibles d'un dossier, d'une liste ou de tout l'espace, fiches associées comprises ; vérifier un dossier, un scénario ou un document ; créer un document ; le partager |

La création à la volée et le partage passent par un
[port d'écriture](../../guides/appeler-une-autre-feature.md#un-port-décriture) : le document et son épinglage sont
enregistrés ensemble, ou pas du tout. Un document créé ne peut donc pas manquer à la session.

### Ports offerts

| Réponse | À qui | Pour |
|---|---|---|
| Cet espace a-t-il une session `LIVE` ? | espaces | Refuser l'archivage et la suppression de l'espace (R-SES-06, R-SPA-40) |
| Parmi ces espaces, lesquels ont une session `LIVE`, et laquelle ? | espaces | Montrer la session en cours et la reprendre, au tableau de bord et dans la vue campagne |
| Quelles sont les sessions terminées ou archivées de cet espace, avec titre, dates et état ? | espaces | Montrer au MJ les sessions passées dans la vue campagne |
| Cette session existe-t-elle dans cet espace, dans quel état, et terminée quand ? | espaces | Créer un lien de session, et rattraper une échéance (R-SES-26) |
| Quels documents sont liés à la session ? | recherche | Les classer en premier pour le MJ, jamais pour un joueur (RB-14-08) |
| Cette note est-elle figée ? | bibliothèque | Refuser de changer le titre, le texte, le type, les tags, les liens ou le partage d'une note d'une session `ARCHIVED`, ou de la mettre en corbeille. La changer de dossier reste permis. La restaurer depuis la corbeille reste permis (R-SES-35) |
| Lire toutes les sessions d'un espace et la configuration de sa vue | espaces | Exporter l'espace |
| Importer les sessions terminées d'un espace local, avec leurs notes et leurs épinglés | espaces | Le même commit que l'espace et ses documents ([migration](../mode-local/domaine.md#import-dun-espace)) |
| Effacer le contenu d'un espace, par le port commun à toutes les features | espaces | Vider la corbeille dans une seule transaction (R-SES-28) |

### Le canal en direct

Le canal fait partie de cette feature ([temps réel](../../architecture/temps-reel.md#où-vit-le-code)). Il n'écoute
aucune autre feature : les événements d'espaces et de bibliothèque arrivent à sessions, qui le prévient.

### Événements émis

| Événement | Levé par | Qui réagit |
|---|---|---|
| `SessionStarted` | `Start` | Personne au MVP : le canal n'existe pas hors d'une session `LIVE`. Un membre qui regarde la vue joueur voit la session à sa relecture suivante |
| `SessionClosed` | `Close` | espaces fixe l'échéance des accès invités ; le canal temps réel prévient les joueurs et se ferme |
| `SessionArchived` | `Archive` | Personne |
| `DocumentPinned`, `DocumentUnpinned` | `PinDocument`, `UnpinDocument` | Personne : les joueurs ne savent pas ce qui est épinglé (R-SES-21) |

Un événement sans consommateur figure dans
[la liste que tient un test](../../guides/appeler-une-autre-feature.md#le-laisser-non-consommé).

`Rename` n'émet rien : le nouveau titre apparaît à la relecture suivante de la vue joueur.

### Événements reçus

| Fait, et feature | Réaction |
|---|---|
| Dossiers de départ créés, bibliothèque | Créer la configuration de la vue |
| Dossier supprimé, bibliothèque | Retirer son panneau (R-SES-11) |
| Visibilité d'un document changée, bibliothèque | Si l'espace a une session `LIVE` : prévenir les joueurs connectés, et compter une action du MJ (R-SES-32) |
| Note de session écrite ou modifiée (`LiveNoteChanged`), bibliothèque | Si sa session est `LIVE`, compter une action du MJ (R-SES-32) |
| Document mis en corbeille ou restauré, bibliothèque | Prévenir les joueurs connectés. Aucune référence ne change (R-SES-15) |
| Document effacé, bibliothèque | Retirer ses références (R-SES-29) |
| Document partagé modifié, fiche associée comprise, bibliothèque | Prévenir les joueurs qui le lisent |
| Personnage associé ou dissocié, espaces | Prévenir le joueur concerné |
| Nouvel invité, espaces | Prévenir le MJ, dont la vue montre les joueurs |
| Accès invité révoqué ou expiré, membre retiré, espaces | Fermer ses connexions |
| Espace mis en corbeille, espaces | Fermer toutes ses connexions |

L'archivage et le désarchivage d'un espace n'entraînent rien ici (R-SES-05).

### Un événement perdu

Un événement part après l'enregistrement, au plus une fois
([décision 0002](../../decisions/0002-les-evenements-apres-le-commit-sans-outbox.md)). Chaque réaction qui compte
a donc son rattrapage :

| Perte | Rattrapage |
|---|---|
| Configuration jamais créée | Elle l'est à la première ouverture de la vue (RB-06-07) |
| Dossier ou document disparu | La bibliothèque ne le rend plus, donc l'écran l'ignore ; un passage régulier lui demande lesquels existent encore et retire les autres |
| Échéance des accès invités | Un passage régulier d'espaces relit la date de fin de la session |
| Action du MJ faite par la bibliothèque | Aucun : la perte ne se voit que si le MJ ne fait rien d'autre pendant 24 heures. La session se termine alors plus tôt, sans rien perdre |
| Signal aux joueurs ou au MJ | Leur application relit la vue ([temps réel](../../architecture/temps-reel.md#les-messages-perdus)) |

## Les flux

Les refus communs, `401`, `404` et `403`, suivent
[l'accès aux espaces](../../architecture/acces-aux-espaces.md#404-ou-403) et ne sont pas redessinés.

### Créer la configuration de la vue

```mermaid
sequenceDiagram
    participant SP as espaces
    participant LI as bibliothèque
    participant SE as sessions
    actor MJ

    SP->>LI: Événement : espace créé
    alt Espace partagé
        LI->>LI: Créer les quatre dossiers de départ et Non classés
        LI->>SE: Événement : dossiers de départ créés
        SE->>SE: Créer la configuration avec les quatre dossiers
        Note over SE: Non classés n'y figure jamais
    else Espace personnel
        Note over SE: Ni configuration, ni session
    end
    opt Événement perdu
        MJ->>SE: Ouvrir la vue session
        SE->>LI: Dossiers de départ de l'espace ?
        LI-->>SE: Dossiers
        SE->>SE: Créer la configuration manquante
    end
```

La configuration vient après les dossiers, car elle les référence.

### Configurer les panneaux

```mermaid
sequenceDiagram
    actor MJ
    participant SE as sessions
    participant LI as bibliothèque

    MJ->>SE: Ajouter un dossier
    SE->>LI: Ce dossier est-il dans l'espace ?
    alt Dossier absent, ou Non classés
        SE-->>MJ: Refus
    else Dossier valide
        SE->>SE: AddFolder, puis enregistrer
        SE-->>MJ: Panneau ajouté
    end
    MJ->>SE: Retirer ou réordonner
    SE->>SE: RemoveFolder ou ReorderFolders, puis enregistrer
    SE-->>MJ: Panneaux à jour
```

### Lancer une session

```mermaid
sequenceDiagram
    actor MJ
    participant SE as sessions
    participant LI as bibliothèque

    MJ->>SE: Lancer (titre, scénario facultatif)
    break Une session LIVE existe déjà
        SE-->>MJ: 409, terminer ou reprendre l'autre
    end
    opt Scénario choisi
        SE->>LI: Ce scénario est-il dans l'espace ?
        LI-->>SE: Oui
    end
    SE->>SE: Start, puis enregistrer
    SE-->>MJ: Session LIVE
    MJ->>SE: Lire la vue session
    SE->>LI: Documents des dossiers configurés
    LI-->>SE: Documents en résumé
    SE-->>MJ: Vue avec ses panneaux
```

### Épingler un document

```mermaid
sequenceDiagram
    actor MJ
    participant SE as sessions
    participant LI as bibliothèque

    MJ->>SE: Épingler un document
    SE->>LI: Ce document est-il lisible dans l'espace, et de quel type ?
    LI-->>SE: Oui, et son type
    break Note de session
        SE-->>MJ: Refus, une note de session ne s'épingle pas
    end
    SE->>SE: PinDocument, puis enregistrer
    SE-->>MJ: Document dans les épinglés
    Note over SE,LI: La visibilité ne change pas
```

### Partager depuis la vue session

```mermaid
sequenceDiagram
    actor MJ
    participant SE as sessions
    participant LI as bibliothèque
    participant C as Canal temps réel
    actor J as Joueurs

    MJ->>SE: Partager un document
    SE->>LI: Partager, par le port d'écriture
    LI-->>SE: Visible par les joueurs
    alt Session LIVE et document durable
        SE->>SE: PinDocument
    else Session CLOSED, ou note de session
        Note over SE: Pas d'épinglage
    end
    SE->>SE: Enregistrer le tout
    SE-->>MJ: Partagé
    opt Session LIVE
        LI->>SE: Événement : visibilité changée
        SE->>C: Vue à relire
        C-->>J: Signal : la vue a changé
        J->>SE: Relire la vue joueur
    end
```

Le partage dure, l'épinglage ne vaut que pour cette session.

### Créer à la volée

Ce flux couvre aussi la note écrite dans la zone de notes. L'application lui donne alors un titre tiré de la date
(R-LIB-07) : le serveur ne reçoit jamais de titre vide.

```mermaid
sequenceDiagram
    actor MJ
    participant SE as sessions
    participant LI as bibliothèque

    MJ->>SE: Créer (titre, type ou note de session, texte facultatif)
    break Session ARCHIVED, ou titre vide
        SE-->>MJ: Refus
    end
    SE->>LI: Créer le document, privé MJ
    LI->>LI: Choisir le dossier
    LI-->>SE: Identifiant du document
    alt Note de session
        SE->>SE: AttachNote
        Note over SE: Jamais épinglée
    else Document durable, session LIVE
        SE->>SE: PinDocument
    else Document durable, session CLOSED
        Note over SE: Le MJ épingle à la main s'il le veut
    end
    SE->>SE: Enregistrer le tout
    SE-->>MJ: Élément créé
    opt Le MJ rend la note visible
        MJ->>SE: Partager la note
        SE->>LI: Partager, par le port d'écriture
    end
```

### Terminer une session

```mermaid
sequenceDiagram
    actor MJ
    participant SE as sessions
    participant SP as espaces
    participant C as Canal temps réel

    MJ->>SE: Terminer
    SE->>SE: Close, puis enregistrer
    SE-->>MJ: Session CLOSED, résumé ouvert
    SE->>SP: Événement : session terminée
    SP->>SP: Échéance des accès invités : fin + 24 h
    SE->>C: Événement : session terminée
    C-->>C: Signal de fin, puis fermeture
```

Les accès convertis en compte gardent la même échéance.

### Entrer et lire la vue joueur

```mermaid
sequenceDiagram
    actor J as Joueur
    participant SP as espaces
    participant SE as sessions
    participant LI as bibliothèque

    J->>SP: Ouvrir un lien de session
    break Lien mal formé, ou espace en corbeille
        SP-->>J: Ce lien n'est pas utilisable
    end
    alt Accès encore valide, membre ou invité
        SP->>SP: Garder cet accès, quel que soit l'état du lien
    else Aucun accès
        break Lien expiré, épuisé ou révoqué, ou autre cause de refus
            SP-->>J: Ce lien n'est pas utilisable
        end
        opt Sans compte connecté
            SP-->>J: Nom de l'espace, nom du MJ, information RGPD
            alt Il donne son nom
                J->>SP: Nom d'affichage et attestation des 16 ans
            else Il se connecte, ou crée un compte
                J->>SP: Retour au lien, avec son compte
            end
        end
        break Déjà six joueurs, offre gratuite du MJ
            SP-->>J: Ce lien n'est pas utilisable
        end
        SP->>SP: Créer un accès invité personnel, relié au compte s'il y en a un
    end
    SP-->>J: Entrée dans la session
    J->>SE: Lire la vue joueur
    SE->>SP: Quel accès ?
    SP-->>SE: Rôle ou session, personnages associés
    SE->>LI: Documents visibles pour cet accès
    LI-->>SE: Documents partagés et fiches associées
    SE-->>J: Vue joueur
```

Après une connexion ou une inscription, l'entrée reprend au début (R-SPA-50) : la personne est peut-être déjà membre.
Aucune demande ne part au MJ (R-SPA-53).
L'entrée appartient à la feature espaces ; son détail est dans [son domaine](../espaces/domaine.md).

## Les données

Un schéma propre à la feature, sans clé étrangère vers une autre, ni vers le compte
([un schéma par feature](../../architecture/modele-de-persistance.md#une-seule-base-un-schéma-par-feature)).

```mermaid
erDiagram
    Sessions ||--o{ SessionPinnedDocuments : "épingle"
    Sessions ||--o{ SessionLiveNotes : "rattache"
    SessionViewConfigs ||--o{ SessionViewFolders : "met en avant"

    Sessions {
        uuid Id PK
        uuid SpaceId "espace, feature espaces"
        varchar Title
        varchar Status
        uuid ScenarioId "document, feature bibliothèque"
        text Summary
        timestamptz StartedAt
        timestamptz ClosedAt
        timestamptz LastGameMasterActionAt
        bool ClosedAutomatically
        timestamptz CreatedAt
        uuid CreatedBy "compte"
        timestamptz LastModifiedAt
        uuid LastModifiedBy "compte"
    }
    SessionPinnedDocuments {
        uuid SessionId PK, FK
        uuid DocumentId PK "document, feature bibliothèque"
    }
    SessionLiveNotes {
        uuid SessionId PK, FK
        uuid DocumentId PK "document, feature bibliothèque"
        timestamptz LocalCreatedAt "vide hors import"
    }
    SessionViewConfigs {
        uuid Id PK
        uuid SpaceId UK "espace, feature espaces"
        timestamptz CreatedAt
        uuid CreatedBy "compte"
        timestamptz LastModifiedAt
        uuid LastModifiedBy "compte"
    }
    SessionViewFolders {
        uuid SessionViewConfigId PK, FK
        uuid FolderId PK "dossier, feature bibliothèque"
        int Order
    }
```

| Table | À savoir |
|---|---|
| `Sessions` | Titre de 300 caractères au plus. `ScenarioId`, `Summary` et `ClosedAt` peuvent être vides. `SpaceId` est unique parmi les lignes `LIVE` (R-SES-02). `LastGameMasterActionAt` est la date de la dernière action du MJ, d'où part la fin automatique. `ClosedAutomatically` permet de dire au MJ que la session s'est terminée d'elle-même (R-SES-32) |
| `SessionPinnedDocuments` | Un document y figure une fois par session (R-SES-13). Index sur `DocumentId`, pour oublier un document effacé |
| `SessionLiveNotes` | Même forme. Le contenu et la visibilité de la note sont dans bibliothèque. `LocalCreatedAt` est la date d'une note venue du mode local ; elle ne sert qu'à l'ordre des notes (R-LOC-40). Sans elle, la date de création du document donne l'ordre |
| `SessionViewConfigs` | Une ligne par espace partagé (R-SES-07) |
| `SessionViewFolders` | `Order` donne l'ordre des panneaux |

Effacer une session ou une configuration efface ses lignes dépendantes. Le résumé est le seul texte libre de
la feature, avec le titre.
