# Parcours bout-en-bout — Nadia, MJ occasionnelle qui veut lancer vite et retrouver ses affaires

> Objet : vérifier les coutures inter-UC sur le parcours de Nadia, du démarrage sans configuration jusqu'au retour après une longue absence.
> → [Index des parcours](README.md)
> → [Fiche persona](../decouverte/personas/persona-04-nadia.md)

---

## Présentation du parcours

Nadia, 42 ans, infirmière, MJ depuis 15 ans. Elle joue une session par mois quand tout va bien. Sa préparation se fait le dimanche soir, en 30 à 45 minutes. Elle a abandonné Notion parce que l'outil demandait un entretien régulier qu'elle ne pouvait pas maintenir.

Son parcours Haversack se déroule sur deux moments distants dans le temps :

1. **Premier contact** : Nadia découvre l'outil, décide de ne pas créer de compte tout de suite, crée une campagne en mode local, prépare un minimum de contenu, lance une session avec la vue session sans avoir configuré de panneaux.
2. **Retour après six semaines** : Nadia revient. Elle ne se souvient plus de l'emplacement de ses notes. Elle utilise la recherche pour se réorienter, puis relance une session.

Le parcours s'arrête au moment où Nadia décide — ou non — de créer un compte pour partager avec ses joueurs. Cette
décision n'est pas l'objet du présent parcours ; elle est documentée dans le parcours Thomas (du mode local au
compte).

---

## Étape 1 — Démarrage sans compte, création d'une campagne en mode local

**UC porteurs :** UC-01, UC-02 | **UJ porteur :** UJ-UC-01

### Ce que Nadia cherche à faire

Ouvrir l'application, ne pas remplir de formulaire d'inscription, créer une campagne utilisable immédiatement. Sa question est : "combien de temps pour que ça soit utilisable ?"

### Comportements observables

- L'écran d'accueil présente deux options équivalentes sans hiérarchie culpabilisante : "Commencer sans compte" et "Créer un compte / Se connecter".
- Nadia choisit "Commencer sans compte". Un message court — non bloquant — explique que les données seront stockées
  dans ce navigateur. Elle atterrit dans son **espace personnel** — le conteneur par défaut disponible dès le mode
  local (UC-01), sans qu'aucune campagne n'existe encore.
- Elle décide de créer un espace de jeu pour sa session, un acte distinct et optionnel (UC-02) : elle saisit un nom,
  la campagne est créée. Les quatre dossiers de départ sont présents (`Personnages`, `Joueurs`, `Scénarios`, `Notes`)
  — point de départ neutre, aucun contenu à remplir pour que la campagne soit créée.
- Deux bandeaux distincts et non bloquants apparaissent selon les conditions : bandeau de durabilité (si le navigateur ne garantit pas la conservation permanente des données) et bandeau de confidentialité (systématique — données lisibles par toute personne ayant accès à ce navigateur).
- Les fonctionnalités de partage joueurs sont visibles mais désactivées, avec un appel à l'action discret.

### État laissé par l'étape 1

- Nadia est en mode local : aucun `User` instancié, aucune donnée envoyée au serveur.
- Un **espace personnel** (`SpaceType.PERSONAL`) préexiste comme conteneur par défaut, avec son seul dossier virtuel « Non classés ». En mode local, il n'a pas de propriétaire (RB-01-18).
- Une `Campagne` existe avec ses dossiers de départ, persistée dans le stockage local du navigateur.
- Une `SessionViewConfig` a été créée une fois les dossiers de départ en place, avec ces dossiers dans leur ordre (RB-06-07).

### Couture vers l'étape 2

Sans compte, Nadia a toute la préparation et la vue session (UC-01). UC-06 demande un espace partagé dont elle est le
MJ. C'est le cas. **Couture continue.** La vue joueur (UC-12), elle, demande un compte côté MJ.

---

## Étape 2 — Préparation minimale : quelques documents, sans structure élaborée

**UC porteurs :** UC-04, UC-05

### Ce que Nadia cherche à faire

Créer quelques fiches — ses PNJ importants, une ou deux notes de contexte — sans investir du temps dans une arborescence complexe. Elle sait que l'outil doit lui être utile dès ce soir, avec très peu de contenu.

### Comportements observables

- Nadia crée des `Document` dans les dossiers par défaut. Chaque document est créé avec `visibility = GM_ONLY` par défaut.
- Elle peut renommer un dossier si elle le souhaite, ou laisser la structure par défaut intacte. Les dossiers de départ sont renommables et supprimables librement.
- Elle n'est pas obligée de créer un scénario structuré : une note libre de préparation dans le dossier Notes suffit.
- Tout le contenu est accessible via la recherche dès sa création (UC-14).

