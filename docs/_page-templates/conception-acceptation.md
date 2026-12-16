---
type: template
title: "<Feature> : acceptation"
description: <description>
---

# <Feature> : acceptation

Aucun de ces scénarios n'a encore de test. Les repères `@` relient chaque scénario à sa story et à ses règles.

## US-NN-NN — <Story>

En tant que <rôle>, je veux <action>, afin de <but>.

```gherkin
@US-NN-NN @R-XXX-NN
Scénario: <Ce qui se passe, en une phrase>
  Étant donné <une situation concrète, avec des noms>
  Quand <une seule action>
  Alors <un résultat que l'on peut observer>
```

Quand seules des valeurs changent, un `Plan du scénario` évite de recopier : `<action>` y est une variable, jouée une fois
par ligne de la colonne `action` des `Exemples`. Ce n'est pas un texte à compléter.

```gherkin
Plan du scénario: <Ce qui se passe>
  Quand il tente de <action>
  Alors la demande est refusée

  Exemples:
    | action               |
    | créer une invitation |
```

Au moins un scénario par story montre un refus ou une erreur, avec le code de la réponse. Passer en revue, et garder ce qui
s'applique :

- une valeur vide, trop longue, à la limite, juste au-delà ;
- un état qui a changé depuis l'affichage, ou deux gestes qui se croisent ;
- une réponse perdue, puis le même envoi refait ;
- une personne retirée, puis revenue ;
- un espace personnel, archivé, en corbeille, ou sans compte ;
- ce que l'objet cite, et ce qui le cite : liens, images, épinglage, partage ;
- une date : le fuseau, et le moment exact où elle est passée.

## Accès direct par identifiant

Ce qu'obtient une personne sans droit qui connaît l'identifiant : `404`, comme pour une ressource absente.

## Règles sans scénario

| Règle | Comment on la vérifie |
|---|---|
| R-XXX-NN | <test unitaire, d'architecture ou d'intégration, ou contrôle à la main, et ce qu'il montre> |
