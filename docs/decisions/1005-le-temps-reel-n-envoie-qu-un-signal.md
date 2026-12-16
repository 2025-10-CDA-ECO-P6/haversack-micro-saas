---
type: decision
title: 1005. Le temps réel n'envoie qu'un signal
description: Pourquoi le canal de la session dit seulement que la vue a changé, par SignalR et SSE, et s'ouvre avec un cookie.
status: Accepted
---

# 1005. Le temps réel n'envoie qu'un signal

Status: Accepted

## Contexte

Quand le MJ partage un document en pleine partie, les joueurs doivent le voir sans recharger la page. Une connexion
reste alors ouverte des heures, et un accès peut être retiré entre-temps. Les événements du serveur peuvent aussi se
perdre ([0002](0002-les-evenements-apres-le-commit-sans-outbox.md)). Enfin, un navigateur ne sait pas joindre l'en-tête de
connexion habituel à un flux.

## Décision

- Le canal dit **« la vue a changé »**, rien d'autre. Le joueur relit ensuite la vue par l'API, qui vérifie ses
  droits.
- Il ne va que du serveur vers les clients, joueurs et MJ, par SignalR et le transport SSE.
- Il s'ouvre avec un **cookie `HttpOnly` limité au canal**. Le serveur refuse toute autre origine que la sienne, et
  tout jeton dans l'adresse.
- L'accès est vérifié à l'ouverture et à chaque envoi.
- Son code est dans la feature sessions. Elle reçoit les événements des autres features, puis prévient le canal.
- Les clients relisent aussi la vue à intervalle régulier, sauf dans un onglet caché, et au retour sur l'onglet. Le
  canal accélère, il ne garantit pas.
- Un réglage ferme le canal, et la relecture prend alors le relais.

Rien n'est codé. Les valeurs de départ sont dans [les réglages](../architecture/temps-reel.md#les-réglages), et les
tests à écrire dans [les cas à tester](../architecture/temps-reel.md#les-cas-à-tester).

## Solutions écartées

- **Relire la vue à intervalle régulier, sans canal.** La solution la plus simple, et elle reste le secours. Seule,
  elle oblige à choisir entre un partage qui tarde et beaucoup de requêtes inutiles.
- **Envoyer le contenu dans le message.** Une requête de moins, mais les droits seraient vérifiés à deux endroits, et
  un message perdu laisserait un écran faux.
- **WebSocket.** Utile si les joueurs envoient des messages. Au MVP, ils ne font que lire.
- **Le jeton dans l'adresse**, comme le fait SignalR par défaut. Une adresse finit dans des journaux et des
  historiques.
- **Un ticket à usage unique dans l'adresse.** Moins risqué, mais il en faut un à chaque reconnexion.
- **Lire le flux avec `fetch`.** L'en-tête habituel passerait, mais la reconnexion de SignalR serait à réécrire.

## Conséquences

- Un message perdu, ou reçu deux fois, ne fait aucun dégât.
- Chaque signal provoque une lecture par personne qui le reçoit.
- L'API reste sur une seule instance, tant qu'il n'y a ni relais commun ni affinité. Le relais se choisit quand
  l'essai de charge montre une limite.
- Le relais de l'app doit laisser passer le flux sans le garder en tampon.

## À revoir quand

Les joueurs doivent envoyer des messages par le canal, l'essai de charge montre qu'une instance ne suffit pas, ou
le coût mesuré des connexions dépasse celui d'une relecture régulière.
