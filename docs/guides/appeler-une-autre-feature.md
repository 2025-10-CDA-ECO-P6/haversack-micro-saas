---
type: guide
title: Appeler une autre feature
description: Comment une feature lit une autre feature, la change ou y réagit par un port ou un événement du domaine, pour que chacune reste supprimable.
---

# Appeler une autre feature

## Quand

Une feature a besoin d'une autre : pour lire son état, le changer, ou la laisser réagir à un fait. À la fin, les deux
se rencontrent par un port ou un événement du domaine, les seules voies que permettent
[les modules et leurs frontières](../architecture/modules-et-frontieres.md#les-features-se-rencontrent-par-des-ports-et-des-événements),
et chaque feature peut encore être supprimée sans modifier l'intérieur de l'autre.

| La feature doit | Par | S'exécute |
|---|---|---|
| lire l'état d'une autre | un port de lecture que l'autre déclare et implémente | dans son use case, avant qu'il décide |
| changer l'état d'une autre au sein de sa propre opération | un port d'écriture que l'autre déclare et implémente | dans son use case, dans le même commit |
| laisser d'autres réagir à ce qu'elle a fait | un événement du domaine qu'elle lève, et un consommateur dans chaque feature qui réagit | après son commit, au plus une fois |

Un port est un appel synchrone dont le use case attend la réponse. Un événement est un fait que la feature qui le
lève n'attend pas : si personne n'a besoin de la réponse, c'est un événement.

Deux autres voies semblent plus courtes et sont refusées. Envoyer le use case de l'autre feature depuis un handler,
c'est un use case dans un use case : deux commits, le pipeline exécuté deux fois, et un appelant lié à un message
fait pour un host. Changer l'état de l'autre feature par un événement se committe à part de l'opération et au plus une
fois : un état qui doit changer avec elle peut donc rester en arrière.

## Un port de lecture

La feature qui possède les données déclare le port dans son propre dossier d'application, sous `Ports/<Port>/`, et
décide de ce qu'il expose ; le module de persistance l'implémente, sous le `Access/Queries/` de cette feature. La
feature qui lit prend le port dans son handler, et ses tests lui substituent une doublure.

L'adaptateur va dans le module qui possède les données, jamais dans un host : le `Composition/` d'un host compose des
modules et n'implémente que ce qui lit sa requête. Un port auquel plusieurs features répondent, déclaré sous
`Common/Ports/`, suit la même règle, comme le disent
[les modules et leurs frontières](../architecture/modules-et-frontieres.md#les-features-se-rencontrent-par-des-ports-et-des-événements).

## Un port d'écriture

La feature `<A>` change un état que possède la feature `<B>`, et le changement fait partie de l'opération de `<A>` :
les deux sont committés, ou aucun ne l'est.

1. Déclarer le port dans le dossier d'application de `<B>`,
   `src/Application/H.Application/Features/<B>/Ports/<Capability>/I<Capability>.cs`, comme le disent
   [les modules et leurs frontières](../architecture/modules-et-frontieres.md#les-features-se-rencontrent-par-des-ports-et-des-événements) :
   le port appartient à la feature qui possède l'état. Il répond une énumération `<Capability>Status`, placée à côté
   de lui, qui ferme la liste des issues possibles de l'appel, jamais un `Result` : c'est le use case appelant qui
   choisit le code d'erreur.
   Il prend le propriétaire, donc l'enregistrement d'un autre appelant répond comme un enregistrement absent
   ([ADR 0004](../decisions/0004-la-propriete-est-dans-la-requete.md)).
2. L'implémenter dans le dossier `Services/` de `<B>`, sous le nom `<Capability>Service`, interne : il charge
   l'agrégat de `<B>` par le repository de `<B>` et appelle la méthode de l'agrégat qui porte la règle, donc les
   invariants de `<B>` gardent toujours son état. Il prépare le changement et ne committe pas ; une règle que l'agrégat
   peut refuser devient une valeur du statut. Une feature de forme simple, qui n'a pas d'agrégat, prépare le
   changement par son store, après avoir vérifié sa politique d'entrée.
3. Ne rien enregistrer : une classe du dossier `Services/` d'une feature est enregistrée, en scoped, pour les
   interfaces qu'elle implémente, dans chaque host qui compose la couche application
   ([l'enregistrement par convention](../architecture/couches-et-projets.md#enregistrement-par-convention)).
4. Prendre le port dans le handler de `<A>`, l'appeler, traduire chaque statut en une des erreurs de `<A>`, puis
   committer par `IUnitOfWork` : les lignes des deux features vivent dans le contexte métier, donc ce seul commit
   enregistre les deux, et les événements levés par l'agrégat de `<B>` sont publiés après lui.
5. Tester le service de `<B>` avec des doublures du repository de `<B>`, un test par statut ; tester le handler de
   `<A>` avec une doublure du port, y compris avec un statut qui refuse et ne laisse rien de committé.

Quand plusieurs features répondent chacune à la même demande, le port est déclaré une seule fois, sous
`Common/Ports/` de `Haversack.Application.Core`, et chaque propriétaire l'implémente ; l'appelant prend toutes les
implémentations. L'appelant ne déclare jamais le port dont il a besoin : le propriétaire implémenterait alors une
interface du dossier de chaque appelant, et supprimer un appelant modifierait le propriétaire.
`IUserDataErasurePolicy` est le cas d'école : chaque feature qui possède des données d'utilisateur l'implémente, et
`SweepOrphanedUserData`, le balayage des données que laissent les comptes supprimés, l'appelle.

## Un événement du domaine

La feature `<A>` annonce un fait ; n'importe quelle feature, `<A>` comprise, réagit après le commit
([ADR 0002](../decisions/0002-les-evenements-apres-le-commit-sans-outbox.md)).

### Le lever

1. Écrire l'événement et son consommateur, ou son entrée parmi les événements non consommés, avec
   [`add event`](ajouter-une-feature.md#ajouter-un-événement-du-domaine), qui demande une feature de forme riche :

   ```bash
   dotnet cleanarch add event <A> <Fact>DomainEvent --consumer <B>:<Reaction>
   ```

2. Le lever dans la méthode de l'agrégat qui rend le fait vrai, une fois que la méthode a changé l'état, avec
   `RaiseDomainEvent(new <Fact>DomainEvent(...))` ; l'événement porte ce dont un consommateur a besoin pour trouver
   ce à quoi il réagit, et `OccurredOn`, pris de l'heure que la méthode a reçue. Le use case ne fait que committer :
   la sauvegarde rassemble les événements des agrégats qu'elle prépare, et les publie une fois le commit fait.
3. Un fait qu'aucun agrégat ne porte, le résultat propre à une opération, est publié par le use case qui l'a rendu
   vrai, par `IDomainEventPublisher`, après son propre commit.

### Le consommer

Le consommateur qu'écrit `add event` lève `NotImplementedException` tant que son corps n'est pas écrit. Le corps
rétablit lui-même sa précondition : il charge ce qu'il change, décide d'après l'état courant s'il reste quelque chose
à faire, le fait, et committe une transaction à lui, puisqu'il s'exécute après celle qui a levé l'événement.
L'exécuter deux fois revient alors à l'exécuter une fois.

### Le laisser non consommé

Un événement auquel personne ne réagit encore est listé dans `_deliberatelyUnconsumed` de
`tests/Architecture/H.Architecture.Tests/Rules/DomainEventTests.cs`, avec son nom pour clé et sa raison, en une
ligne, pour valeur ; `add event --unconsumed` écrit l'entrée. `DomainEventTests` échoue sur un événement ni consommé
ni listé, sur une entrée sans raison, et sur un événement listé alors que quelque chose le consomme : le premier
consommateur d'un événement listé retire donc son entrée.

### Quand un consommateur échoue

La livraison se fait au plus une fois, dans le processus, sans outbox et sans nouvel essai. Un consommateur qui lève
une exception est journalisé en `Error`, avec le nom du consommateur et celui de l'événement, et sauté ; les autres
consommateurs de l'événement s'exécutent quand même, et l'opération qui l'a levé a déjà fait son commit et répondu. Un
événement se perd aussi quand le processus s'arrête entre le commit et le consommateur. Une réaction dont la perte
compterait a donc un balayage derrière elle : une tâche sous bail qui rétablit le même effet à partir de l'état
stocké, si bien que l'événement ne fait que la rendre rapide ([les tâches de fond](../features/taches-de-fond.md)).
`SweepOrphanedUserData` est le cas d'école, derrière les consommateurs de `UserAccountDeleted`.

### Le tester

| Quoi | Où | Prouve |
|---|---|---|
| L'événement | le test que `add event` écrit à côté des tests du domaine | ce qu'il porte |
| La levée | les tests de l'agrégat | la méthode le lève une fois, avec l'état qu'elle a changé, et un refus ne lève rien |
| La réaction | les tests du consommateur, avec des doublures de ses ports | il agit sur l'état qu'il rétablit, et ne change ni ne committe rien quand il ne reste rien à faire |
| L'enregistrement | le test que `add event` écrit à côté du consommateur | le consommateur est enregistré pour l'événement |
| La livraison | un test d'intégration qui lit `Fixture.DomainEvents` | l'opération atteint le consommateur après le commit |

## Vérifier

`dotnet test --project tests/Architecture/H.Architecture.Tests` passe. `FeatureIsolationTests` refuse un accès qui
contourne un port ou un événement, dans les projets d'application et de persistance ; `PortConventionTests`, un port
que personne n'appelle ; `ContainerCompositionTests`, un port sans enregistrement ; `DomainEventTests`, un événement
ni consommé ni listé.

## Annuler

Retirer le port, son implémentation, son enregistrement et les appels, ou l'événement, sa levée, ses consommateurs et
leurs enregistrements ; un événement qui reste sans consommateur retourne dans `_deliberatelyUnconsumed` avec sa
raison.
