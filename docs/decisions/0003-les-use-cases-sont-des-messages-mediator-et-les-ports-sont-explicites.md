---
type: decision
title: 0003. Les use cases sont des messages Mediator, et les ports sont explicites
description: Pourquoi un use case est un message Mediator et son handler, et pourquoi les ports d'une feature restent des interfaces explicites.
status: Accepted
---

# 0003. Les use cases sont des messages Mediator, et les ports sont explicites

Status: Accepted

## Contexte

La couche application a une entrée, depuis les hosts, et une sortie, vers le stockage et le monde extérieur.
Les deux peuvent être implicites : un médiateur qui achemine un objet requête, par un registre que seul le
processus en marche connaît, vers le handler enregistré en dernier, et un repository générique ou un
`IQueryable` qui laisse chaque appelant composer sa propre requête. Chacun économise quelques types au début et
coûte ensuite : un graphe d'appels que personne ne peut lire avant l'exécution, un contrat de stockage qui est la
base elle-même, et un port qui grossit jusqu'à devenir toute la tranche verticale.

L'entrée porte aussi ce dont chaque use case a besoin et qu'aucun ne devrait écrire : refuser une entrée invalide
avant toute lecture ou écriture, une trace et une durée par opération, une ligne de journal quand l'une échoue.
Écrit à la main dans chaque use case, rien ne garantit que ce soit là.

## Décision

**L'entrée.** Un use case est un message et son handler : un record `<UseCase>Command` ou `<UseCase>Query`
et la seule classe qui le traite, côte à côte dans le fichier du use case, avec leur validateur
FluentValidation à côté d'eux. Un host envoie le message par `ISender`. Le médiateur est
[Mediator](https://github.com/martinothamar/Mediator) (MIT) : son générateur de source tourne dans chaque host
et écrit l'acheminement à la compilation, un `Send` typé par message, et refuse de compiler quand un
message n'a aucun handler ou en a deux. MediatR est refusé : sa licence est commerciale.

Trois comportements de pipeline, enregistrés une fois et dans cet ordre par `AddUseCasePipeline`, que chaque
module apportant des use cases appelle, enveloppent chaque message : le traçage et un histogramme de durée, une
ligne de journal pour un use case en échec, puis les validateurs du message. Un message que son validateur refuse
n'atteint jamais son handler ; le comportement répond un `Result` en échec, que `Result` et `Result<T>` savent
construire sans que le comportement connaisse `T`, grâce à `IFailable<TSelf>`. Le commit reste `IUnitOfWork`,
appelé par le handler.

Les événements du domaine ne sont pas des messages Mediator. Ils gardent leur propre répartiteur et
`IDomainEventConsumer<TEvent>`, avec leur livraison après le commit
([ADR 0002](0002-les-evenements-apres-le-commit-sans-outbox.md)), et les comportements du pipeline n'atteignent
pas leurs consommateurs.

**La sortie.** Un port porte le nom de son intention, par l'un de quatre mots : un `Repository` charge et
met en attente un agrégat, le use case faisant le commit, et se déclare dans le domaine à côté de lui ; `Queries`
projette des lignes sur un résultat ; un `Store` sert un stockage sans agrégat derrière ; une `Table` est l'accès
aux lignes d'une seule table, atteint uniquement par les adaptateurs de son propre module et jamais par un use case.
Aucun repository générique n'existe, et aucun port n'expose `IQueryable`. Un port est une seule capacité, de six
opérations au plus ; une septième signifie une seconde intention et un découpage.

## Solutions écartées

- **Un use case appelé par une interface à lui.** Cela se lit bien dans un contrôleur, mais chaque
  étape transversale est recopiée dans chaque use case, et rien n'échoue quand on en oublie une.
- **Des décorateurs sur l'interface de chaque use case.** Ils tiennent les étapes transversales une seule fois, mais
  demandent une décoration par interface, ou un conteneur qui les cherche à l'exécution.
- **MediatR.** Le même pipeline, avec une licence commerciale et un acheminement résolu à l'exécution.
- **Les événements du domaine en notifications Mediator.** Le domaine déclare ses événements sans Mediator :
  chacun voyagerait donc dans une enveloppe côté application comme `DomainEventNotification<TEvent>`, et
  le générateur de source de Mediator, en 3.0.2 comme en 3.1.0-rc.1, produit un code qui ne compile pas pour une
  notification générique. Une notification écrite à la main par événement doublerait chaque événement sans
  rien apporter.

## Conséquences

- Le compilateur vérifie le câblage : le médiateur généré d'un host nomme chaque message, et un message
  sans exactement un handler arrête la compilation. `MessageRoutingTests` lit la même règle sur la
  couche application et, là où l'API sert toutes les opérations, tient qu'un host ou une tâche envoie chaque
  message.
- `UseCasePipelineTests` tient l'ordre des comportements et le fait qu'un message refusé par son validateur
  n'atteint jamais son handler ; `ContainerCompositionTests` tient que chaque message doté d'un validateur
  passe par le comportement de validation dans l'API composée.
- `UseCaseConventionTests` tient la forme du dossier d'un use case, et `LayoutConventionTests` la paire
  que contient son fichier. `BannedPackageTests` refuse MediatR dans tous les projets, et
  `LayerDependencyTests` refuse Mediator dans le domaine et l'infrastructure, qui n'envoient ni ne traitent
  de message. `ValidatorTargetTests` tient que chaque validateur vise un message ou est pris par le
  service qui le lance.
- `StorageVocabularyTests` tient les quatre mots ; `PortConventionTests` tient le plafond de six opérations
  et exige que chaque port ait un consommateur dans la couche application ; `StorageShapeTests`
  refuse un `IQueryable` sur un port.
- Chaque nouvelle requête est une méthode nommée sur un port, avec son propre test, et non une expression
  écrite par un appelant.
- Un comportement ajouté au pipeline n'enveloppe que les messages ; ce qui doit se passer autour du consommateur
  d'un événement du domaine est le code de ce consommateur.

[Ports et adaptateurs](../architecture/ports-et-adaptateurs.md) et
[Les use cases sont des messages](../architecture/domaine-et-resultats.md#les-use-cases-sont-des-messages)
décrivent le vocabulaire et ses règles.

## À revoir quand

Un use case a besoin d'un comportement que le pipeline ne peut pas donner à tous les messages de la même façon, les
appelants d'un port ont sans cesse besoin de formes de requête qu'aucune méthode nommée ne peut prévoir, ou un
Mediator stable génère les handlers d'une notification générique, ce qui laisserait les événements du domaine
passer par le pipeline.

C'est aussi quand Mediator, qui a un seul mainteneur principal, cesse d'être publié, ou quand une version majeure
casse l'acheminement généré. Un handler est une classe ordinaire et chaque port est explicite : rien, hors de la
composition, ne dépend donc du médiateur, sauf les appels à `ISender` et les trois comportements du pipeline. Une
issue est un acheminement écrit à la main, ou un autre médiateur généré à la compilation, derrière les mêmes appels
à `ISender` : elle coûte les comportements et l'enregistrement des handlers, pas les use cases.
