---
type: reference
title: Décisions
description: Pourquoi un ADR est un dernier recours, quand un choix en mérite un malgré tout, comment les ADR sont numérotés et remplacés, et quelles décisions ce projet contient.
---

# Décisions

Un compte rendu de décision d'architecture (ADR) dit pourquoi ce projet a fait un choix plutôt qu'un autre,
dans une page à lui : le contexte, la décision, les solutions qu'elle a écartées, ses conséquences, et quand
la revoir. Le code dit ce que le projet fait ; un ADR dit pourquoi il ne fait pas ce qui
semblait évident.

## Quand en écrire un

Un ADR est un dernier recours. Les pages d'architecture disent comment ce projet est construit et pourquoi ;
les pages de feature, de guide et de référence disent comment chaque partie marche et pourquoi. Un choix
qu'elles peuvent expliquer y a sa place. Un ADR ne consigne que ce qu'elles ne peuvent pas porter : un choix
important, coûteux à défaire, entre de vraies solutions, dont les compromis et la condition de révision doivent
rester écrits pour être discutés, revus ou remplacés. Une convention, un mécanisme, une règle de contribution
(`CONTRIBUTING.md`), une conséquence d'une autre décision ou un détail technique étroit n'est jamais un ADR.

Quand un test peut tenir une décision, il la tient, et l'ADR nomme le test : une décision et le test qui la
tient changent ensemble, dans le même commit.

## Numérotation et statut

Les ADR que [l'index](index.md) liste sous 1000 sont arrivés avec le projet et gardent leur numéro ; un
trou dans la suite est une décision sur une partie que ce projet n'a pas. Les ADR propres à ce projet
sont numérotés à partir de **1000**, avec à chaque fois le prochain numéro libre, et partent du
[gabarit d'ADR](../_page-templates/adr.md), en `Proposed` jusqu'à ce que l'équipe les accepte. Le frontmatter
d'un ADR dit `type: decision`, et son `status` est l'état par lequel commence sa ligne `Status:` : un
changement de statut modifie donc les deux lignes ([ajouter une page](../README.md#ajouter-une-page) liste les champs).

Une décision n'est jamais réécrite en une autre. Pour en remplacer une, écrire un nouvel ADR, mettre le statut
de l'ancien à `Superseded by` avec un lien vers le nouveau, et le `status` de son frontmatter à
`Superseded`, que l'index montre une fois `docs-index` lancé.

Un ADR contient toutes les sections du gabarit. « Quand cette décision ne s'applique pas » est la seule qu'il
omet, quand la décision n'a pas d'exception : un cas qui y est nommé est régi par ce que dit cette section,
pas par la décision.

## Changer un choix hérité

[La pile](../architecture/README.md#la-pile) liste les choix dont ce projet a hérité : sa
pile technique, ses outils, ses fondations et la forme de son déploiement. Pour annuler ou remplacer l'un d'eux,
écrire un ADR du produit qui nomme la ligne, puis lier cet ADR depuis la case « Changé par » de la ligne, pour que
le tableau montre quels choix hérités tiennent encore.

## Les décisions

[L'index](index.md) liste toutes les décisions de ce projet, par numéro, avec leur statut et la
question à laquelle elles répondent, comme le dit le frontmatter de chaque ADR. Ajouter les ADR propres à ce
projet à partir de 1000, puis lancer `dotnet cleanarch docs-index`, qui les liste après ceux arrivés avec le projet.
