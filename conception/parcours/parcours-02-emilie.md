# Parcours bout-en-bout — Émilie, MJ improvisatrice, capture en séance

> Objet : vérifier les coutures inter-UC sur le parcours propre à Émilie.
> Renvoi : [README](README.md) · [Fiche persona](../decouverte/personas/persona-02-emilie.md)

**Sommaire**

- [Présentation du parcours](#présentation-du-parcours)
- [Étape 1 — Démarrage sans compte et création d'une campagne minimale](#étape-1--démarrage-sans-compte-et-création-dune-campagne-minimale)
- [Étape 2 — Configuration minimale des dossiers (ou absence de configuration)](#étape-2--configuration-minimale-des-dossiers-ou-absence-de-configuration)
- [Étape 3 — Lancement de session improvisée](#étape-3--lancement-de-session-improvisée)
- [Étape 4 — Capture à la volée pendant la séance](#étape-4--capture-à-la-volée-pendant-la-séance)
- [Étape 5 — Fermeture de session et notes rétroactives](#étape-5--fermeture-de-session-et-notes-rétroactives)
- [Étape 6 — Rangement et enrichissement a posteriori](#étape-6--rangement-et-enrichissement-a-posteriori)
- [Étape 7 — Création de compte pour partager avec les joueurs](#étape-7--création-de-compte-pour-partager-avec-les-joueurs)
- [Étape 8 — Session suivante avec partage joueurs](#étape-8--session-suivante-avec-partage-joueurs)
- [Points de friction propres à Émilie](#points-de-friction-propres-à-émilie)
- [Table récapitulative des coutures](#table-récapitulative-des-coutures)

---

## Présentation du parcours

Émilie ne prépare presque rien avant une session. Sa philosophie — et celle des systèmes qu'elle joue — veut que le
contenu émerge à la table avec ses joueurs. Sa douleur principale n'est pas la préparation : c'est la capture pendant
la séance. Un PNJ inventé à la volée, noté sur un index card, perdu six mois plus tard.

Ce parcours couvre son entrée dans l'outil, son moment central d'usage (la séance comme lieu de création), et le rangement a posteriori. Il ne commence pas par une phase de préparation dense — c'est délibéré. L'outil doit lui prouver sa valeur sur la capture et la session avant tout.

Le parcours suppose qu'Émilie démarre en mode local (sans compte), et crée son compte lorsque le besoin de partager
avec ses joueurs apparaît — ce qui correspond au déclencheur naturel de UC-10.

---

## Étape 1 — Démarrage sans compte et création d'une campagne minimale

**UC porteurs :** UC-01, UC-02 | **UJ porteur :** UJ-UC-01

### Ce qu'Émilie cherche à faire

Ouvrir l'outil, commencer immédiatement, sans remplir de formulaire. Elle a une session dans deux heures.

### Comportements observables

- L'accueil propose deux options équivalentes, et un message court y dit que, sans compte, les données restent dans ce
  navigateur. Émilie choisit « Commencer sans compte ».
- Elle atterrit dans son **espace personnel** — le conteneur par défaut disponible dès le mode local (UC-01), sans
  qu'aucune campagne n'existe encore. Elle pourrait y capturer du contenu directement.
- Elle décide de créer un espace de jeu pour sa session du soir, un acte distinct et optionnel (UC-02) : elle saisit
  un nom (« Ironsworn — Fer et Cendres »), laisse le reste vide, valide.
- La campagne est créée avec quatre dossiers de départ : Personnages, Joueurs, Scénarios, Notes.
- Les fonctionnalités de partage avec les joueurs sont visibles mais désactivées.

### État laissé

- Mode local actif : aucun `User` instancié, données dans le stockage local du navigateur.
- Un **espace personnel** (`SpaceType.PERSONAL`) préexiste comme conteneur par défaut, avec son seul dossier virtuel « Non classés ». En mode local, il n'a pas de propriétaire : Émilie le devient à la migration (RB-01-18).
- Une `Campagne` existe, avec ses quatre dossiers de départ et son dossier virtuel « Non classés ».
- Une `SessionViewConfig` est créée une fois les dossiers de départ en place (RB-06-07).

### Couture vers l'étape 2

UC-05 demande une campagne dont Émilie est la propriétaire. C'est le cas, et les dossiers de départ existent dès la
création (UC-05 A6).

**Couture continue.**

---

## Étape 2 — Configuration minimale des dossiers (ou absence de configuration)

**UC porteur :** UC-05

### Ce qu'Émilie cherche à faire

Émilie joue Ironsworn : les entités centrales sont les serments, les liens et les personnages. Les dossiers par défaut (Personnages, Joueurs, Scénarios, Notes) sont approximativement utiles. Elle ne reconfigure pas à fond — au mieux, elle renomme « Scénarios » en « Serments » ou crée un dossier « Liens ». Plus probablement, elle démarre sans configuration et improvise.

Son attente est que ça marche sans rien configurer. Les dossiers de départ suffisent pour cela.

### Comportements observables

- Émilie peut renommer un dossier de départ si elle le souhaite (ex. : « Personnages » → « Liens »). L'opération est en ligne, sans confirmation (UC-05 A1).
- Si elle ne fait rien, les dossiers par défaut sont disponibles.
- La `SessionViewConfig` existe, avec les dossiers de départ dans leur ordre (RB-06-07) — la vue session affichera un
  message d'invitation à configurer les panneaux à la première session (UC-06).

### État laissé

- La structure de dossiers est en place — modifiée ou non.
- La `SessionViewConfig` existe, au moins avec les dossiers de départ.
- Aucun `Document` n'a encore été créé (Émilie ne prépare pas).

### Couture vers l'étape 3

UC-06 demande un espace partagé dont Émilie est le MJ, avec ou sans compte. C'est le cas.

**Couture continue.**

---

## Étape 3 — Lancement de session improvisée

**UC porteur :** UC-06 | **UJ porteur :** UJ-UC-06

### Ce qu'Émilie cherche à faire

Lancer rapidement. Elle ne sélectionne pas de scénario — il n'y en a pas. Elle veut ouvrir un tableau de bord et commencer à jouer.

### Comportements observables

- Émilie clique « Lancer une session » depuis la vue campagne.
- Elle saisit un titre (ex. : « Séance 1 »), laisse le champ scénario vide (`scenarioId = null`).
- La `Session` est créée directement en `LIVE` (UC-06).
- La vue session s'ouvre. Les panneaux sont ceux de `SessionViewConfig` — si Émilie n'y a pas touché, les dossiers de
  départ s'affichent avec un message d'invitation à configurer (UJ-UC-06).
- Émilie ne reconfigure pas les panneaux — elle s'en désintéresse et cherche immédiatement la zone de notes de session.

### État laissé

- Une `Session` existe en état `LIVE` dans la campagne.
- `pinnedDocumentIds` est vide.
- `sessionNoteIds` est vide.

### Couture vers l'étape 4

UC-07 demande une session `LIVE` ou `CLOSED`, et Émilie comme MJ, avec ou sans compte. La session est `LIVE`.

**Couture continue.**

---

## Étape 4 — Capture à la volée pendant la séance

**UC porteur :** UC-07 | **UJ porteur :** UJ-UC-07

### Ce qu'Émilie cherche à faire

C'est le moment central de son usage. Ses joueurs décident d'interroger un passant anonyme qu'elle n'a pas préparé. Elle a deux secondes. Elle crée le PNJ maintenant.

### Comportements observables

- Émilie clique sur « Créer » dans la barre de la vue session.
- Le panneau de création rapide s'ouvre. Un seul champ obligatoire, le titre, et un choix de type à côté.
- Elle choisit le type PNJ, saisit « Marchand de soie », valide.
- Le `Document` est créé avec `visibility = GM_ONLY`, lié à la campagne, placé dans le dossier Personnages.
- Il est automatiquement épinglé dans `pinnedDocumentIds` de la session (RB-06-17).
- Émilie continue la partie sans avoir quitté le contexte de session.
- Elle répète cette opération autant de fois que nécessaire — PNJ, lieux, notes.
- Elle crée aussi des notes de session via la zone de saisie libre de la vue session (UC-06), avec `visibility = GM_ONLY` par défaut.

### Comportement de la note de session (UC-06)

La zone de notes de session est distincte du panneau de création rapide UC-07. Une note de session est un `Document` de type `LIVE_NOTE`, référencée dans `sessionNoteIds`. Visibilité par défaut : `GM_ONLY`. Avec un compte, Émilie pourrait rendre certaines notes visibles aux joueurs. En mode local, le partage est visible mais désactivé (RB-01-07), et aucun joueur ne peut accéder à la session.

### État laissé

- Plusieurs `Document` créés, liés à la campagne, dans leurs dossiers respectifs.
- Des `LIVE_NOTE` créées, référencées dans `sessionNoteIds` de la session.
- La session est toujours en `LIVE`.
- Émilie est toujours en mode local.

### Couture vers l'étape 5

Le MJ clique « Terminer la session ». La `Session` passe en `CLOSED`. Le MJ peut ajouter des notes rétroactives sur
une session `CLOSED` (UC-06).

**Couture continue.**

---

## Étape 5 — Fermeture de session et notes rétroactives

**UC porteur :** UC-06 | **UJ porteur :** UJ-UC-06

### Ce qu'Émilie cherche à faire

La session vient de se terminer. Elle clôt la session. Elle peut ajouter des notes rétroactives — ce qu'elle a oublié de capturer pendant la partie. Émilie peut aussi créer un élément à la volée depuis une session `CLOSED` (UC-07 A5).

### Comportements observables

- Émilie clique « Terminer la session ». La `Session` passe en `CLOSED`.
- Elle peut ajouter des notes rétroactives sur la session `CLOSED` (UC-06).
- Elle peut créer des documents à la volée depuis la session `CLOSED` (UC-07 A5).
- Elle peut ajouter un résumé narratif libre (`summary`), modifiable uniquement en `CLOSED`.
- La transition vers `ARCHIVED` est irréversible — Émilie ne l'effectue pas forcément immédiatement.

### État laissé

- La `Session` est en état `CLOSED`.
- Des `LIVE_NOTE` supplémentaires ont pu être créées rétroactivement.
- Des `Document` supplémentaires ont pu être créés à la volée depuis la session `CLOSED`.
- Le `summary` a pu être renseigné.

### Couture vers l'étape 6

UC-04 demande un espace dont Émilie est le MJ. Elle y retrouve et enrichit les documents créés à la volée.

**Couture continue.**

---

## Étape 6 — Rangement et enrichissement a posteriori

**UC porteur :** UC-04

### Ce qu'Émilie cherche à faire

Après la session, Émilie retrouve les documents créés à la volée. Certains ne sont que des titres. Elle peut les enrichir, les déplacer, les lier entre eux. C'est le rangement après coup — distinct de la préparation en amont.

### Comportements observables

- Les `Document` créés à la volée pendant la session sont accessibles depuis la bibliothèque de contenu, dans leurs dossiers (ou dans « Non classés » si le dossier d'accueil n'a pas été résolu).
- Émilie peut enrichir le corps d'un document en ajoutant des blocs libres.
- Elle peut lier des documents entre eux (`DocumentLink`) — ex. : relier le PNJ « Marchand de soie » à un lieu.
- Elle peut déplacer des documents vers un autre dossier (UC-05).
- En mode local, elle ne peut pas partager un document : l'action est désactivée (RB-01-07).

### État laissé

- Les `Document` sont enrichis, classés, liés.
- La campagne garde le contenu né pendant la session, réorganisé selon les besoins d'Émilie.

### Couture vers l'étape 7

Émilie veut partager des documents avec ses joueurs à la prochaine session. UC-08 demande que des joueurs puissent
entrer dans l'espace ou la session. En mode local, personne ne le peut : le partage exige un compte (RB-01-06).

**Couture conditionnelle : UC-10 s'intercale avant UC-08.** Émilie crée son compte, migre sa campagne avec tout son
historique, puis invite ses joueurs. Voir la couture C7.

---

## Étape 7 — Création de compte pour partager avec les joueurs

**UC porteur :** UC-10 | **UJ porteur :** UJ-UC-10

### Ce qu'Émilie cherche à faire

Elle veut inviter ses joueurs pour la prochaine session. Elle tente de cliquer sur « Partager » ou « Inviter des
joueurs » — l'action est désactivée avec un appel à l'action vers la création de compte (RB-01-06).

### Comportements observables

- Émilie clique sur le CTA « Créer un compte ».
- Elle renseigne e-mail et mot de passe, atteste avoir 16 ans ou plus (R-ACC-03), saisit le code reçu par e-mail, puis
  choisit son nom d'affichage. Son compte est créé, gratuit.
- La **confirmation de migration** lui présente les campagnes locales détectées (titres, volume, date) avec leur
  historique de session (sessions terminées, notes de session, documents épinglés, résumés).
- Si une session est encore en `LIVE`, l'écran lui signale qu'elle doit être clôturée avant migration — Émilie a déjà
  clôturé la session à l'étape 5, cette condition est satisfaite.
- Émilie confirme. La migration démarre, espace par espace, tout-ou-rien.
- Après migration : ses campagnes et tout leur historique de session sont en ligne. La `SessionViewConfig`
  ne suit pas : elle se refait. La copie locale de chaque espace confirmé est effacée, ce que l'écran annonce avant
  (R-LOC-37).

### État laissé

- Émilie est `User` authentifiée, avec un compte gratuit.
- Ses campagnes sont en ligne.
- Tout l'historique de session (sessions terminées, notes de session, documents épinglés, résumés) a migré intégralement.
- Partage avec les joueurs (UC-08) et accès joueur (UC-09) sont accessibles.

### Couture vers l'étape 8

UC-08 et UC-09 demandent un MJ avec un compte, et un lien. Le compte existe ; Émilie crée le lien de session à l'étape
suivante, dans la vue session.

**Couture continue.**

---

## Étape 8 — Session suivante avec partage joueurs

**UC porteurs :** UC-06, UC-07, UC-08, UC-09

### Ce qu'Émilie cherche à faire

Même pratique que l'étape 3-4, mais maintenant avec ses joueurs connectés. Elle lance une nouvelle session sans scénario, capture à la volée, et partage certaines informations avec ses joueurs en direct.

### Comportements observables

- Émilie lance une nouvelle session (`Session` créée en `LIVE`).
- Depuis la vue session, elle génère un lien de session ponctuel (UC-09). Chaque personne qui l'ouvre reçoit son
  propre `GuestAccess` (R-SPA-28).
- Elle partage ce lien avec ses joueurs (Discord, message).
- Ses joueurs cliquent sur le lien, saisissent un nom d'affichage, accèdent à la vue session joueur (UC-09).
- En session, Émilie capture à la volée comme à l'étape 4.
- Elle peut basculer certaines notes de session en `PUBLIC` pour les rendre visibles aux joueurs — cette fois, les joueurs les voient immédiatement dans leur vue joueur.
- Limite compte `FREE` : 6 joueurs par session maximum (RB-09-21).

### État laissé

- Une `Session` `LIVE` avec des `GuestAccess` actifs.
- Des `Document` créés à la volée, épinglés dans la session.
- Des `LIVE_NOTE` avec `visibility = PUBLIC` visibles par les joueurs.

---

## Points de friction propres à Émilie

Ces points viennent de la [fiche persona](../decouverte/personas/persona-02-emilie.md), de UJ-UC-06 et de UJ-UC-07.

1. **Zone de saisie des notes de session non visible** : Émilie n'utilise pas les panneaux de dossiers — elle cherche
   directement la zone de notes. Des panneaux qui occuperaient tout l'écran la masqueraient. C'est la raison d'AR-04 :
   la zone de notes est [toujours visible](../../docs/reference/interface.md#ar-04--vue-session-épurée-par-défaut).

2. **Formulaire de création trop chargé** : si le panneau de création rapide (UC-07) demande plusieurs champs, Émilie
   l'abandonne. Le titre est le seul obligatoire ; le choix du type est à côté.

3. **Rangement a posteriori difficile** : les documents créés à la volée atterrissent dans leur dossier d'accueil ou
   dans « Non classés ». Émilie les retrouve en cherchant, mais sans vue « Récemment créés » ou filtre « Créés en
   session », le rangement est fastidieux.

4. **Rejet de l'outil si perçu comme outil de préparation** : la fiche persona indique explicitement qu'Émilie lira « préparer une campagne » et aura l'impression que l'outil n'est pas fait pour elle. La valeur doit lui être prouvée sur la capture en séance.

5. **Sessions en cours au moment de la migration** : si Émilie crée son compte depuis une session ouverte, la
   confirmation de migration lui signale qu'elle doit la clôturer. La clarté de ce message est critique pour éviter
   une friction à la conversion.

---

## Table récapitulative des coutures

| # | Couture | Étapes | Statut | Détail |
|---|---|---|---|---|
| C1 | Mode local → création de campagne | 1 → 2 | **Continue** | UC-02 précondition = application accessible avec ou sans compte. UC-05 A6 crée les dossiers de départ à la création. |
| C2 | Campagne créée → configuration dossiers | 1 → 2 | **Continue** | UC-05 précondition = campagne existante + MJ propriétaire. Satisfait dès la création. |
| C3 | Dossiers configurés → lancement de session | 2 → 3 | **Continue** | UC-06 précondition = campagne existante + MJ authentifié ou en mode local. Les deux chemins sont couverts explicitement. |
| C4 | Session LIVE → création à la volée | 3 → 4 | **Continue** | UC-07 précondition = session en LIVE ou CLOSED + MJ propriétaire ou en mode local. Satisfait. |
| C5 | Session LIVE → clôture | 4 → 5 | **Continue** | Le MJ clique « Terminer », et la session passe en CLOSED (UC-06). Il peut ajouter des notes rétroactives et créer des éléments à la volée en CLOSED. |
| C6 | Session CLOSED → enrichissement bibliothèque | 5 → 6 | **Continue** | UC-04 précondition = campagne existante + MJ y ayant accès. Satisfait en mode local. Les documents créés à la volée sont accessibles depuis la bibliothèque de contenu. |
| C7 | Enrichissement bibliothèque → partage joueurs | 6 → 7 | **Continue** | UC-08 demande un MJ avec un compte. UC-10 s'intercale : la tentative de partage mène à la création du compte, la migration emporte l'historique, puis Émilie invite ses joueurs (UJ-UC-01, UJ-UC-10). |
| C8 | Passage au compte → session avec joueurs | 7 → 8 | **Continue** | UC-08 et UC-09 préconditions satisfaites après UC-10. L'historique de session migre intégralement (UC-10). La `SessionViewConfig` est recréée. |
| C9 | Capture à la volée → vue joueur (partage) | 4 (mode local) | **Continue (limitation)** | En mode local, le partage est désactivé (RB-01-07) : aucune note ne devient `PUBLIC`, et aucun `GuestAccess` ne peut exister. C'est une limite du mode local, pas une rupture. |