### État laissé par l'étape 2

- La `Campagne` contient des `Document` en `GM_ONLY`, organisés dans les dossiers par défaut ou renommés.
- La `SessionViewConfig` garde les dossiers de départ : Nadia n'y a pas touché.

### Couture vers l'étape 3

UC-06 demande un espace partagé : il existe. Nadia n'a pas configuré la vue : les dossiers de départ s'affichent, et
un message l'invite à choisir ses panneaux (UJ-UC-06). **Couture continue.**

---

## Étape 3 — Lancement de la session avec configuration minimale

**UC porteur :** UC-06 | **UJ porteur :** UJ-UC-06

### Ce que Nadia cherche à faire

Lancer une session en moins de 30 secondes, sans avoir configuré de panneaux à l'avance, et trouver ses PNJ rapidement pendant la partie.

### Comportements observables

- Nadia clique "Lancer une session", saisit un titre, ignore ou sélectionne un scénario. La `Session` est créée directement en `LIVE`.
- La vue session s'ouvre avec les dossiers par défaut de la campagne dans les panneaux — correspondant à ce que la `SessionViewConfig` expose sans configuration préalable. Un message invite à configurer les panneaux.
- Nadia navigue dans ses dossiers pour retrouver un PNJ, l'épingle dans `pinnedDocumentIds` pour un accès rapide le reste de la session.
- Elle crée des notes de session au fil de la partie (`LIVE_NOTE`, `visibility = GM_ONLY` par défaut).
- En fin de soirée, elle clique "Terminer la session". La `Session` passe en `CLOSED`.

### Comportement important pour Nadia

La vue session MJ est disponible en mode local, sans compte, pour l'intégralité des fonctionnalités MJ (notes, épingles, recherche, création à la volée). Les fonctionnalités joueurs (vue session joueur, partage, `GuestAccess`) sont indisponibles en mode local — la session sert à Nadia seule. Nadia ne peut pas partager avec ses joueurs sans créer un compte.

### État laissé par l'étape 3

- Une `Session` en état `CLOSED` existe dans la campagne.
- Des `LIVE_NOTE` ont été créées, toutes `GM_ONLY`, référencées par `sessionNoteIds`.
- Des documents sont dans `pinnedDocumentIds` de cette session.
- Nadia ferme le navigateur.

### Couture vers l'étape 4

L'étape 4 se produit six semaines plus tard. Nadia retrouve ses données si le navigateur les a gardées (UC-01 A2).
**Couture continue à cette condition.** Sinon, UC-01 A3 s'applique : un message distinct de celui d'une première
visite. Le bandeau de durabilité de l'étape 1 l'en a prévenue.

---

## Étape 4 — Retour après six semaines : retrouver où on en était

**UC porteurs :** UC-01 (A2), UC-14 | **UJ porteur :** UJ-UC-14

### Ce que Nadia cherche à faire

Rouvrir l'application six semaines après sa dernière session et retrouver ses informations sans relire 40 pages de notes. Elle ne se souvient plus de l'emplacement exact de ses documents.

### Comportements observables

- L'application récupère les données du stockage local. Nadia retrouve ses campagnes intactes, dont la campagne avec sa session `CLOSED` et ses `LIVE_NOTE`.
- La recherche est son point d'entrée principal : elle ne se souvient plus où elle a rangé quoi (UC-14).
- Nadia utilise la barre de recherche. Dans le MVP, la recherche porte sur le titre des documents. Elle peut filtrer par type de document.
- Les résultats sont regroupés par type (PNJ, notes, scénarios, notes de session). Elle retrouve ses PNJ et ses notes sans naviguer dans l'arborescence des dossiers.
- Elle peut aussi accéder à la session `CLOSED` de la séance précédente pour consulter ses `LIVE_NOTE` MJ et le résumé si elle en a rédigé un.

### Limite de la recherche MVP

La recherche porte sur le titre des documents uniquement — aucune indexation du contenu des blocs (UC-14). Pour Nadia,
cela signifie que si ses notes ont des titres peu descriptifs ("Note 1", "PNJ mystère"), la recherche est peu
efficace.

### État laissé par l'étape 4

- Nadia a retrouvé ses documents. Elle est prête à relancer une session.
- Elle est toujours en mode local.

### Couture vers l'étape 5

UC-06 demande la même chose qu'à l'étape 3, et c'est toujours le cas. **Couture continue.**

---

## Étape 5 — Deuxième session : lancement depuis l'état précédent

**UC porteur :** UC-06

