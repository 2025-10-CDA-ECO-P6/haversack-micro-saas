---
type: feature
title: "Recherche : domaine"
description: Comment la recherche interroge les autres features, dans quel ordre elle rend ses résultats, et ce que la base doit offrir.
---

# Recherche : domaine

Rien n'est codé. Les noms de types ci-dessous sont des esquisses, à fixer avec le code.

## Ce que la feature possède

Aucun agrégat, aucune table, aucun événement. Un résultat est une vue d'un document, qui appartient à
[bibliothèque](../bibliotheque/domaine.md) :

| Donnée | Sens |
|---|---|
| Identifiant, espace | Ce qui permet d'ouvrir le document |
| Titre | Ce qui a été comparé |
| Type | Ce qui le groupe, ou rien |
| Visibilité | Montrée au MJ seulement |
| Lié à la session | Vrai s'il vient en tête. Donné au MJ seulement (RB-14-08) |
| Date de modification | Aide à reconnaître le bon document |

## Ports demandés

La recherche n'offre aucun port et ne reçoit aucun événement. Elle lit trois features par leurs ports
([guide](../../guides/appeler-une-autre-feature.md#un-port-de-lecture)).

| Feature | Ce que le port rend | Remarque |
|---|---|---|
| [espaces](../espaces/domaine.md) | Le droit de l'appelant dans l'espace | `ISpaceAccess`, décrit dans [l'accès aux espaces](../../architecture/acces-aux-espaces.md#le-port-ispaceaccess) |
| [sessions](../sessions/domaine.md) | Les identifiants liés à une session : épinglés, notes, scénario | Seulement quand le MJ désigne une session. Si elle n'est pas de cet espace, la recherche répond `404` |
| [bibliothèque](../bibliotheque/domaine.md) | Une page de titres visibles, et son total | Reçoit le droit, le texte, le type et les identifiants à mettre en tête |

- **Une session désignée par un joueur** n'appelle jamais ce port. Pour un invité, la recherche la compare à celle que
  rend `ISpaceAccess`, et répond `404` si ce n'est pas la sienne. Pour un joueur membre, elle est ignorée : il reçoit
  la même réponse que sans session (RB-14-08).
- **La visibilité se décide dans la bibliothèque**, dans la requête elle-même. La recherche ne retire jamais un
  résultat après coup : le total serait faux (R-SEA-07).
- **Les identifiants venus de sessions ne donnent aucun droit.** Ils servent à trier (R-SEA-10,
  RB-14-09).
- **Les documents reliés au scénario** sont retrouvés par la bibliothèque, qui possède les liens.
- **Pas de jointure entre sessions et bibliothèque** : les identifiants passent en paramètre.

## Ordre et pages

1. Pour le MJ, les documents liés à la session, si la recherche en vient.
2. Puis le type, dans l'ordre des types fournis, « Sans type » à la fin.
3. Puis le titre, et l'identifiant pour départager.

La pagination est par numéro de page. Le mode curseur du template n'accepte qu'un critère de tri, qui ne
peut pas être vide : il ne convient ni au groupement, ni à un type absent
([pagination](../../architecture/api-http.md#pagination-par-curseur)).

## Ce que la base doit offrir

- Un index sur le titre simplifié qui serve une recherche au milieu du mot. Sous PostgreSQL, c'est un index GIN à
  trigrammes, qui demande l'extension `pg_trgm`. Il appartient à la bibliothèque, avec la table.
- Une comparaison sans casse ni accents, hors de l'alphabet anglais aussi (R-SEA-02). La bibliothèque garde pour cela
  une colonne `SearchTitle` : le titre en minuscules, accents retirés, « œ » écrit « oe ». Le texte cherché
  passe par la même fonction. Le navigateur en a une jumelle pour le mode local, et les mêmes exemples testent
  les deux.
- Un texte d'un ou deux caractères ne profite pas de l'index. La requête reste bornée à un espace.

Le texte cherché fait 100 caractères au plus, limite du template
([constantes](../../reference/configuration.md#non-configurable)).

## Confidentialité

Le texte cherché peut révéler une intrigue. Il n'est pas écrit dans les journaux.

## En mode local

Le navigateur compare les titres de ses propres documents. Il n'y a qu'un lecteur, donc ni accès à
demander, ni visibilité à filtrer. Les règles de comparaison, de groupement et d'ordre restent les
mêmes.
