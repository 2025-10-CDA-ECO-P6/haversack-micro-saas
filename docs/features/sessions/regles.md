---
type: feature
title: "Sessions : règles"
description: Ce que la feature sessions permet, refuse et garantit, règle par règle.
---

# Sessions : règles

Une règle vit dans la feature qui modifie la donnée. Cette page tient celles de la session elle-même ; la
[dernière section](#règles-tenues-ailleurs) dit où sont les autres. Les identifiants `R-SES-NN` désignent
les règles du domaine que les stories n'avaient pas numérotées. Rien n'est codé : tout est « à coder ».

## Cycle de vie

| Règle | Énoncé | Source | État |
|---|---|---|---|
| RB-06-01 | Le titre d'une session est obligatoire. Un titre fait d'espaces est refusé. | US-06-01 | à coder |
| RB-06-02 | Une session est créée directement en `LIVE`. Il n'y a pas d'état « prévue ». | US-06-01 | à coder |
| RB-06-03 | Le scénario est facultatif. | US-06-01 | à coder |
| RB-06-18 | Le passage de `LIVE` à `CLOSED` est irréversible. | US-06-06 | à coder |
| RB-06-19 | En `CLOSED`, le MJ peut ajouter des notes de session. Les joueurs ne le peuvent pas. | US-06-06, US-06-10 | à coder |
| RB-06-20 | Le passage de `CLOSED` à `ARCHIVED` est irréversible. Une session `ARCHIVED` refuse toute modification. | US-06-06, US-06-10 | à coder |
| RB-06-21 | Les états se suivent dans un seul sens : `LIVE`, `CLOSED`, `ARCHIVED`. | US-06-06 | à coder |
| RB-06-29 | Une interruption technique ne change pas l'état : la session reste `LIVE`. | US-06-09 | à coder |
| RB-06-30 | Le MJ peut retrouver une session `LIVE` et la reprendre. | US-06-09 | à coder |
| R-SES-32 | Une session `LIVE` se termine d'elle-même 24 heures après la dernière action du MJ, comme si le MJ l'avait terminée. La vue le lui dit, tant que la session est `CLOSED`. En mode local, cela se fait à l'ouverture de l'application, et la date de fin notée est celle de la dernière action, plus 24 heures. | Décision de décembre 2026 | à coder |
| R-SES-33 | Le MJ peut corriger le titre d'une session en `LIVE` et en `CLOSED`. Une session ne se supprime pas au MVP : lancée par erreur, elle se termine, puis s'archive. | Décision de décembre 2026 | à coder |
| R-SES-01 | Une session n'existe que dans un espace partagé. Un espace personnel n'en a pas. | Domaine | à coder |
| R-SES-02 | Un espace a au plus une session `LIVE`. En lancer une deuxième est refusé. | Domaine | à coder |
| R-SES-03 | Seul le MJ lance, conduit, termine et archive une session. Seule exception : la fin automatique (R-SES-32). | UC-06, domaine | à coder |
| R-SES-04 | Le résumé ne s'écrit qu'en `CLOSED`. Il peut rester vide. Seul le MJ le lit : pour les joueurs, il partage un document (UC-08 A4). | UC-06 E3, domaine | à coder |
| R-SES-05 | Seul le geste du MJ archive une session. Ni un délai, ni l'archivage de l'espace ne le font, et désarchiver l'espace ne change rien non plus. | UC-06 A7, domaine | à coder |
| R-SES-06 | Dans un espace archivé, une session se lit et refuse toute écriture. Un espace qui a une session `LIVE` ne peut pas être archivé. | UC-02, domaine | à coder |

Pour R-SES-32, une « action du MJ » change la session ou ce que ses joueurs lisent : lancer la session, écrire ou
modifier une de ses notes, créer à la volée, épingler ou retirer des épinglés, partager un document ou retirer un
partage, corriger le titre. Une note ou un partage changé dans la bibliothèque compte aussi : elle prévient la
feature sessions par un événement. Regarder l'écran ou le laisser ouvert n'en est pas une. Une partie étalée sur un
week-end n'est donc pas coupée, tant que le MJ agit au moins une fois par jour.

R-SES-32 protège aussi les invités : leurs accès et leurs données ont une fin, même si le MJ oublie la sienne.

R-SES-05 a deux raisons. L'archivage d'un espace se défait, celui d'une session non : lier les deux figerait
des sessions pour toujours. Et l'espace archivé bloque déjà l'écriture, sans toucher à ses sessions.

## Configuration de la vue

| Règle | Énoncé | Source | État |
|---|---|---|---|
| RB-06-05 | La configuration s'enregistre d'elle-même à chaque changement. | US-06-02 | à coder |
| RB-06-06 | Elle appartient à l'espace : toutes ses sessions la partagent. | US-06-02 | à coder |
| RB-06-07 | Si elle n'existe pas encore, elle est créée avec les dossiers de départ de l'espace, dans leur ordre. | US-06-02 | à coder |
| RB-06-07b | La vue s'ouvre en mode configuration sans session. Aucune session n'est alors créée. | US-06-02 | à coder |
| R-SES-07 | Un espace partagé a une seule configuration. Un espace personnel n'en a pas. | Domaine | à coder |
| R-SES-08 | Un panneau montre un dossier du même espace, jamais « Non classés ». | Domaine | à coder |
| R-SES-09 | Configurer pendant une session `LIVE` ne l'interrompt pas et ne change pas son état. | US-06-02 | à coder |
| R-SES-10 | Seul le MJ lit et change la configuration. Pour un joueur ou un invité, elle est introuvable. | AR-03 | à coder |
| R-SES-11 | Supprimer un dossier retire son panneau. Ses documents sont déplacés, donc ils restent épinglés. | Domaine | à coder |

## Panneaux et épinglés

| Règle | Énoncé | Source | État |
|---|---|---|---|
| RB-06-10 | La vue session lit le contenu de l'espace. Elle ne le modifie pas elle-même. | US-06-03 | à coder |
| RB-06-15 | Épingler un document ne le modifie pas. | US-06-05 | à coder |
| RB-06-16 | Un document retiré des épinglés reste dans l'espace. | US-06-05 | à coder |
| RB-06-17 | En `LIVE` seulement, un document durable créé à la volée ou partagé depuis la vue session s'épingle de lui-même. Une note de session n'est jamais épinglée, même à la main : le serveur le refuse, et l'écran ne le propose pas. | US-06-05, décision de décembre 2026 | à coder |
| RB-08-09 | Partager depuis la vue session est le même partage que depuis l'espace. | US-08-03 | à coder |
| RB-08-10 | Un document partagé depuis la vue session s'ajoute aux épinglés selon RB-06-17. | US-08-03 | à coder |
| RB-08-11 | En `CLOSED`, cet ajout n'a pas lieu (RB-06-17). | US-08-03 | à coder |
| RB-08-08b | Un document épinglé dont on retire le partage reste épinglé, visible du MJ seul. | US-08-02 | à coder |
| RB-08-08c | Épingler et partager sont indépendants : retirer l'un ne retire pas l'autre. | US-08-02 | à coder |
| R-SES-12 | Le MJ épingle et retire à la main en `LIVE` et en `CLOSED`, sauf une note de session (RB-06-17). | UC-07, domaine | à coder |
| R-SES-13 | Épingler deux fois le même document ne change rien. | Domaine | à coder |
| R-SES-14 | Épingler ne partage pas. Un joueur ne voit un épinglé que s'il a le droit de le lire. | UC-06, AR-12 | à coder |
| R-SES-15 | Un document en corbeille disparaît des épinglés à l'écran, et y revient s'il est restauré. La référence n'est effacée qu'avec le document. | Corbeille de 30 jours | à coder |

## Notes de session

| Règle | Énoncé | Source | État |
|---|---|---|---|
| RB-06-11 | Une note de session du MJ est privée MJ à sa création. | US-06-04 | à coder |
| RB-06-12 | Le MJ peut la rendre visible par les joueurs. | US-06-04 | à coder |
| RB-06-13 | Une note rendue visible apparaît aussitôt chez les joueurs connectés. | US-06-04 | à coder |
| RB-06-14 | Si le réseau tombe, la saisie reste sur l'appareil et part au retour du réseau. | US-06-04 | à coder |
| R-SES-16 | Une note de session est un document rattaché à une session. Le rattachement est possible en `LIVE` et en `CLOSED`. | Domaine | à coder |
| R-SES-17 | Elle est rangée dans le dossier qui a le rôle `NOTES`, quel que soit son nom, ou dans « Non classés » si ce dossier n'existe plus. | Domaine | à coder |
| R-SES-34 | Ce que le MJ saisit dans la zone de notes est une note de session. Pour garder un document durable pendant la partie, il emploie la création à la volée (UC-07). L'application donne à cette note un titre tiré de la date (R-LIB-07) ; le MJ peut le changer. | Décision de décembre 2026 | à coder |
| R-SES-18 | La zone de notes montre celles de la session ouverte. Les notes des autres sessions se trouvent par la recherche. | US-UC-06 | à coder |
| R-SES-35 | Une note rattachée à une session `ARCHIVED` se lit, mais ne change plus, y compris depuis la bibliothèque : ni titre, ni texte, ni type, ni tags, ni liens, ni partage, ni mise en corbeille. Seul son dossier peut changer, sinon ce dossier ne pourrait plus être supprimé. Elle part seulement avec son espace ou son compte. Exception : une note déjà en corbeille au moment de l'archivage suit la corbeille. Elle se restaure pendant 30 jours, puis ne change plus, ou elle s'efface (R-SES-29). | Décision de décembre 2026 | à coder |

Si le MJ se déconnecte avant l'envoi d'une saisie (RB-06-14), la règle est celle de toute saisie : R-ACC-18, dans
[comptes](../comptes/regles.md).

## Création à la volée

| Règle | Énoncé | Source | État |
|---|---|---|---|
| RB-07-01 | Le titre est le seul champ obligatoire. Vide ou fait d'espaces, il est refusé. | US-07-01 | à coder |
| RB-07-02 | Le document est créé dans l'espace de la session. | US-07-01 | à coder |
| RB-07-03 | Il est privé MJ à sa création. | US-07-01 | à coder |
| RB-07-04 | Un document durable créé à la volée s'épingle selon RB-06-17, et le MJ peut le retirer. En `CLOSED`, il ne s'épingle qu'à la main. Une note de session se rattache à la session. | US-07-01 | à coder |
| RB-07-05 | La création à la volée est impossible depuis une session `ARCHIVED`. | US-07-01 | à coder |
| RB-07-06 | Elle est possible depuis une session `CLOSED`. | US-07-02 | à coder |
| RB-07-07 | Un document créé après la partie dure autant qu'un autre : l'archivage de la session ne l'efface pas. | US-07-02 | à coder |
| RB-07-08 | Comme RB-07-05, pour l'ajout après la partie. | US-07-02 | à coder |
| RB-07-09 | `Alt+N` ouvre la création rapide depuis la vue session (NFR-ACC-01). Le raccourci est à tester avec les navigateurs et les lecteurs d'écran. | US-07-01, décision de décembre 2026 | à coder |
| R-SES-19 | Le document va dans le premier dossier dont c'est le type par défaut, comme en RB-03-13 ; une note, dans celui qui a le rôle `NOTES`. Sinon, « Non classés ». Le nom du dossier ne compte pas (AR-20). | US-07-01 | à coder |

## Vue joueur

| Règle | Énoncé | Source | État |
|---|---|---|---|
| RB-06-04 | En mode local, il n'y a pas de vue joueur. | US-06-01 | à coder |
| RB-06-22 | La vue joueur demande une place de membre ou un accès invité. | US-06-07 | à coder |
| RB-12-06 | Un joueur associé à plusieurs personnages choisit celui dont la fiche s'affiche. | US-12-02 | à coder |
| RB-12-07 | Ce choix vaut pour la session en cours. Il ne change pas les associations faites par le MJ. | US-12-02 | à coder |
| RB-12-08 | Avec un seul personnage, aucun choix n'est demandé. | US-12-02 | à coder |
| RB-12-09 | Le joueur peut changer de personnage actif à tout moment. | US-12-02 | à coder |
| RB-12-10 | La fiche affichée est celle du personnage actif. | US-12-02 | à coder |
| R-SES-20 | Le personnage actif est un choix de l'écran : le serveur ne l'enregistre pas. Les droits viennent de tous les personnages associés, donc un document épinglé reste visible quel que soit ce choix. | US-UC-12 | à coder |
| RB-06-23 | Le joueur y voit les documents partagés, et la fiche de ses personnages (RB-12-01). Rien d'autre. | US-06-07 | à coder |
| RB-06-24 | Les notes de session privées MJ n'y figurent pas. | US-06-07 | à coder |
| RB-12-04 | Un accès à une session donne les documents `PUBLIC` de l'espace. Épingler un document n'y ajoute rien (R-SES-14). Il ne donne aucune autre session. | US-12-01, décision de décembre 2026 | à coder |
| RB-12-05 | Un membre lit tous les documents `PUBLIC` et toutes les sessions de l'espace. | US-12-01 | à coder |
| R-SES-21 | Dans la vue joueur, une session montre son titre, son état, ses dates et celles de ses notes que le joueur peut lire. Rien ne dit qu'un document est épinglé, ni à l'écran, ni dans la réponse du serveur. | Décision de décembre 2026 | à coder |
| R-SES-22 | Qui a deux accès garde le plus large : la place de membre l'emporte sur l'accès à une session. | US-UC-12 | à coder |
| R-SES-23 | Le nom de chaque joueur est visible du MJ dans la vue session. Deux joueurs peuvent porter le même : l'écran les distingue par un court suffixe. | US-09-01 | à coder |
| R-SES-24 | La vue joueur ne montre aucun dossier, ni à un membre, ni à un invité : c'est la structure du MJ. | AR-03 | à coder |
| R-SES-25 | Au MVP, un joueur ou un invité n'écrit rien. | Cadrage du MVP | à coder |

## Effets sur les autres features

| Règle | Énoncé | Source | État |
|---|---|---|---|
| R-SES-26 | Terminer une session lance le délai de 24 heures de ses accès invités (RB-09-01). La feature espaces tient ce délai. | Domaine | à coder |
| R-SES-27 | Atteindre un document par une session ne contourne rien : l'accès à l'espace et la visibilité sont vérifiés comme ailleurs. | [Accès aux espaces](../../architecture/acces-aux-espaces.md) | à coder |
| R-SES-37 | Après l'archivage d'une session, la zone des joueurs reste tant qu'un accès invité dure. Le MJ peut y révoquer un accès, et rien d'autre. La session ne change pas (RB-06-20) : l'accès appartient à la feature espaces. | Décision de décembre 2026 | à coder |

## Données et effacement

| Règle | Énoncé | Source | État |
|---|---|---|---|
| R-SES-28 | Quand un espace est effacé, après 30 jours de corbeille, ses sessions, leurs références et sa configuration le sont aussi. | Corbeille de 30 jours | à coder |
| R-SES-29 | Quand un document est effacé, ses références disparaissent : épinglés, notes rattachées, scénario joué. Cela vaut aussi pour une session `ARCHIVED`. | Domaine | à coder |
| R-SES-30 | Un compte supprimé emporte ses espaces, donc leurs sessions. Au MVP, le propriétaire est le seul à créer des sessions : aucune ne garde l'identifiant d'un compte disparu. | Suppression de compte | à coder |
| R-SES-31 | On peut constater qu'une session a vraiment servi, sans lire son contenu : elle a été ouverte, et le MJ y a fait au moins une action. La [matrice](../../../conception/vision/matrice-de-priorites.md#instrumentation-de-validation-du-mvp) dit quelles actions comptent ; ce ne sont pas celles de R-SES-32. | UC-06 | à coder |
| R-SES-36 | On peut constater qu'un partage a servi, sans dire par qui ni lire le contenu : un joueur a ouvert un document partagé. C'est l'activation « partage » de la [matrice](../../../conception/vision/matrice-de-priorites.md#instrumentation-de-validation-du-mvp). | Décision de décembre 2026 | à coder |

## Règles tenues ailleurs

| Règles | Feature |
|---|---|
| RB-06-08, RB-06-09, RB-06-25 ; RB-08-01 à RB-08-08 ; RB-12-01 | bibliothèque, dans [ses règles](../bibliotheque/regles.md) : qui lit quoi, et le partage |
| RB-09-01 à RB-09-13, RB-09-15 à RB-09-18, RB-09-20, RB-09-21 | espaces, dans [ses règles](../espaces/regles.md) : liens, accès invités, membres |

Les règles des notes du joueur attendent la fonction, [après le MVP](besoin.md#après-le-mvp).
