---
type: decision
title: 0001. Le domaine n'est pas mappé par EF
description: Pourquoi EF mappe des records de lignes et jamais les types du domaine, et comment un agrégat est persisté par des lignes, un mapper et un tracker.
status: Accepted
---

# 0001. Le domaine n'est pas mappé par EF

Status: Accepted

## Contexte

EF Core peut mapper directement les types du domaine, et la plupart des projets le laissent faire. C'est le
domaine qui en paie le prix : des constructeurs et des setters taillés pour la matérialisation, des propriétés de
navigation là où le modèle n'en veut pas, et une optimisation du stockage impossible sans changer le modèle. Une
représentation de stockage peut légitimement différer du domaine, et un agrégat ne devrait répondre qu'à ses
propres règles.

## Décision

EF mappe des records de lignes, jamais des types du domaine. Un agrégat est persisté par trois pièces :

- **Des lignes.** Un record par table, des propriétés modifiables, aucun invariant.
- **Un mapper.** Complet, des lignes vers l'agrégat. Sur une ligne suivie, il n'écrit que les colonnes du
  domaine et ne touche ni à la version ni aux marques d'audit : c'est donc le diff d'EF qui décide de ce qui
  est écrit.
- **Un tracker.** Un objet par requête, enregistré sous chaque contrat qui en a besoin : l'identity
  map, la liste des agrégats à écrire, la source de leurs événements.

Trois intercepteurs de `SaveChanges` passent dans cet ordre : le flush écrit chaque agrégat suivi sur ses
lignes, l'intercepteur d'audit marque ce qui vient d'être écrit, et le répartiteur publie les événements après le
commit. Comme ce sont des intercepteurs et non des étapes de l'unité de travail, tout `SaveChangesAsync`
écrit et publie, et la surcharge synchrone est refusée
([ADR 0002](0002-les-evenements-apres-le-commit-sans-outbox.md)).

La réhydratation passe par les fabriques de l'agrégat et ne vérifie que la structure : un état et ses
dates concordent, les enfants appartiennent à leur racine. Les limites de politique, comme les plafonds et les
longueurs, valent pour les nouvelles écritures : en abaisser une ne rend donc jamais impossible à charger une
donnée enregistrée.

## Conséquences

- Le domaine ne référence rien en dehors de lui-même, ce que tient `LayerDependencyTests`.
- Un mapper qui oublie une propriété perd des données sans rien faire échouer. Le garde-fou est un test de
  fidélité par agrégat, qui parcourt l'état de l'agrégat par réflexion et lui fait faire l'aller-retour ; le
  générateur en écrit un pour chaque feature `--model aggregate`.
- Un agrégat coûte un record, un mapper et un tracker de plus qu'une entité mappée ; le générateur
  les écrit. Une feature sans état à protéger n'a aucun des trois
  ([formes de feature](../architecture/formes-d-une-feature.md#de-la-forme-simple-à-la-forme-riche)).
- Aucun code ne peut sauvegarder en contournant les intercepteurs, et aucun n'en a besoin.

[Le pipeline de sauvegarde](../architecture/modele-de-persistance.md#le-pipeline-de-sauvegarde) décrit l'ordre et
ce que chaque étape peut supposer.

## À revoir quand

EF sait mapper les agrégats sans leur imposer de forme, ou le coût du mapping se sent à chaque changement alors
que les formes du stockage et du domaine ne divergent jamais en pratique.
