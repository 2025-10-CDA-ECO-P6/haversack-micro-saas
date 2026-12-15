# Raisonnement UX

Pourquoi l'interface est faite ainsi. Les décisions elles-mêmes (arbitrages AR, écrans, châssis commun)
vivent dans le zonage, `docs/reference/interface.md`, et dans la page `ecrans.md` de chaque feature. Les
[maquettes](maquettes/README.md) montrent le résultat.

**Sommaire**

- [1. Méthode](#1-méthode)
- [2. Espace personnel](#2-espace-personnel)
- [3. Architecture de l'information et navigation](#3-architecture-de-linformation-et-navigation)
- [4. Charge informationnelle](#4-charge-informationnelle)
- [5. Questions laissées ouvertes](#5-questions-laissées-ouvertes)
- [6. Adéquation aux personas](#6-adéquation-aux-personas)
- [7. Décisions](#7-décisions)
- [8. Synthèse des parcours](#8-synthèse-des-parcours)

---

## 1. Méthode

Les 20 écrans dessinés à l'époque ont été relus sous quatre angles : architecture de l'information et navigation,
questions de design ouvertes, charge informationnelle, adéquation aux sept personas. Pour chaque zone, la
même question : est-ce utile, pertinent à ce moment, et sans excès d'information ?

---

## 2. Espace personnel

### Frontière fonctionnelle verrouillée

La frontière fonctionnelle de l'espace personnel n'est pas une question ouverte : l'espace personnel est de type `PERSONAL`, hors quota, mono-membre, mène uniquement à Préparation (pas de vue session), et constitue le conteneur par défaut de tout contenu créé hors d'un espace partagé explicite. Ces contraintes sont posées par AR-14, AR-16, AR-17 et confirmées par UC-02 §Contexte.

La question ouverte n'est donc pas structurelle — c'est une question de **présentation** : comment l'espace personnel se présente-t-il à l'utilisateur ? La forme est tranchée ci-dessous. Ne reste ouverte que la perception (naturelle ou à expliquer), question d'interview d'UC-02.

### Décision retenue : le mix

L'option retenue est le **mix**, sous trois formes :

- une entrée distincte hors-quota au tableau de bord (AR-17),
- un écran d'atterrissage capture-first (AR-15),
- un rôle de conteneur de transit pour le contenu hors-campagne.

Il n'y a pas de quatrième emplacement à inventer. La décision est de rendre ce mix **lisible**, pas de le remplacer.

### Libellé confirmé

Le libellé retenu est « **Espace personnel** » (AR-05). Ce libellé est confirmé à l'issue de cette réflexion comme le plus neutre vis-à-vis de la double nature décrite ci-dessous.

### Double nature d'un même conteneur

L'espace personnel porte deux usages distincts, coexistants dès le MVP :

**(i) Bac de capture et de brouillon** — usage Nadia (MJ occasionnelle) : un endroit où déposer une idée, une note, sans avoir à créer une campagne. Premier contact avec l'outil, friction quasi nulle.

**(ii) Foyer de contenus réutilisables** — usage Antoine (MJ multi-campagnes) : un réservoir de documents, notes et scénarios « que les campagnes consomment ». Ce second usage anticipe la bibliothèque « Mes scénarios » post-MVP (AR-08).

Ces deux usages ne sont pas contradictoires, mais leur coexistence crée un **risque de dette de perception** si l'espace personnel est présenté exclusivement comme un espace de brouillons : les utilisateurs de type Antoine ne s'y reconnaîtraient pas, et la valeur du contenu qu'ils y rangent serait implicitement dépréciée.

### Parade retenue : micro-copy d'intention neutre

La parade n'est pas d'implémenter la couche (ii) au MVP — c'est de ne pas **fermer** le sens de l'espace personnel par une formulation restrictive. La micro-copy d'intention retenue est :

> **« Vos notes et contenus, hors campagne »**

Cette formulation est compatible avec les deux usages sans en privilégier un. Elle ne requiert pas d'implémentation supplémentaire au MVP.

### L'espace personnel ne s'explique pas — il se découvre

L'espace personnel ne se présente pas par un texte d'explication. Son modèle est celui du capture-first (AR-15) : l'utilisateur y arrive avec une zone de saisie au premier plan. Il comprend l'espace par l'usage, pas par la lecture d'un paragraphe d'accueil.

---

## 3. Architecture de l'information et navigation

### Socle sain : 3 forces identifiées

L'analyse de l'architecture de l'information révèle un socle cohérent, avec trois points de force structurants.

**Châssis mode local appliqué à la lettre** — Le mode local (RB-01 à RB-14) est présent sur toutes les surfaces MJ sans exception. L'utilisateur sans compte accède au même espace de travail qu'un utilisateur connecté, avec des limites progressivement exposées (AR-13, AR-17). Aucune surface ne court-circuite ce modèle.

**Frontière MJ/joueur étanche et tenue bout-en-bout** — La séparation entre la surface MJ et la surface joueur est un déterminant de premier ordre (AR-03, NFR-CONF-01). Cette séparation n'est pas une option d'implémentation — c'est une garantie de conception. Elle est vérifiable sur chaque écran : aucune surface MJ n'expose de structure invisible depuis la surface joueur, et inversement.

**Reprise de session doublement câblée** — La reprise d'une session en cours est accessible depuis deux points d'entrée distincts : le tableau de bord (repère « session en cours » direct vers le mode LIVE) et la vue campagne. AR-09 garantit la continuité d'état. Ce doublement est intentionnel : il sécurise le parcours du MJ qui revient après une interruption.

### 6 surfaces documentées, 3 surfaces perçues

Le zonage décrit 6 surfaces (espace personnel, campagne, vue session, surface joueur, profil/compte, gate de migration). L'utilisateur en perçoit 3 au quotidien : tableau de bord/espace, vue session, surface joueur. La frontière MJ/joueur est la seule frontière forte du point de vue utilisateur — bien placée, car elle correspond à un besoin réel de séparation (NFR-CONF-01).

### 3 faiblesses corrigées

**Faiblesse 1 — Configuration de la vue session logée à deux endroits**

La configuration de la vue session était accessible depuis deux surfaces : `parametres-campagne` (comme section) et `vue-session-mj` en mode configuration. Cette duplication est en tension avec US-06-02 (*« Pas de panneau paramètres séparé »*). La résolution retenue : `parametres-campagne` pointe vers le mode configuration ; la configuration effective s'effectue dans la surface session. C'est l'arbitrage AR-18.

**Faiblesse 2 — Retours de navigation non spécifiés**

Les règles de retour entre écrans n'étaient écrites nulle part. Le risque est réel : ouvrir un résultat de recherche depuis une session LIVE puis « revenir » peut éjecter le MJ de sa session. La résolution retenue repose sur deux règles :

- *Retour contextuel* : tout écran de détail retourne à sa surface appelante en préservant l'état.
- *Recherche = composant de châssis* : la recherche est un overlay omniprésent, jamais un écran à part entière. Ouvrir un document depuis la recherche ne change pas la surface courante.

Ces règles font partie du châssis commun.

**Faiblesse 3 — Accès au profil dépendant du seul tableau de bord**

L'accès au profil ne passait que par le tableau de bord. Or le MJ en mode capture-first (AR-15) peut ne jamais passer par le tableau de bord en début de session. La résolution retenue : promouvoir l'accès compte au rang de composant de châssis, au même titre que la recherche — présent en permanence, quelle que soit la surface active. C'est une règle du châssis commun.

---

## 4. Charge informationnelle

### Verdict global

La sobriété est le principe directeur déclaré (AR-04 — « épuré par défaut »). L'application de ce principe au niveau de chaque écran est globalement bonne. Le risque ne vient pas du bas (les écrans par défaut ne sont pas surchargés) mais **du haut** : certains écrans ont un état de configuration maximale dont la densité n'est pas bornée, et des zones sont présentes parce qu'elles ont été spécifiées, pas parce qu'elles sont utiles à l'instant t.

### Principe directeur retenu

**Plancher garanti, plafond borné, le reste se mérite.**

Pour chaque écran, ce principe se décline en trois niveaux :

- **(a) Plancher garanti** — un petit ensemble de zones jamais masquées, présentes quelle que soit la configuration : l'utilisateur s'y repère toujours.
- **(b) Plafond borné** — au-delà d'un seuil de densité, toute zone supplémentaire se replie ou cède selon une priorité déclarée. Ce plafond se pose *avant* de dessiner l'écran.
- **(c) Divulgation progressive** — tout le reste (zones hors-MVP, zones sous-spécifiées, configurations avancées) n'apparaît pas au premier plan. Il est accessible à qui le cherche, sans encombrer le cas nominal.

### 3 écrans à alléger en priorité

**Vue session MJ en mode LIVE** — C'est l'écran le plus dense du produit et le support de l'hypothèse H2. Il déclare donc une règle d'éviction : quand l'espace manque, les panneaux cèdent dans un ordre fixé, jamais le plancher garanti.

**Paramètres de campagne** — L'export d'espace et l'archivage étaient au même niveau que les réglages courants. L'export est au MVP (§7) mais sort du premier plan de l'écran (section dédiée, non proéminente). L'archivage se replie : action rare, pas au premier plan.

**Éditeur de document** — Les liens sortants et les backlinks sont des zones utiles mais consultées ponctuellement. Ils se replient par défaut ; l'utilisateur les ouvre à la demande. État à la reprise : les liens sortants sont repliés ; la zone « Référencé par » (backlinks) est hors MVP et n'est pas affichée, son placement figé (zone latérale secondaire, repliée par défaut) étant conservé pour la reprise (AR-11 ; fiche `editeur-document`).

---

## 5. Questions laissées ouvertes

Ces points demandent un retour d'utilisateurs. Les trancher sans lui créerait une décision non fondée ; ils
sont au [guide d'entretien](../decouverte/guide-d-entretien.md#annexe--questions-par-use-case).

- **Notification active côté joueur** (AR-06) : le document partagé apparaît de lui-même dans la vue ; un
  signal en plus (son, badge) reste à décider.
- **Notes d'un invité** au passage à un compte : hors MVP, comme toutes les notes du joueur.
- **Libellé de l'espace personnel** : « Espace personnel » est retenu, sa perception reste à vérifier.

---

## 6. Adéquation aux personas

### Bilan par persona

**Émilie (MJ improvisatrice)** — pleinement servie. L'écran épuré par défaut (AR-04) et le capture-first (AR-15) sont calibrés pour son usage : elle entre, elle joue, elle ne configure pas. Aucun écran ne l'oblige à passer par une configuration pour accéder à sa session.

**Nadia (MJ occasionnelle)** — pleinement servie. Le mode local (RB-01 à RB-14) et l'espace personnel capture-first répondent exactement à son besoin de premier contact sans friction. L'invite contextuelle (AR-13) lui propose le passage au compte au bon moment, sans l'y forcer.

**Lucas (joueur)** — servi sur le périmètre MVP. La surface joueur est étanche (AR-03), accessible par lien direct, sans friction d'inscription. Le périmètre de sa vue est la fraction Must de UC-09/UC-12 (AR-10). L'enrichissement de sa vue au niveau campagne est différé post-MVP, assumé.

**Thomas (MJ organisé)** — servi en complément d'Obsidian. Thomas valorise l'organisation et la portabilité. La structure de dossiers libres (§7) répond à son besoin d'organisation. L'export d'espace est au MVP, en version minimale (§7), pour ce persona : Thomas ne confie pas son travail à un outil dont il ne peut pas extraire les données.

**Antoine (MJ multi-campagnes)** — servi structurellement, avec réserve post-MVP assumée. La structure multi-espaces du tableau de bord répond à son besoin de navigation entre campagnes. La liberté de renommer et supprimer les dossiers (§7) répond à sa première question de persona. La réutilisation inter-campagnes (UC-13) reste hors-MVP, assumée : l'espace personnel est déjà identifié comme le futur foyer de « Mes scénarios » (AR-08), ce qui préserve la trajectoire sans l'implémenter.

**Sonia (MJ one-shot)** — servie en préparation. La friction de création de campagne est atténuée par le mode capture-first et l'espace personnel, qui lui permettent de préparer sans créer une campagne. Le parcours one-shot via campagne (parcours-07) couvre son besoin de session partagée.

**Rémi (MJ papier)** — hors cible probable, assumé. Son choix du papier est réfléchi : un système d'organisation numérique avec dossiers et types de documents est précisément ce que sa mouvance rejette, et le persona conclut qu'il n'est probablement pas la cible de Haversack. Son exclusion est documentée dans le persona et non corrigée par une décision d'interface ; seul un usage très partiel (résumé de session consultable par les joueurs) pourrait l'intéresser.

### Lecture transversale

Aucun écran n'est surchargé pour un persona donné. La séparation des surfaces (MJ/joueur) et le principe d'épuration par défaut (AR-04) protègent de la surcharge : chaque persona accède à la surface qui lui est destinée, dans un état de densité minimal adapté à son usage courant. Les personas avancés (Thomas, Antoine) trouvent la profondeur dans les zones secondaires, sans l'imposer aux personas simples (Émilie, Nadia, Sonia).

---

## 7. Décisions

1. **Espace personnel** : entrée distincte et hors quota au tableau de bord, atterrissage sur la capture.
   La phrase « Vos notes et contenus, hors campagne » est un petit libellé sous le titre, pas un texte
   d'accueil.
2. **Dossiers par défaut entièrement libres** (AR-20) : renommables et supprimables. « Non classés »
   existe toujours, pour qu'aucun document ne reste sans dossier ; il se renomme mais ne se supprime pas.
   C'est la réponse à la première question d'Antoine.
3. **Export d'espace au MVP**, en version minimale : tout l'espace, y compris une session en
   cours et la configuration de la vue session (R-LOC-14), dans un format JSON ouvert et versionné. Voir la
   [matrice](../vision/matrice-de-priorites.md#export-despace-must-have--version-minimale).
4. **Aperçu de la vue joueur par le MJ : après le MVP.** L'indicateur de partage suffit pour savoir ce que
   les joueurs voient.
5. **Configuration de la vue session** (AR-18) : elle se fait dans la vue session ; les paramètres de la
   campagne n'en donnent qu'un résumé en lecture seule et un lien.
6. **Lien d'invitation** (AR-10) : lien ponctuel dans la vue session, lien permanent dans les paramètres.
7. **Épinglage** : partager un document l'épingle en session `LIVE` seulement. Créer un document à la volée
   l'épingle aussi en `LIVE` ; une note de session ne s'épingle jamais (RB-06-17) ;
   en session `CLOSED`, l'épinglage reste manuel.
8. **Migration vers le compte** : un seul passage pour tous les espaces, chacun décochable. Chaque espace
   passe en entier ou pas du tout. Un seul lot garde l'arrivée simple.
9. **Compte créé depuis la vue joueur** : l'écran garde le contexte de l'invité, ce n'est pas un formulaire
   d'inscription générique.

---

## 8. Synthèse des parcours

### Frictions par persona

| Persona | Frictions majeures identifiées (tous journeys) |
|---|---|
| Émilie | Confirmations bloquantes en session, formulaires trop chargés, bouton "Créer" non accessible en un clic |
| Thomas | Absence d'indicateur d'état de visibilité, panneau membres peu synthétique, configuration de vue session peu visible |
| Nadia | Découvrabilité des fonctionnalités (création en CLOSED, search de notes passées), reprise après longue absence |
| Sonia | Création d'une campagne obligatoire pour lancer un one-shot, catalogue vide au premier lancement, confusion source/instance |
| Antoine | Document dans "Non classés" si dossier non résolu, types personnalisés absents du panneau de création rapide |
| Lucas | Toute demande de compte ou d'email, expiration silencieuse de l'accès invité, friction de migration en fin de soirée |

### Opportunités récurrentes

Patterns récurrents identifiés à travers l'ensemble des journeys :

- **Accès immédiat sans friction** (Lucas, Émilie) : priorité au lien, au nom seul, à l'absence de confirmation.
- **Indicateurs d'état visibles en permanence** (Thomas) : visibilité des documents, état des liens membres.
- **Auto-save systématique** (Émilie, Nadia) : jamais de perte de données sans action volontaire.
- **Panneau de création réduit au minimum vital** (Émilie) : un champ, le titre, rien d'autre visible.
- **Accès à la fonctionnalité depuis son contexte naturel** (tous) : pas de navigation vers un écran dédié.
- **Mode édition sans engagement** (Thomas, Sonia) : tester la config sans créer une session, sans archiver.
