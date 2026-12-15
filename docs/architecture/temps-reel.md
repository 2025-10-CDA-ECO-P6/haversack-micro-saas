---
type: concept
title: Temps réel
description: Comment les joueurs voient un partage sans recharger la page pendant une session, et ce qui protège ce canal.
---

# Temps réel

**Rien de ce que décrit cette page n'est codé.** Le projet ne contient ni hub SignalR, ni flux, ni
features sessions et library. La page fixe ce que le canal devra garantir, et
[ce qui reste à décider](#ce-qui-reste-à-décider).

En bref : pendant une session en cours, le serveur prévient les joueurs connectés qu'un document a
été partagé ou retiré. Le canal ne décide d'aucun droit : il applique la même décision que l'API,
décrite dans [l'accès aux espaces](acces-aux-espaces.md).

## Ce que le canal transporte

- Il sert seulement pendant une session `LIVE` d'un espace partagé. Il n'existe ni en mode local, ni
  dans un espace personnel, qui n'ont pas de joueurs.
- Il va du serveur vers les clients. Les actions du MJ passent par l'API, comme toute écriture.
- Il annonce les changements que les joueurs doivent voir tout de suite : un document partagé ou
  retiré (RB-08-07), une note de session rendue visible (RB-06-13), la fin de la session.
- Il prévient aussi le MJ qu'un invité est entré, car sa vue montre les joueurs.

**Le message est un signal, pas un contenu.** Il dit « la vue a changé », et le client relit la vue
par l'API. Le contrôle d'accès du contenu reste ainsi à un seul endroit, et un message perdu ou reçu
deux fois ne fait pas de dégât. Le signal ne porte ni titre, ni contenu, ni identifiant d'un document
que son destinataire ne voit pas. Lors d'un retrait, il dit seulement que la vue a changé.

## Le transport

SignalR porte le canal. Il fait partie d'ASP.NET Core et sait utiliser trois transports : WebSocket,
Server-Sent Events (SSE) et long-polling. Le transport retenu est SSE, tant que le flux est
descendant : c'est une réponse HTTP qui reste ouverte. WebSocket ne se justifie que si les joueurs envoient un jour des
messages par le canal.

Trois réglages du projet comptent :

- L'endpoint du flux désactive le délai maximal des requêtes, de cinq minutes par défaut, avec
  `[DisableRequestTimeout]` ([délais](request-pipeline.md#body-size-and-timeouts)).
- Le relais `src/Web/apps/App/nginx.conf` ne transmet pas les en-têtes `Upgrade` et `Connection` que
  demande WebSocket. Il coupe aussi une réponse muette pendant 60 secondes, la valeur par défaut de
  nginx. L'intervalle entre deux messages de maintien reste donc plus court que le plus petit délai
  d'inactivité du chemin, et aussi long qu'il le permet pour limiter le trafic. Le délai d'attente du
  client reste plus long que cet intervalle.
- Le même relais garde les réponses en tampon, la valeur par défaut de nginx, ce qui peut retenir les
  messages. La route du flux doit le désactiver (`proxy_buffering off`), ou l'API envoyer
  `X-Accel-Buffering: no`. À vérifier quand le canal existera.

## Le jeton et le navigateur

Le jeton d'un membre ou d'un invité ne figure jamais dans une URL : une URL finit dans l'historique,
dans les journaux des proxys et dans les liens copiés.

**Cette règle et SSE ne vont pas ensemble sans précaution.** Dans un navigateur, `EventSource` et
`WebSocket` ne savent pas envoyer l'en-tête `Authorization`. Le client JavaScript de SignalR met alors
le jeton dans le paramètre `access_token` de l'URL. Le journal du template
[n'écrit pas la chaîne de requête](request-pipeline.md#request-logging), mais un proxy placé devant
peut l'écrire.

| Issue | Intérêt | Limite |
|---|---|---|
| Cookie de même origine, `HttpOnly`, limité au canal | `EventSource` et `WebSocket` l'envoient seuls | Il faut une défense contre les requêtes intersites. Impossible depuis une autre origine : [CORS](request-pipeline.md#cors-and-security-headers) refuse les cookies |
| Flux SSE lu avec `fetch` | L'en-tête `Authorization` passe, comme pour l'API | Sort du client SignalR : la reconnexion est à écrire |
| Long-polling de SignalR | L'en-tête `Authorization` passe, sans rien ajouter | Déroge au transport retenu. Davantage de requêtes, donc un coût et une limite de débit à surveiller |
| Ticket à usage unique et de très courte durée | Fonctionne avec tous les transports | Il figure dans l'URL. Le client doit en demander un à chaque reconnexion |

**Le choix est la première issue**, prévue et pas encore codée : un cookie `HttpOnly`, limité au canal, de même
origine que l'app. Elle convient le mieux à SignalR avec SSE, car chaque app appelle l'API par un relais de sa propre
origine. Contre les requêtes intersites, le serveur contrôle l'origine de chaque ouverture du canal et refuse toute
autre que la sienne. Si le canal ne s'ouvre pas, la [relecture périodique](#les-messages-perdus) prend le relais. Dans
tous les cas, le canal n'accepte pas `access_token` dans l'URL.

Le jeton d'un lien d'invitation est autre chose : chaque personne l'emploie une fois, à son entrée, et le même lien
sert à plusieurs personnes. Il n'ouvre jamais le canal.

## Qui reçoit quoi

1. **À la connexion**, le serveur vérifie que l'appelant a accès à la session, par `ISpaceAccess`. Un
   invité ne se connecte qu'à la sienne. Sinon, la réponse est `404`.
2. **À chaque envoi**, il reprend la décision pour chaque destinataire : son accès d'abord, puis la
   visibilité du document. Il n'envoie rien à un groupe « tout l'espace » sans ce contrôle.
3. **Si l'accès a disparu**, il n'envoie rien et ferme la connexion.

Le droit vérifié à la connexion ne suffit pas : une connexion dure des heures, et l'accès peut être
retiré entre-temps. Garder la réponse en mémoire aurait le même défaut.

Le partage d'un document vaut pour tous les joueurs de l'espace (RB-08-04), mais la fiche d'un
personnage, elle, dépend du destinataire. Le contrôle par personne est donc nécessaire dès le MVP.

## La séquence

```mermaid
sequenceDiagram
    actor J as Joueur (membre ou invité)
    actor MJ
    participant API
    participant C as Canal temps réel
    participant S as Port ISpaceAccess (spaces)

    J->>C: Ouvrir le canal de la session, avec son cookie
    C->>S: Accès à l'espace et à la session ?
    alt Pas d'accès
        C-->>J: 404
    else Accès valide
        C-->>J: Connexion ouverte
        J->>API: Lire la vue joueur
        API-->>J: État courant
    end

    MJ->>API: Partager un document
    API->>API: Enregistrer (commit)
    API-->>MJ: Succès
    API->>C: Événement : la visibilité a changé
    loop Pour chaque connexion
        C->>S: Accès toujours valide ?
        alt Accès valide et changement qui le concerne
            C-->>J: Signal : la vue a changé
            J->>API: Relire la vue joueur
            API-->>J: Documents visibles pour ce joueur
        else Changement qui ne le concerne pas
            C->>C: Ne rien envoyer
        else Accès retiré
            C--xJ: Fermer la connexion
        end
    end

    MJ->>API: Clore la session
    API->>C: Événement : session close
    C-->>J: Signal de fin
    C--xJ: Fermer toutes les connexions
```

## Les messages perdus

Un événement part après le commit, en mémoire et au plus une fois
([événements sans outbox](../decisions/0002-events-after-commit-without-an-outbox.md)). Un arrêt du
serveur ou une coupure du réseau peut donc perdre un signal. Le canal accélère l'affichage, il ne le
garantit pas :

- Le client lit la vue joueur après chaque connexion et chaque reconnexion.
- Il la relit aussi à intervalle régulier, pour rattraper un signal perdu sans coupure.
- Un document retiré qui resterait affiché est déjà refusé par l'API.

Une panne du canal n'interrompt pas la session : le MJ continue de partager par l'API (NFR-PERF-03,
dans [les exigences](../reference/exigences.md)).

## La fermeture

| Cause | Effet |
|---|---|
| Fin de la session | Toutes ses connexions sont fermées, y compris celles des invités encore dans leurs 24 heures de grâce |
| Accès invité révoqué ou expiré, membre retiré | Rien n'est plus envoyé, et la connexion est coupée |
| Session du compte terminée, ou jeton expiré | La connexion est fermée ; le client s'identifie de nouveau |
| Espace mis en corbeille | Comme une perte d'accès |

La révocation déclenche la coupure immédiate par un événement. Comme un événement peut se perdre, deux
contrôles le complètent : celui de chaque envoi, et un passage régulier qui ferme les connexions dont
l'accès n'est plus valide. Ce passage ferme aussi celles d'une session close dont l'événement s'est
perdu.

Le template vérifie qu'une session de compte est vivante à chaque requête. Un flux ouvert n'est qu'une
seule requête : le canal doit refaire ce contrôle lui-même.

## Une ou plusieurs instances

Au MVP, l'API tourne en une seule instance. Deux mécanismes manquent pour en ajouter une :

- **L'affinité.** SignalR ouvre une connexion SSE ou long-polling en plusieurs requêtes, qui doivent
  toutes atteindre la même instance. Seul WebSocket s'en passe, si la négociation est sautée.
- **Un relais entre instances.** Une instance ne connaît que ses propres connexions, et les événements
  restent dans le processus. Il faut un relais commun, par exemple Redis, absent du projet.

Si un worker est ajouté un jour, il sera un processus à part : un événement levé par un de ses jobs
n'atteindra pas les connexions de l'API. [Le déploiement](../guides/deployment.md#several-instances)
liste les autres effets de plusieurs instances.

## Le coût et le repli

Chaque connexion ouverte occupe de la mémoire et une connexion réseau pendant toute la séance, souvent
plusieurs heures. Le repli consiste à fermer le canal et à laisser le client relire la vue à
intervalle régulier. Les droits ne changent pas, seul le délai d'affichage augmente.

Deux points à prévoir :

- Les joueurs d'une même table partagent souvent une adresse, et
  [la limite de débit](request-pipeline.md#rate-limiting) compte par adresse. Les reconnexions et les
  relectures de toute la table s'additionnent.
- En HTTP/1.1, un navigateur ouvre au plus six connexions par origine. Plusieurs onglets avec chacun
  un flux SSE peuvent bloquer l'app.

## Les cas à tester

| Cas | Attendu |
|---|---|
| Connexion d'un non-membre, ou d'un invité à une autre session | `404` |
| Connexion avec le jeton dans l'URL | Refusée |
| Connexion demandée depuis une autre origine | Refusée, même avec un cookie valide |
| Partage d'un document | Chaque joueur connecté reçoit le signal, et sa relecture montre le document |
| Retrait du partage | Le signal part sans identifiant ni titre, et la relecture ne montre plus le document |
| Document `GM_ONLY` épinglé | Rien n'est envoyé aux joueurs |
| Fiche `GM_ONLY` modifiée | Seul le joueur associé reçoit le signal |
| Accès invité révoqué pendant la session | La connexion est coupée, aucun envoi ne suit |
| Même cas, événement de révocation perdu | Aucun envoi ne suit, et le passage régulier coupe la connexion |
| Fin de la session | Toutes les connexions sont fermées |

La CI peut vérifier que le repli se déclenche sur une valeur simulée. Elle ne peut pas vérifier le
coût réel d'une longue séance.

## Ce qui reste à décider

- **Le repli** : la mesure du coût, le seuil, qui le détecte et comment on revient au canal. Le coût se
  mesure par session concurrente, et le seuil est un réglage de l'API, pas une valeur dans une page.
- **Les intervalles** : le maintien de la connexion, la relecture de la vue et le passage qui ferme les
  connexions sans accès.
- **L'emplacement du code** : dans la feature sessions, ou dans un module d'infrastructure à part.
- **Le passage à plusieurs instances** : à quel moment, et avec quel relais.
