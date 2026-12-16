---
type: feature
title: Recherche
description: Retrouver un document d'un espace par son titre, en préparation comme en session.
---

# Recherche

**Rien de ce que décrit cette page n'est codé.** Elle résume la feature recherche (UC-14) ; le détail est
dans les pages du dossier.

| Page | Elle répond à |
|---|---|
| [Besoin](recherche/besoin.md) | Qui cherche, pourquoi, et comment cela se passe |
| [Règles](recherche/regles.md) | Ce qui est toujours vrai |
| [Acceptation](recherche/acceptation.md) | Ce qu'un test doit montrer |
| [Domaine](recherche/domaine.md) | Les ports, la requête et la pagination |
| [Écrans](recherche/ecrans.md) | Ce que l'utilisateur voit |

## Ce que cela apporte

Une personne qui a accès à un espace y retrouve un document en tapant une partie de son titre. Le MJ
cherche dans tout l'espace, sauf les documents privés des joueurs, et peut garder un seul type ; un joueur
cherche dans ce qui lui est visible. Pendant une session, les documents liés à la séance viennent en tête pour
le MJ.

## Fonctionnement

La recherche ne possède aucune donnée. Son service demande à la feature espaces ce que l'appelant peut faire dans
l'espace, à sessions les documents liés à la séance, puis à bibliothèque les titres qui correspondent et
que l'appelant peut voir. C'est une lecture sans état à protéger, donc la forme simple
([formes](../architecture/formes-d-une-feature.md)). Les refus suivent
[l'accès aux espaces](../architecture/acces-aux-espaces.md).

En mode local, la même recherche tourne dans le navigateur, sans serveur. La feature mode local la
porte.

## Utilisation

Aucune route n'existe encore. La liste suivra [le contrat HTTP](../architecture/api-http.md) : filtres
typés, page et total.

## Réglages

Rien à régler. La taille d'une page et la longueur du texte cherché sont des constantes du code.

## Tests

À écrire avec le code : un test par scénario de [l'acceptation](recherche/acceptation.md), et les cas
d'accès direct par identifiant.

## Décisions

- [0004 La propriété est dans la requête](../decisions/0004-la-propriete-est-dans-la-requete.md)
