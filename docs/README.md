---
type: reference
title: Documentation
description: Quelle page répond à une question sur ce projet, et où va une nouvelle page.
---

# Documentation

Quelle page répond à une question, et où va une nouvelle page.

## Comment ces pages sont rangées

| Dossier | Une page y a sa place quand le lecteur |
|---|---|
| [prise-en-main](prise-en-main/index.md) | découvre ce projet et lit une fois, dans l'ordre, à partir de [la vue d'ensemble](prise-en-main/vue-d-ensemble.md) |
| [architecture](architecture/index.md) | apprend les règles que suivent chaque couche, chaque feature et chaque endpoint |
| [features](features/index.md) | utilise, règle ou retire une capacité |
| [guides](guides/index.md) | refait une tâche : ajouter, retirer, migrer, tester, livrer |
| [reference](reference/index.md) | cherche un réglage, une route, un code ou un dossier |
| [decisions](decisions/index.md) | demande pourquoi un choix a été fait |

[L'index](index.md) mène à l'index de chaque dossier, qui liste ses pages par leur titre et
leur description. `dotnet cleanarch docs-index` écrit chaque index à partir du frontmatter des
pages que ce projet contient : une page y apparaît donc dès qu'elle existe, et en sort dès qu'elle disparaît.

## Décisions

[Les décisions](decisions/README.md) disent quand un choix mérite un ADR, et
[leur index](decisions/index.md) les liste toutes avec leur statut.
[La pile](architecture/README.md#la-pile) consigne les choix avec lesquels ce projet a
commencé.

## Ajouter une page

| Ce qu'on ajoute | Où | Partir de |
|---|---|---|
| Une feature | `features/<feature>.md` | [le gabarit de feature](_page-templates/feature.md) ; `add feature` l'écrit sous le nom du code, à renommer en français |
| La conception d'une feature | `features/<feature>/`, cinq pages | [le guide de conception](guides/concevoir-une-feature.md), qui nomme le gabarit de chacune |
| Un mode d'emploi | `guides/<task>.md` | [le gabarit de mode d'emploi](_page-templates/guide.md) |
| Une décision | `decisions/NNNN-<title>.md`, numérotée à partir de 1000 | [le gabarit d'ADR](_page-templates/adr.md) |
| Un réglage | une section de la référence de configuration | la forme de tableau qui s'y trouve |
| Une route ou un code | une ligne de la référence de l'API | la forme de tableau qui s'y trouve |

Lancer ensuite `dotnet cleanarch docs-index`, qui liste la nouvelle page dans l'index de son dossier ;
`add feature` et `remove feature --apply` le lancent pour la page qu'ils écrivent ou suppriment. `verify` échoue
tant qu'un index ne liste plus les pages de son dossier comme le dit leur frontmatter.

Les pages forment un ensemble au format [Open Knowledge Format](https://github.com/GoogleCloudPlatform/knowledge-catalog/blob/main/okf/SPEC.md)
(OKF v0.2) : un lecteur, un agent ou un outil apprend donc ce qu'est une page et à quoi elle répond par son
frontmatter, sans l'ouvrir, et l'index de chaque dossier est écrit à partir de ce frontmatter au lieu
d'être tenu à la main. Chaque page s'ouvre sur son frontmatter, au premier octet du fichier, avant son
titre `# ` :

```yaml
---
type: guide
title: Ajouter une feature
description: Comment ajouter une feature à soi, dans la forme que ses règles demandent, avec ses tests et sa page.
---
```

| Champ | Contient |
|---|---|
| `type` | celui du dossier : `guide` sous prise-en-main et guides, `concept` sous architecture, `reference` sous reference, `feature` sous features, `decision` sous decisions ; le `README.md` d'un dossier prend celui qui lui convient |
| `title` | le titre `# ` de la page, mot pour mot ; l'index liste la page sous ce titre |
| `description` | une phrase : la question à laquelle la page répond, que l'index montre à côté de son titre |
| `status` | sur une décision seulement : l'état par lequel commence sa ligne `Status:`, comme `Proposed`, `Accepted` ou `Superseded` |
| `tags` | facultatif, une liste comme `[persistence, http]` ; omis plutôt que vide |

Un gabarit porte `type: template` et un marqueur dans chaque autre champ : mettre le type du dossier de la page et
remplacer chaque marqueur. `DocumentationFrontmatterTests` échoue sur une page dont le
frontmatter manque, contient un type hors de la liste, ou contredit son titre ou son statut.

[AGENTS.md › Writing docs](../AGENTS.md#writing-docs) contient les règles pour les écrire.
