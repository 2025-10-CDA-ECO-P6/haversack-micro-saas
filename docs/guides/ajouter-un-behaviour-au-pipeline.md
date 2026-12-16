---
type: guide
title: Ajouter un behaviour au pipeline
description: Comment ajouter un behaviour qui s'exécute autour de chaque use case, à une place du pipeline qu'un test garantit.
---

# Ajouter un behaviour au pipeline

## Quand

Quelque chose doit se produire autour de chaque use case, quel que soit le host ou la tâche qui envoie son message :
une mesure, une garde, un contrôle avant l'exécution du handler. À la fin, un behaviour du pipeline des use cases
enveloppe chaque message auquel il s'applique, à une place dans l'ordre qu'un test garantit.

Un behaviour n'enveloppe que des messages. Ce qui appartient à une seule feature reste dans son handler ; une réaction
à un fait est le consommateur d'un événement du domaine, qu'aucun behaviour n'atteint
([ADR 0003](../decisions/0003-les-use-cases-sont-des-messages-mediator-et-les-ports-sont-explicites.md)).
Ce qui relève de HTTP, un en-tête, un statut ou la précondition d'une route, appartient au
[pipeline des requêtes](../architecture/pipeline-des-requetes.md) de l'API.

## Les behaviours que le pipeline exécute

`AddUseCasePipeline`, dans `src/Application/H.Application.Core/ApplicationCoreModule.cs`, enregistre les behaviours
une seule fois. Chaque module qui apporte des use cases l'appelle : chaque host les exécute donc sans modification
de son côté. L'ordre d'enregistrement est l'ordre d'imbrication : le premier enregistré enveloppe tous les autres.

| Ordre | Behaviour | Pourquoi à cette place |
|---|---|---|
| 1 | `TracingBehaviour` | l'activité et la durée couvrent tout ce qui est en dessous, un refus compris |
| 2 | `LoggingBehaviour` | il journalise le `Result` en échec que répond n'importe quelle étape suivante |
| 3 | `ValidationBehaviour` | en dernier, pour que rien entre lui et le handler ne puisse être sauté pour un message que son validateur refuse |

[Les use cases sont des messages](../architecture/domaine-et-resultats.md#les-use-cases-sont-des-messages) dit ce que fait
chacun.

## Étapes

1. Écrire `<Name>Behaviour<TMessage, TResponse>` dans `src/Application/H.Application.Core/Common/UseCases/`,
   à côté des trois autres : une classe publique et scellée qui implémente `IPipelineBehavior<TMessage, TResponse>`.
   `Haversack.Application.Core` ne référence aucune feature, donc le behaviour ne peut en nommer aucune.

   ```csharp
   public sealed class <Name>Behaviour<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
       where TMessage : notnull, IMessage
   {
       public async ValueTask<TResponse> Handle(
           TMessage message,
           MessageHandlerDelegate<TMessage, TResponse> next,
           CancellationToken cancellationToken)
       {
           ArgumentNullException.ThrowIfNull(next);

           return await next(message, cancellationToken);
       }
   }
   ```

2. Restreindre les messages qu'il enveloppe par ses contraintes, comme le fait `ValidationBehaviour` : le conteneur
   laisse un behaviour hors du pipeline d'un message quand ce message ne les remplit pas.
   `where TMessage : notnull, ICommand<TResponse>` enveloppe les seules commandes, et
   `where TResponse : IFailable<TResponse>` les messages dont la réponse est un `Result`.
3. Refuser par une valeur, jamais par une exception : sous `IFailable<TResponse>`, un refus répond
   `TResponse.Failure(<error>)` et n'appelle pas `next` ; une exception reste réservée à un bug, comme le dit
   [le domaine et les résultats](../architecture/domaine-et-resultats.md#result-pour-les-échecs-attendus-exceptions-pour-les-bugs).
   Le code de l'erreur est déclaré une seule fois, dans `CommonErrors`, puisque le behaviour ne connaît aucune
   feature.
   Un nouveau code prend sa ligne dans [la référence de l'API](../reference/api.md#error-codes).
4. L'enregistrer dans `AddUseCasePipeline`, avec `TryAddEnumerable` comme les trois autres, à sa place : avant
   `ValidationBehaviour` dans la plupart des cas, pour que la validation reste la dernière étape ; après lui
   seulement quand le behaviour ne doit voir que des messages valides, et la raison donnée dans le test de l'ordre
   change alors avec lui.
5. Rendre ses dépendances résolubles partout où le pipeline est composé : une dépendance est un port de
   `Haversack.Application.Core` que chaque host enregistre, ou un service que `AddUseCasePipeline` enregistre
   lui-même. `ContainerCompositionTests` compose les hosts sous validation stricte et nomme une dépendance que
   personne n'enregistre.
6. Enregistrer une mesure sur `UseCaseInstruments`, dont chaque host exporte déjà la source d'activité et l'instrument
   de mesure (meter) : `ObservabilityRegistrationTests` garantit cet enregistrement, et un instrument de mesure à part
   en demanderait un dans chaque host. Un nouvel instrument prend sa ligne dans
   [l'observabilité](../features/observabilite.md).
7. Le tester dans `tests/Application/H.Application.Core.UnitTests/Common/UseCases/UseCasePipelineTests.cs`.
   Son `Pipeline` envoie des messages sondes à travers un médiateur généré et le véritable enregistrement :
   y enregistrer ce dont le behaviour dépend, puis prouver ce qu'il fait d'un message auquel il s'applique et d'un
   message qu'il laisse tranquille. `ThePipeline_IsRegisteredOnce_HoweverManyFeaturesAskForIt` liste l'ordre et dit
   pourquoi il est ainsi ; il échoue tant que le nouveau behaviour n'est pas dans sa liste. Casser le behaviour une
   fois et voir son test passer au rouge.
8. Ajouter sa ligne au tableau de
   [les use cases sont des messages](../architecture/domaine-et-resultats.md#les-use-cases-sont-des-messages) et au tableau
   ci-dessus. Écrire l'ADR du projet qui le consigne, numéroté à partir de 1000 comme le dit
   [changer un choix hérité](../decisions/README.md#changer-un-choix-hérité) : il nomme le behaviour, sa place
   dans l'ordre, et ce qu'il ajoute à
   [l'ADR 0003](../decisions/0003-les-use-cases-sont-des-messages-mediator-et-les-ports-sont-explicites.md), qui reste tel quel.

## Vérifier

`dotnet cleanarch test --no-integration` passe : `UseCasePipelineTests` garantit l'ordre et ce que fait le
behaviour, `ContainerCompositionTests` que chaque host le résout, et
`ContainerCompositionTests.EveryMessage_PassesThroughTheValidationBehaviour` que la validation enveloppe toujours
chaque message.

## Annuler

Supprimer le behaviour, son enregistrement, ses tests et sa ligne, et rétablir la liste de
`ThePipeline_IsRegisteredOnce_HoweverManyFeaturesAskForIt`.
