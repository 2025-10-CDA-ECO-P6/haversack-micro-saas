---
type: feature
title: Recherche
description: Retrouver un document d'un espace par son titre, en préparation comme en session.
---

# Recherche

**Rien de ce que décrit cette page n'est codé.** Elle résume la feature search (UC-14) ; le détail est
dans les pages du dossier.

| Page | Elle répond à |
|---|---|
| [Besoin](search/besoin.md) | Qui cherche, pourquoi, et comment cela se passe |
| [Règles](search/regles.md) | Ce qui est toujours vrai |
| [Acceptation](search/acceptation.md) | Ce qu'un test doit montrer |
| [Domaine](search/domaine.md) | Les ports, la requête et la pagination |
| [Écrans](search/ecrans.md) | Ce que l'utilisateur voit |

## What you get

Une personne qui a accès à un espace y retrouve un document en tapant une partie de son titre. Elle
peut garder un seul type. Le MJ cherche dans tout l'espace, sauf les documents privés des joueurs ; un
joueur cherche dans ce qui lui est visible. Pendant une session, les documents liés à la séance
viennent en tête pour le MJ.

## How it works

La recherche ne possède aucune donnée. Son service demande à spaces ce que l'appelant peut faire dans
l'espace, à sessions les documents liés à la séance, puis à library les titres qui correspondent et
que l'appelant peut voir. C'est une lecture sans état à protéger, donc la forme simple
([formes](../architecture/feature-shapes.md)). Les refus suivent
[l'accès aux espaces](../architecture/acces-aux-espaces.md).

En mode local, la même recherche tourne dans le navigateur, sans serveur. La feature local-mode la
porte.

## Use it

Aucune route n'existe encore. La liste suivra [le contrat HTTP](../architecture/http-api.md) : filtres
typés, page et total.

## Configure

Nothing to configure. La taille d'une page et la longueur du texte cherché sont des constantes du code.

## Tests

À écrire avec le code : un test par scénario de [l'acceptation](search/acceptation.md), et les cas
d'accès direct par identifiant.

## Decisions

- [0004 Ownership is in the query](../decisions/0004-ownership-is-in-the-query.md)