### Ce que Nadia cherche à faire

Relancer une session depuis la campagne déjà constituée, bénéficier cette fois de sa préparation du mois précédent.

### Comportements observables

- Nadia clique "Lancer une session". La nouvelle `Session` est créée directement en `LIVE`.
- La `SessionViewConfig` est toujours celle qu'elle a éventuellement ajustée lors de la première session. Si elle n'a pas configuré les panneaux, les dossiers par défaut s'affichent à nouveau.
- Ses `Document` préparés lors de l'étape 2 sont disponibles. Ses `LIVE_NOTE` de la session précédente sont
  accessibles depuis la session `CLOSED` par la zone « Sessions passées » de la vue campagne.
- Il ne peut y avoir qu'une seule `Session` en `LIVE` par campagne à la fois.

### État laissé par l'étape 5

- Une nouvelle `Session` en `LIVE` existe.
- La campagne contient deux sessions : une `CLOSED` (séance 1) et une `LIVE` (séance 2).

---

## Points de friction propres à Nadia

Les points suivants viennent de la [fiche persona](../decouverte/personas/persona-04-nadia.md), de UJ-UC-06 et de
UJ-UC-14.

**Note de frontière (hors profil Nadia) :** Le cadrage one-shot — parcours express, type `ONE_SHOT` — concerne le
persona Sonia (persona-07), dont c'est le cœur de pratique. Nadia est une MJ de campagne dont les sessions sont
espacées sur la même continuité narrative ; la problématique one-shot ne lui appartient pas.

**1. Configuration des panneaux : travail différé ou friction en session**
Si Nadia ne configure pas la `SessionViewConfig` avant sa session, les panneaux affichent les dossiers par défaut et
un message d'invitation à configurer. Pour Nadia qui veut "lancer vite", ce message est une friction non bloquante
mais réelle. La configuration des panneaux est faisable en direct pendant la session `LIVE` sans l'interrompre
(UC-06), mais cela coûte du temps qu'elle n'a pas.

**2. Recherche MVP limitée aux titres**
La recherche du MVP porte uniquement sur les titres des documents (UC-14). Nadia qui revient après six semaines est le
persona central de UC-14. Si ses documents ont des titres peu mémorables, la recherche ne l'aide pas. Le MVP garde ce
risque.

**3. Risque de perte de données en mode local**
Nadia n'est pas sensible au risque de perte de données immédiate (elle crée une session par mois). Mais après six
semaines sans ouvrir le navigateur, le stockage local peut être vidé par le navigateur. Le bandeau de durabilité l'a
prévenue. UC-01 A3 couvre le cas mais la récupération est impossible sans export préalable (UC-01 A4, au MVP). Le
fichier exporté se lit sans Haversack, mais le recharger dans l'application vient après le MVP.

---

## Table récapitulative des coutures

| # | Couture | Étapes | Statut | Détail |
|---|---|---|---|---|
| C1 | Mode local → création de campagne | 1 → 2 | **Continue** | Le mode local donne accès à UC-02 à UC-07 et à UC-14. Aucune précondition de compte requise pour la création de contenu. |
| C2 | Campagne locale → lancement de session sans panneaux configurés | 2 → 3 | **Continue** | UC-06 demande une campagne et son MJ, avec ou sans compte : satisfait. L'absence de réglage est un cas couvert : la vue session s'ouvre avec les dossiers par défaut et un message d'invitation à configurer (UC-06). |
| C3 | Session CLOSED → retour après six semaines | 3 → 4 | **Continue (conditionnelle)** | UC-01 A2 couvre le retour après fermeture du navigateur. La continuité est conditionnée par la conservation des données du navigateur. Cette condition est communiquée via le bandeau de durabilité. Si les données ont été effacées, UC-01 A3 s'applique (rupture de données, non de parcours). Le parcours reste continu tant que les données sont présentes. |
| C4 | Retrouvabilité post-absence → recherche par titre | 4 | **Continue (limite assumée)** | La recherche du MVP ne porte que sur les titres (UC-14) : c'est un risque pour Nadia si ses titres sont peu descriptifs. |
| C5 | Données retrouvées → relancement de session | 4 → 5 | **Continue** | Même précondition que C2. La `SessionViewConfig` est persistée entre sessions (UC-06). La nouvelle `Session` est créée en `LIVE` depuis la campagne existante. |
| — | *(Hors profil Nadia)* Le cadrage one-shot et le type `ONE_SHOT` sont dans le parcours Sonia (parcours-07-sonia.md), dont c'est le cœur. Ce parcours ne couvre pas cette frontière. | — | — | — |
