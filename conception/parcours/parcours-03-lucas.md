# Parcours bout-en-bout — Lucas, joueur réfractaire qui rejoint sans compte

> Objet : vérifier les coutures inter-UC sur le parcours de Lucas, du clic sur le lien de session jusqu'à la fin de vie de son accès invité et, éventuellement, son adhésion durable à la campagne.
> → [Index des parcours](README.md)
> → [Fiche persona](../decouverte/personas/persona-03-lucas.md)

> **Les notes du joueur viennent après le MVP** (Could Have, [matrice](../vision/matrice-de-priorites.md#notes-personnelles-joueur)).
> Au MVP, Lucas n'écrit rien : tout ce que ce parcours dit de ses notes, l'étape 3 comprise, décrit la suite.

**Sommaire**

- [Présentation du parcours](#présentation-du-parcours)
- [Étape 1 — Clic sur le lien, accès sans compte](#étape-1--clic-sur-le-lien-accès-sans-compte)
- [Étape 2 — Consulter ce que le MJ partage pendant la session](#étape-2--consulter-ce-que-le-mj-partage-pendant-la-session)
- [Étape 3 — Prendre des notes pendant la session](#étape-3--prendre-des-notes-pendant-la-session)
- [Étape 4 — Fin de vie de l'accès invité : expiration, sort des notes](#étape-4--fin-de-vie-de-laccès-invité--expiration-sort-des-notes)
- [Étape 5 (optionnelle) — Créer un compte, rejoindre la campagne durablement](#étape-5-optionnelle--créer-un-compte-rejoindre-la-campagne-durablement)
- [Points de friction propres à Lucas](#points-de-friction-propres-à-lucas)
- [Table récapitulative des coutures](#table-récapitulative-des-coutures)

---

## Présentation du parcours

Lucas, 22 ans, étudiant en informatique. Joueur depuis 3 ans, jamais MJ. Il a D&D Beyond pour sa fiche, Discord pour le groupe, un carnet pour ses notes. Son MJ lui envoie un lien "j'utilise un nouvel outil". Sa réaction par défaut est la résistance passive. Si la page lui demande de créer un compte, il ferme l'onglet. Si la page lui montre directement du contenu, il reste.

Le parcours de Lucas est celui du seul persona qui n'est pas MJ. Il commence à la réception d'un lien et couvre :

1. L'accès sans compte via lien ponctuel — le moment d'adoption critique.
2. La consultation de ce que le MJ partage pendant la session.
3. La prise de notes pendant la session.
4. La fin de vie de l'accès invité — expiration, fenêtre de grâce, sort de ses notes.
5. La décision éventuelle de créer un compte pour rejoindre la campagne durablement.

Le parcours s'arrête à la fin de vie du `GuestAccess` ou à la création d'un compte et l'adhésion en tant que membre.

---

## Étape 1 — Clic sur le lien, accès sans compte

**UC porteur :** UC-09 | **UJ porteur :** UJ-UC-09 | **US porteur :** US-UC-09 — US-09-01

### Ce que Lucas cherche à faire

Cliquer sur le lien que son MJ lui a envoyé (Discord, WhatsApp, peu importe) et accéder directement à ce que son MJ a préparé. Il ne veut pas créer un compte.

### Précondition vérifiée

UC-09 demande que le MJ ait un compte et ait créé un lien de session dans la vue session. Lucas, lui, n'a rien à
préparer.

### Comportements observables

- Lucas clique sur le lien. L'application affiche le nom de l'espace, celui du MJ et l'information sur ses données,
  jamais le nom de la session ; aucun document avant la saisie du nom — pas une page de marketing, pas un formulaire
  d'inscription.
- Au moment de saisir son nom, Lucas lit ce qui est conservé (RB-09-20) : son nom, la partie rejointe, son personnage,
  et des traces techniques (adresse IP et heures). Son accès dure jusqu'à 24 heures après la session. Son nom est
  effacé au plus tard 90 jours après la fin de l'accès (RB-09-18), les traces au plus tard 30 jours après (R-SPA-34).
  Après le MVP, l'écran dira aussi que ses notes partent avec l'accès.
- Lucas saisit uniquement un `displayName` — pas d'email, pas de mot de passe — et atteste avoir 16 ans ou plus (R-SPA-33). Ce sont les seuls prérequis à l'accès (RB-09-02, US-09-01).
- Un `GuestAccess` de portée `SESSION` est créé : `status = ACTIVE`. Lucas accède à la vue session joueur.
- Son `displayName` est visible par le MJ dans la vue session.

### Ce que Lucas voit

- Les documents `PUBLIC` de la campagne.
- Une zone de création de notes de session.
- Sa fiche de personnage si le MJ lui a associé un personnage (`PLAYER_CHARACTER`).

### Ce que Lucas ne voit pas

- Les notes de session `GM_ONLY` du MJ.
- Les notes de session `PLAYER_PRIVATE` des autres joueurs.
- Tout contenu que le MJ n'a pas explicitement partagé.
- Qu'un document est épinglé : ni l'écran ni la réponse du serveur ne le disent (R-SES-21).

### État laissé par l'étape 1

- Un `GuestAccess` (`status = ACTIVE`, portée `SESSION`) existe, rattaché à Lucas et à cette session.
- Lucas est dans la vue session joueur pendant une session `LIVE`.

### Couture vers l'étape 2

La vue session joueur est accessible dès que le `GuestAccess` est `ACTIVE`. C'est la vue d'UC-12, mise à jour en
direct pendant la session (UC-06). Elle demande un `GuestAccess` ou un `SpaceMembership` actif : Lucas a le premier
depuis l'étape 1. **Couture continue.**

---

## Étape 2 — Consulter ce que le MJ partage pendant la session

**UC porteurs :** UC-06 (vue joueur), UC-08 (réception) | **UJ porteur :** UJ-UC-12

### Ce que Lucas cherche à faire

Consulter passivement les informations que son MJ partage en temps réel — indices, aides de jeu, révélations. Il n'a pas à faire quoi que ce soit d'actif pour les recevoir.

### Comportements observables

- Les documents `PUBLIC` de la campagne sont visibles dans la vue joueur. Ils y restent entre les sessions jusqu'à
  retrait explicite par le MJ (UC-08).
- Quand le MJ partage un document pendant la session `LIVE` (UC-08), le document passe à `visibility = PUBLIC`. Les
  joueurs ayant un `GuestAccess` actif voient immédiatement le document dans leur vue joueur (UC-06, UC-08).
- Si un personnage a été associé à Lucas par le MJ, sa fiche est visible directement dans la vue joueur (UJ-UC-12).
- Lucas peut naviguer entre les documents partagés sans quitter la vue session.

### Limite du MVP (UC-08)

Le partage est par document, visible par l'ensemble des joueurs autorisés — pas de partage sélectif par joueur ou
personnage dans le MVP ([vision](../vision/vision.md#granularité-du-partage)). Ce que Lucas voit est identique à ce
que tous les autres joueurs voient, sauf la fiche de son personnage (RB-12-01).

### État laissé par l'étape 2

- Lucas consulte les documents `PUBLIC`. Aucune modification de son `GuestAccess`.
- Des documents sont potentiellement dans son espace de vue.

### Couture vers l'étape 3

Lucas pourra prendre des notes tant que la session est `LIVE` et que son `GuestAccess` est actif. Les deux conditions
sont remplies. **Couture continue.**

---

## Étape 3 — Prendre des notes pendant la session

Cette étape vient après le MVP. Les règles d'effacement et d'auteur sur `PLAYER_PRIVATE` (RB-09-19) valent déjà.

**UC porteur :** UC-06 | **UJ porteur :** UJ-UC-12, UJ-UC-09

### Ce que Lucas cherche à faire

Consigner ses propres observations pendant la partie — décisions de son personnage, informations importantes, questions à poser au MJ plus tard. Ces notes ne doivent pas être visibles par le MJ ni par les autres joueurs.

### Comportements observables

- Dans la vue session joueur, Lucas dispose d'une zone de création de notes de session.
- Les notes créées par Lucas ont `visibility = PLAYER_PRIVATE` par défaut. Elles sont accessibles uniquement à leur
  auteur, identifié par `guestAccessId`.
- La confidentialité `PLAYER_PRIVATE` est absolue : ni le MJ (`OWNER`, `GM`), ni les autres joueurs ne peuvent lire
  ces notes — pas de lecture, pas d'énumération, pas d'accès aux métadonnées.
- Les notes peuvent être liées à un personnage associé (`characterId`) si un personnage lui a été attribué par le MJ.
- Un invité peut en créer si un personnage est associé à son `GuestAccess` (RB-12-03).

### Ce qui survit à la fin de l'accès

La fiche du personnage reste : le MJ la réassocie à l'invité à la séance suivante, car le lien de session ne porte pas
de personnage (R-SPA-43). Les notes `PLAYER_PRIVATE` d'un invité ne survivent à la fin de son accès que s'il crée un
compte avant (US-09-04, RB-09-14, RB-09-19) ; il en est averti à temps (RB-09-22). Sans compte, il ne retrouve donc
pas ses notes d'une séance à l'autre (couture C5).

### État laissé par l'étape 3

- Des `LIVE_NOTE` avec `visibility = PLAYER_PRIVATE` et `guestAccessId = [identifiant du GuestAccess de Lucas]` ont été créées.
- La session est toujours `LIVE` ou passe en `CLOSED` quand le MJ la termine.

### Couture vers l'étape 4

La session passe en `CLOSED` quand le MJ clique "Terminer la session" (UC-06). Le `GuestAccess` reste `ACTIVE` pendant
la durée de la session + 24 heures de grâce (RB-09-01). La précondition de l'étape 4 (fin de vie du `GuestAccess`) est
donc que la session soit `CLOSED` et que le délai de grâce s'écoule. **Couture continue.**

---

## Étape 4 — Fin de vie de l'accès invité : expiration, sort des notes

**UC porteur :** UC-09 | **US porteur :** US-UC-09 — US-09-01 (RB-09-18, RB-09-19, RB-09-20), US-09-02

### Ce que Lucas vit à ce moment

Lucas ne fait rien d'actif. Son accès expire. La fenêtre de 24 heures après la fin de session s'écoule. Ce moment du parcours concerne ce qui se passe à ses données et à son accès sans qu'il le demande.

### Comportements observables — expiration normale

- Le `GuestAccess` passe de `ACTIVE` à `EXPIRED` à l'issue de la session + 24 heures de grâce (RB-09-01, RB-09-07).
- Si Lucas tente de rouvrir le lien après expiration, il voit un message sobre : "Ce lien n'est pas utilisable", avec une invitation à contacter le MJ (RB-09-09, US-09-02). Aucune information sur l'existence de la campagne n'est révélée.

### Sort des données à la fin définitive du GuestAccess (non converti en compte)

- **`displayName` et données d'accès** : à la fin définitive du `GuestAccess` (expiration après grâce ou révocation sans réactivation), le `displayName` de Lucas cesse d'être affiché et utilisé. Il est effacé au plus tard 90 jours après la fin d'accès — cette fenêtre bornée a pour seule finalité de permettre à Lucas d'exercer ses droits, jamais un usage produit (RB-09-18).
- **Notes `PLAYER_PRIVATE`** : les notes créées par Lucas sont supprimées physiquement à la fin définitive de son `GuestAccess` non converti. Seules ses notes sont concernées — jamais celles d'autres participants (RB-09-19).

### Information donnée à Lucas

Lucas a été informé de ces règles au moment de saisir son `displayName` (étape 1, RB-09-20) : ce qui est conservé (son
nom d'affichage, la partie rejointe, son personnage, des traces techniques, et ses notes après le MVP), pour combien
de temps (durée de l'accès + 24 heures de grâce), et ce qui lui arrivera à la fin (ses notes sont supprimées s'il n'a
pas créé de compte, son nom d'affichage cesse d'être utilisé, puis s'efface au plus tard 90 jours après ; les traces
techniques, 30 jours après).

### État laissé par l'étape 4

- `GuestAccess` = `EXPIRED`.
- Notes `PLAYER_PRIVATE` de Lucas supprimées physiquement.
- `displayName` en attente d'effacement dans la fenêtre de 90 jours.
- Le lien de session est inactif pour Lucas.

### Couture vers l'étape 5

L'étape 5 (rejoindre la campagne durablement) est conditionnée par Lucas ayant décidé de créer un compte **avant**
l'expiration définitive de son `GuestAccess`. Si Lucas attend l'expiration, ses notes sont perdues (RB-09-19). La
création de compte depuis l'accès invité (US-09-04) doit être déclenchée pendant que le `GuestAccess` est encore
`ACTIVE`. Si Lucas décide de créer un compte après expiration, il peut toujours le faire mais sans récupérer ses
notes. **Couture continue si Lucas agit pendant la fenêtre d'accès actif.** Une inscription trop longue à ce moment le
ferait abandonner.

---

## Étape 5 (optionnelle) — Créer un compte, rejoindre la campagne durablement

**UC porteurs :** UC-09 A2 (migration invité→compte) — octroi d'accès, UC-12 — vue campagne joueur post-accès | **US porteur :** US-UC-09 — US-09-04

### Ce que Lucas cherche à faire

Conserver ses notes d'une session à l'autre, accéder à l'historique de la campagne, ne plus avoir à saisir un nom à
chaque session. Ce qui peut motiver Lucas à faire cet effort : voir la valeur de ses notes sur plusieurs sessions, ou
constater que l'outil lui est utile plus que D&D Beyond pour ce qu'il fait avec son groupe.

### Précondition de l'accès à la vue joueur (UC-12) vérifiée

La vue joueur (UC-12) présuppose que Lucas dispose d'un `SpaceMembership` actif ou d'un `GuestAccess` actif — l'octroi lui-même (création du `SpaceMembership`) est opéré via UC-09 (côté joueur, migration invité→compte) et UC-11 (côté MJ, validation du membre). Lucas n'a pas encore de compte ici. La création de compte est possible directement depuis la vue invité (US-09-04). La précondition de la vue joueur est satisfaite après cette création et validation MJ.

### Comportements observables

- Depuis la vue invité, Lucas clique sur "Créer un compte" (US-09-04).
- Il crée son compte via UC-10. Son `GuestAccess` existant est rattaché au compte — l'historique d'accès est préservé.
- C'est ce geste, depuis la vue joueur, qui envoie une demande au MJ, que le compte soit neuf ou retrouvé (R-SPA-53).
  S'il s'était inscrit ou connecté depuis l'écran du lien, son accès serait relié au compte, sans demande.
- Ses notes `PLAYER_PRIVATE` prises en mode invité seront migrées vers son compte (RB-09-14, US-09-04). Aucune note
  n'est perdue.
- La migration est irréversible — Lucas ne peut pas repasser en mode sans compte sur ce compte (RB-09-17).
- Aucune notification ne part vers le MJ au MVP. La demande de Lucas apparaît en `PENDING` dans la liste des membres.
  Seul le propriétaire l'accepte ou la refuse (RB-09-16, R-SPA-37). Jusqu'à la fin de son accès, une carte de son
  tableau de bord le ramène à la session, même si sa demande est refusée.

### Ce que Lucas obtient avec un compte

- Sous condition d'une appartenance à l'espace (`SpaceMembership`), obtenue par un lien d'espace ou acceptée par le
  MJ : accès à l'historique des sessions et aux documents de lore `PUBLIC` entre les séances (UC-12, RB-09-13).
- Ses notes `PLAYER_PRIVATE` conservées d'une session à l'autre.
- Accès sans saisir de nom à chaque session (UC-09 A1).
- Sous la même condition, via UC-12 (vue joueur d'un membre) : accès à l'historique des sessions, pas seulement aux documents de la session en cours.

### Ce que Lucas n'obtient pas avec un simple compte

L'historique des sessions demande une place de membre (`SpaceMembership`), par un lien d'espace ou l'accord du MJ
(UC-11). Un compte seul ne suffit pas.

### État laissé par l'étape 5

- Lucas est `User` authentifié.
- Son `GuestAccess` est `CONVERTED`.
- Son `SpaceMembership` est `PENDING` jusqu'à l'accord du MJ. D'ici là, il garde ses droits d'invité (R-SPA-31).

---

## Points de friction propres à Lucas

Les points suivants viennent de la [fiche persona](../decouverte/personas/persona-03-lucas.md), de UJ-UC-09 et de
UJ-UC-12.

**1. La première page est le test d'adoption**
La persona est explicite : si la page demande de créer un compte, Lucas ferme l'onglet. UC-09 y répond : la saisie du
`displayName`, sans email ni mot de passe, et la case des 16 ans (R-SPA-33) sont les seules étapes.

**2. Lucas ne sait pas que son accès expire dans 24 heures**
Si le MJ termine la session tard dans la nuit, Lucas peut perdre l'accès avant d'avoir relu ce qui l'intéresse. Il est
informé à l'entrée (RB-09-20), mais six heures plus tard il peut l'avoir oublié.

**3. La motivation de créer un compte reste faible pour Lucas**
La persona est explicite : "Pourquoi créerait-il un compte plutôt que de rester invité ? Qu'est-ce qu'il y gagne ?"
Les gains (historique entre sessions, notes conservées, accès sans saisir de nom) sont réels mais invisibles sans
avoir vécu plusieurs sessions en invité. La valeur doit être perçue par expérience.

**4. La coexistence avec D&D Beyond reste non résolue**
La persona le nomme explicitement : "La coexistence avec D&D Beyond n'est pas résolue non plus : si les joueurs ont
déjà leur fiche ailleurs, le module personnage de Haversack est redondant." Le MVP n'importe pas de fiche, et
l'inventaire du personnage est [hors périmètre](../vision/exclusions.md#inventaire-personnage) : c'est un choix de
positionnement, pas une rupture de parcours.

**5. Retrouver ses notes d'une session à l'autre sans compte : impossible**
Seule la fiche du personnage se réassocie d'une séance à l'autre (R-SPA-43). Les notes d'un invité disparaissent avec
son accès, sauf s'il crée un compte avant (RB-09-14, RB-09-19, RB-09-22). Voir la couture C5.

---

## Table récapitulative des coutures

| # | Couture | Étapes | Statut | Détail |
|---|---|---|---|---|
| C1 | Lien valide → accès immédiat sans compte | 1 | **Continue** | UC-09 : lien de session valide → saisie du nom → `GuestAccess` actif (R-SPA-28). Ni e-mail ni mot de passe (RB-09-02). Le MJ a un compte et a créé le lien. |
| C2 | GuestAccess actif → vue session joueur avec documents PUBLIC | 1 → 2 | **Continue** | Pendant la session, la vue montre les documents partagés par le MJ (UC-06). Un invité y a les mêmes droits qu'un joueur avec compte, dans la limite de son accès (RB-09-04). |
| C3 | Vue session joueur → création de notes PLAYER_PRIVATE | 2 → 3 | **Continue** | Après le MVP. La note est rattachée à `guestAccessId`, et la session est `LIVE`. |
| C4 | Session CLOSED → expiration du GuestAccess après grâce | 3 → 4 | **Continue** | L'accès vaut pendant la session et les 24 heures qui suivent (RB-09-01). UC-09 A3 et US-09-02 couvrent le lien expiré, RB-09-18 et RB-09-19 le sort des données. |
| C5 | Notes PLAYER_PRIVATE d'une session → récupération la séance suivante via personnage | 3 → session suivante | **Continue (limite assumée)** | La fiche du personnage se réassocie (R-SPA-43). Les notes, elles, sont liées à un `GuestAccess`, qui change à chaque session : elles ne survivent que si Lucas crée un compte avant la fin de son accès (RB-09-14, RB-09-19), et il en est averti (RB-09-22). Les garder sans compte est [Could Have](../vision/matrice-de-priorites.md#persistance-des-notes-dun-invité-dune-session-à-lautre-uc-12). |
| C6 | GuestAccess actif → création de compte et migration sans perte | 4 → 5 | **Continue (fenêtre temporelle contrainte)** | US-09-04 couvre la migration invité→compte avec préservation des notes (RB-09-14). Condition : Lucas doit déclencher la migration pendant que son `GuestAccess` est encore `ACTIVE`. Si le `GuestAccess` est expiré, les notes ont déjà été supprimées (RB-09-19) — la migration ne peut plus les récupérer. C'est une friction, pas une rupture. |
| C7 | Compte créé → membre de la campagne via MJ | 5 | **Continue (accord du MJ requis)** | Lucas ne devient membre que si le MJ l'accepte (RB-09-16). Sa demande attend dans la liste des membres, sans notification au MVP. La vue du membre (UC-12) s'ouvre ensuite. |
| C8 | Accès SESSION → accès à l'historique complet de la campagne | 1 ou 5 | **Continue (limite assumée)** | Un invité lit les documents `PUBLIC` de l'espace, pas l'historique des sessions (UC-12 A2). L'historique demande un compte et une place de membre, par un lien d'espace ou l'accord du MJ. Un lien d'espace fait toujours un membre, jamais un invité (RB-09-11). Dans l'application, le seul signal du joueur vers le MJ est la demande `PENDING` ; le reste se demande de vive voix. |
