---
type: decision
title: 0002. Les événements après le commit, sans outbox
description: Pourquoi les événements du domaine sont publiés dans le processus après le commit, au plus une fois, sans outbox ni nouvelle tentative.
status: Accepted
---

# 0002. Les événements après le commit, sans outbox

Status: Accepted

## Contexte

Un événement du domaine annonce un fait pour que d'autres parties du système réagissent. On peut fiabiliser sa
livraison avec une outbox : une table écrite dans la même transaction, un relais qui la lit, un consommateur
qui dédoublonne. C'est un second chemin de persistance à faire tourner et à surveiller, pour un processus qui
publie et consomme en mémoire. Sans elle, un arrêt brutal entre le commit et le consommateur perd l'événement.

## Décision

Les événements sont collectés avant la sauvegarde et publiés dans le processus après le commit, au plus une
fois, sans outbox ni nouvelle tentative. Chaque consommateur tourne dans un scope d'injection de dépendances à
lui, libéré après lui : un consommateur qui lève une exception, même au milieu d'une sauvegarde, ne laisse donc
rien en attente pour le suivant. Il est journalisé et sauté, et les autres tournent quand même, sur leurs propres
contextes. Un fait qu'aucun agrégat ne porte est publié par le use case ou le service qui l'a rendu vrai, après le
commit de son écriture, jamais avant.

C'est le host qui décide du genre de scope qu'un consommateur reçoit, par `IChildScopeFactory`, et le consommateur
tourne au nom de l'appelant du scope qui a levé l'événement : un événement levé dans une requête lit cette requête,
et un événement levé dans une tâche tourne sans appelant, comme la tâche. Un host dont l'appelant ne suit pas
l'appel le transporte jusqu'au scope du consommateur.

Sous une transaction explicite, le commit qui compte est celui de cette transaction : les événements d'une sauvegarde
faite à l'intérieur sont retenus jusqu'à ce commit. Une annulation (rollback) les abandonne, même si elle échoue,
puisqu'elle abandonne le travail et que le scope continue sans lui ; un savepoint qui échoue les laisse retenus. Un
commit qui échoue les remet au tracker d'agrégats, pour la prochaine sauvegarde du scope : celle-ci n'écrit rien,
puisque la sauvegarde faite dans la transaction avait accepté ses changements, et elle les publie. C'est juste quand
seul l'accusé de réception du commit s'est perdu, et faux quand le commit a vraiment échoué : une limite connue. Une
nouvelle tentative de toute la transaction repart donc d'un scope neuf, ou d'un change tracker et de trackers
d'agrégats tous vidés, et rejoue tout le travail, qui lève ses propres événements pendant que ceux qui avaient été
rendus sont abandonnés ; vider le seul change tracker laisse les trackers d'agrégats servir les agrégats qu'ils
détiennent. La publication attend chaque consommateur : le contexte métier refuse donc le `SaveChanges` synchrone, et
une transaction qui retient des événements refuse le `Commit` synchrone, plutôt que de bloquer un thread sur eux.

Ce qui rend cela sûr, c'est la forme que tout consommateur doit avoir :

- **Il redéduit sa précondition** quand il tourne : tourner deux fois revient donc à tourner une fois, et
  ne jamais tourner laisse le système cohérent mais en retard.
- **Un balayage est la garantie** pour un fait dont la perte compterait : un passage périodique sous bail
  ([tâches de fond](../features/taches-de-fond.md#baux)) qui redéduit le même effet, si bien que
  l'événement ne fait que le hâter.
- **Chaque événement est consommé, ou listé** comme non consommé avec sa raison.
- **Il lit dans l'événement pour qui il agit**, jamais dans `ICurrentUser` : depuis une tâche, personne
  n'appelle, et depuis une requête, l'appelant est celui qui a levé l'événement, quel qu'il soit.

## Conséquences

- Un événement perdu coûte un intervalle, jamais la justesse, et il n'y a ni relais, ni table d'outbox, ni
  store de dédoublonnage à exploiter.
- Un consommateur ajouté sans cette forme fait de l'outbox manquante un bug et non plus un coût. Relire un
  nouveau consommateur, c'est trouver sa précondition et son balayage.
- `DomainEventTests` relie les événements levés aux consommateurs enregistrés, dans les deux sens,
  et refuse un consommateur dont le constructeur prend l'appelant, `ICurrentUser` ou la session courante
  quand il y en a une, ou ce qui y mène : `IServiceProvider` ou `IServiceScopeFactory`, qui le
  résoudraient, ou le `ISender` ou le `IMediator` du médiateur, dont le use case le lirait.
- `DomainEventDispatcherTests` tient l'isolation : un consommateur dont la sauvegarde échoue ne laisse au suivant rien
  dont faire le commit.
- Un consommateur ne voit pas ce qu'un autre consommateur du même événement a mis en attente : chacun charge et
  sauvegarde ce dont il a besoin.
- La suppression d'un compte suit cette forme : un consommateur par feature et un balayage sous bail
  ([supprimer un compte](../features/comptes.md#supprimer-un-compte)).
- La feature fichiers récupère les octets non référencés par un balayage ; l'événement de suppression ne fait que
  raccourcir l'attente.

[Les événements du domaine après le commit](../architecture/domaine-et-resultats.md#événements-du-domaine-après-le-commit)
décrit la publication et le contrat du consommateur.

## À revoir quand

L'effet d'un consommateur ne peut pas être redéduit par un balayage, comme un message à un autre système qui doit
partir exactement une fois, ou les événements sont nécessaires hors de ce processus.
