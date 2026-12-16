---
type: feature
title: Bibliothèque
description: Ce que fera la feature bibliothèque, qui range et protège tous les documents d'un espace, et où lire chaque détail.
---

# Bibliothèque

**Rien de ce que décrit cette page n'est codé.** La feature bibliothèque gardera le contenu durable d'un espace :
documents, dossiers, types et liens. Cette page et son dossier fixent ce que le code devra faire.

## Ce que cela apporte

Le MJ crée un document avec un simple titre, le remplit de blocs libres, le range dans un dossier, le relie
à d'autres et choisit si les joueurs le voient. Il peut structurer un scénario en scènes, ou l'écrire d'un
seul tenant. Un document supprimé reste 30 jours dans la corbeille. Un joueur, membre ou invité, lit ce qui
lui est visible et n'écrit rien au MVP.

| Question | Page |
|---|---|
| Que veut faire le MJ, et dans quel ordre ? | [Besoin](bibliotheque/besoin.md) : UC-03, UC-04, UC-05, et UC-13 après le MVP |
| Qu'est-ce qui est permis ou refusé ? | [Règles](bibliotheque/regles.md) |
| Comment vérifier que c'est fait ? | [Acceptation](bibliotheque/acceptation.md) |
| Quels objets, états, événements et tables ? | [Domaine](bibliotheque/domaine.md) |
| Que voit le MJ ? | [Écrans](bibliotheque/ecrans.md) |

La feature ne gère ni les droits sur l'espace ([espaces](espaces/domaine.md)), ni le déroulement d'une séance
(la feature sessions), ni la recherche (la feature recherche).

## Fonctionnement

**Tout est document.** Un scénario, une scène, un PNJ, un lieu ou une note sont le même objet : un titre, des
blocs libres et des liens ordonnés vers d'autres documents. Le type est facultatif et n'impose rien au
contenu. Scénario, scènes, PNJ : cette hiérarchie est un usage parmi d'autres, jamais une obligation.

La feature aura la [forme riche](../architecture/formes-d-une-feature.md#la-forme-riche) : la visibilité, la
corbeille et les dossiers ont des règles qui protègent un état. Deux agrégats, `Document` et `Folder`, les
portent.

Chaque use case demande d'abord à la feature espaces ce que l'appelant peut faire dans l'espace, puis met
l'espace et la visibilité dans sa propre requête. C'est la règle de
[l'accès aux espaces](../architecture/acces-aux-espaces.md).

## Utilisation

Aucune route n'existe encore. La génération de la feature les écrira, et
[la référence de l'API](../reference/api.md) les listera. La route d'un document ou d'un dossier portera son
espace. Les réponses seront celles de
[l'accès aux espaces](../architecture/acces-aux-espaces.md#404-ou-403) : `404` pour ce que l'appelant ne voit
pas, `403` pour une action interdite sur ce qu'il voit, `409` pour une écriture dans un espace archivé.

## Réglages

Rien n'est configurable aujourd'hui. Un réglage est prévu : la durée de la corbeille, 30 jours.

## Tests

Aucun test n'existe. Les [scénarios d'acceptation](bibliotheque/acceptation.md) deviendront des tests, et chaque
cas d'accès direct par identifiant un test d'intégration.

## Décisions

- [Le domaine n'est pas mappé par EF](../decisions/0001-le-domaine-n-est-pas-mappe-par-ef.md) : les agrégats
  sont séparés des lignes.
- [Événements après le commit, sans outbox](../decisions/0002-les-evenements-apres-le-commit-sans-outbox.md) : un
  passage régulier rattrape ce qu'un événement perdu n'a pas fait.
- [La propriété est dans la requête](../decisions/0004-la-propriete-est-dans-la-requete.md), étendue ici à l'espace
  et à la visibilité.
