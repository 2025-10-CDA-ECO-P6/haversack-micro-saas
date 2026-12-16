---
type: feature
title: Sessions
description: Comment un MJ conduira une séance de jeu, et ce que ses joueurs en verront.
---

# Sessions

**Rien de ce que décrit cette page n'est codé.** Ni l'agrégat `Session`, ni un endpoint, ni un écran
n'existent. La page dit ce que la feature devra faire, et où le lire en détail.

## What you get

Le MJ lance une séance dans une campagne ou un one-shot. Il retrouve ses dossiers, ses documents épinglés,
ses notes et la recherche sur un seul écran. Il crée un élément avec un simple titre et partage un document
sans quitter la partie. Ses joueurs suivent la séance depuis leur propre vue, avec un compte ou par un lien.

| Qui | Peut |
|---|---|
| MJ (`OWNER` au MVP) | lancer, conduire, terminer et archiver une session, configurer sa vue |
| Joueur membre | lire la vue joueur et l'historique des sessions |
| Invité | lire la vue joueur de sa session, rien d'autre |

Cinq cas d'utilisation : UC-06, la vue session ; UC-07, la création à la volée ; UC-08, le partage ; UC-09,
l'entrée du joueur par un lien ; UC-12, ce que le joueur consulte ensuite.

| Page | Question |
|---|---|
| [Besoin](sessions/besoin.md) | Que veulent le MJ et le joueur, pas à pas ? |
| [Règles](sessions/regles.md) | Qu'est-ce qui est permis, refusé, garanti ? |
| [Acceptation](sessions/acceptation.md) | Comment vérifie-t-on que c'est fait ? |
| [Domaine](sessions/domaine.md) | Quels objets, quels états, quels échanges avec les autres features ? |
| [Écrans](sessions/ecrans.md) | Que montre chaque écran, et pourquoi ainsi ? |

## How it works

La feature aura la forme riche, avec un agrégat : une session a des états, et des règles qui les protègent
([choisir une forme](../architecture/feature-shapes.md#the-question)).

- Une session passe de `LIVE` à `CLOSED`, puis à `ARCHIVED`, sans retour. Un espace en a une seule en
  cours.
- La session ne possède aucun contenu. Elle garde des identifiants de documents, que la feature library
  possède. Elle garde aussi la liste des dossiers que le MJ met en avant.
- Elle demande à la feature spaces qui est l'appelant dans l'espace, par `ISpaceAccess`
  ([accès aux espaces](../architecture/acces-aux-espaces.md)).
- Pendant la séance, un canal prévient les joueurs et le MJ que leur vue a changé. L'application la relit alors
  par l'API ([temps réel](../architecture/temps-reel.md)). Le code de ce canal est dans la feature.

Trois sujets voisins vivent ailleurs :

| Sujet | Feature |
|---|---|
| Documents, visibilité, partage | library, dans [ses règles](library/regles.md) |
| Liens, accès invités, membres, limite de joueurs | spaces, dans [ses règles](spaces/regles.md) |
| Recherche par titre | search |

## Use it

Aucune route n'existe. Elles suivront [le contrat de l'API](../architecture/http-api.md) et porteront
l'espace, comme le demande [l'accès aux espaces](../architecture/acces-aux-espaces.md).

Sans compte, la vue session marche aussi, dans le navigateur. Elle n'appelle alors aucune route, et n'a ni
partage, ni lien, ni vue joueur.

## Configure

À prévoir : le délai de la fin automatique, 24 heures sans action du MJ par défaut ([R-SES-32](sessions/regles.md)),
et [les réglages du canal en direct](../architecture/temps-reel.md#les-réglages). Les durées et les limites qui
touchent les joueurs, comme les 24 heures de grâce ou les six joueurs de l'offre gratuite, sont tenues par la feature
spaces.

## Tests

Aucun test n'existe. Les scénarios à couvrir sont dans [l'acceptation](sessions/acceptation.md). Ceux du
canal sont dans [le temps réel](../architecture/temps-reel.md#les-cas-à-tester).

## Decisions

Les choix d'écran AR-06, AR-12 et AR-18 sont dans [les écrans](sessions/ecrans.md). La feature s'appuie sur
trois décisions du projet :

- [le domaine séparé des lignes](../decisions/0001-the-domain-is-not-mapped-by-ef.md) ;
- [les événements après le commit](../decisions/0002-events-after-commit-without-an-outbox.md) ;
- [l'appartenance dans la requête](../decisions/0004-ownership-is-in-the-query.md).
