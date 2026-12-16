---
type: feature
title: "Sessions : besoin"
description: Ce que le MJ et le joueur veulent faire pendant une séance, cas d'utilisation par cas d'utilisation.
---

# Sessions : besoin

Cette page raconte les cas UC-06, UC-07, UC-08, UC-09 et UC-12, puis le parcours de chacun. Rien n'est
encore codé. Les règles sont dans [les règles](regles.md), les scénarios de test dans
[l'acceptation](acceptation.md), les mots dans le [glossaire](../../reference/glossaire.md).

« MJ » désigne le propriétaire de l'espace. Le rôle `GM` aura les mêmes droits sur les sessions, après le
MVP.

## UC-06 — Utiliser la vue session

**But** : conduire une partie depuis un seul écran, sans casser le rythme de la table. En préparation, on
prend le temps de fouiller. En séance, l'information doit arriver tout de suite.

**Acteurs** : le MJ ; les joueurs, en lecture, dans leur propre vue.

**Préconditions**

- Un espace partagé existe : campagne ou one-shot.
- Le MJ en est le propriétaire, avec un compte ou en mode local. La vue joueur demande que le MJ ait un
  compte.

### Déroulement de la vue du MJ

1. Le MJ choisit « Lancer une session » depuis son espace.
2. Il saisit un titre, et choisit un scénario s'il le veut.
3. La session commence aussitôt, en `LIVE`.
4. La vue s'ouvre avec les panneaux qu'il a configurés.
5. Il parcourt ses dossiers et lit ses documents : PNJ, lieux, scènes.
6. Il prend des notes de session. Elles sont privées MJ, et la plus récente est en tête.
7. Il épingle les documents qu'il veut garder sous la main.
8. Il crée un élément à la volée (UC-07), ou partage une information (UC-08).
9. Il termine la session, qui passe en `CLOSED`. Il peut encore ajouter des notes et écrire un résumé.

La vue est un tableau de bord que le MJ compose. Certains mettent leurs PNJ en avant, d'autres leurs lieux.
L'application n'impose aucune structure : elle se souvient des dossiers choisis et de leur ordre.

| Zone | Ce qu'elle apporte |
|---|---|
| Panneaux de dossiers | Les documents de chaque dossier choisi, en résumé : titre et type |
| Notes de session | Une saisie libre, toujours à portée |
| Documents épinglés | Les favoris de la séance, ouverts en lecture rapide |
| Recherche | Les documents de l'espace par leur titre, ceux de la session en premier (UC-14) |

Un scénario associé apparaît dans le panneau de son dossier.

### Déroulement de la vue du joueur

1. Le joueur ouvre l'espace ou la session pendant qu'elle est `LIVE`.
2. Il voit les documents partagés, jamais les notes en privé MJ.
3. Sa vue change en direct quand le MJ partage ou retire un document.

Cette vue est celle d'UC-12, avec la mise à jour en direct en plus.

### Alternatives de la vue session

- **A1 — Sans scénario.** Le MJ laisse le champ vide et improvise. Rien n'est mis en avant.
- **A2 — Créer un élément.** Le MJ ouvre la création rapide (UC-07).
- **A3 — Chercher un élément.** Le MJ cherche par titre (UC-14) et peut épingler le résultat, sauf une
  note de session (RB-06-17).
- **A4 — Partager en direct.** Le document devient visible des joueurs et s'épingle (UC-08).
- **A5 — Reprendre.** Après une coupure, la session est toujours `LIVE`, dans la limite des 24 heures sans
  action de R-SES-32. Le MJ la rouvre avec ses notes, ses épinglés et ses panneaux.
- **A6 — Épingler ou retirer.** Le document entre dans les épinglés ou les quitte. Il ne change pas dans
  l'espace. Une note de session ne s'épingle pas.
- **A7 — Archiver.** Le MJ archive une session terminée. L'application prévient que c'est définitif, puis
  tout passe en lecture seule, y compris ses notes (R-SES-35). Tant que l'accès d'un invité dure, le MJ peut
  encore le révoquer (R-SES-37). Rien d'autre n'archive une session : ni un
  délai, ni l'archivage de l'espace.

### Exceptions de la vue session

- **E1 — Réseau coupé.** La note reste sur l'appareil, un signal discret le dit, et l'envoi se fait au
  retour du réseau.
- **E2 — Un joueur vise la vue du MJ.** L'accès est refusé, et le joueur est ramené à sa vue.
- **E3 — Session non `LIVE`.** En `CLOSED`, le MJ peut encore ajouter des notes, créer des éléments,
  épingler, partager et écrire le résumé. En `ARCHIVED`, rien ne se modifie. Il retrouve l'une et l'autre
  dans les sessions passées de la vue campagne.
- **E4 — Session sans scénario.** La vue marche de la même façon, sans scénario mis en avant.

**Résultat** : les notes et les épinglés sont gardés avec la session. Elle reste `LIVE` jusqu'à
ce que le MJ la termine, ou 24 heures après sa dernière action (R-SES-32), puis `CLOSED` tant qu'il ne l'archive pas.

### Stories de la vue session

```mermaid
flowchart TD
    A["Lancer une session"] --> B["Saisir un titre<br/>Choisir un scénario, si voulu"]
    B --> C["Session LIVE"]
    C --> D["Vue session<br/>avec les panneaux configurés"]
    D --> E{Action du MJ}
    E -->|Configurer les panneaux| F["Choisir et ordonner<br/>les dossiers"]
    F --> D
    E -->|Ouvrir un dossier| G["Lire les documents"]
    G --> H["Le MJ voit tout ce qu'il peut lire<br/>Le joueur, le partagé"]
    E -->|Prendre une note| I["Note de session<br/>privée MJ"]
    I --> J{Rendre visible ?}
    J -->|Oui| K["Visible par les joueurs"]
    J -->|Non| L["Privée MJ"]
    E -->|Épingler| M["Document dans les épinglés"]
    E -->|Terminer| O["Session CLOSED"]
    O --> P{Notes après coup ?}
    P -->|Oui| Q["Le MJ ajoute des notes"]
    P -->|Non| R{Archiver ?}
    Q --> R
    R -->|Oui| S["Session ARCHIVED<br/>lecture seule"]
    R -->|Non| T["Reste CLOSED"]
    D --> U["Vue joueur pendant LIVE<br/>documents partagés"]
```

```mermaid
flowchart LR
    US0601["US-06-01<br/>Lancer"]
    US0602["US-06-02<br/>Configurer les panneaux"]
    US0603["US-06-03<br/>Parcourir les dossiers"]
    US0604["US-06-04<br/>Prendre des notes"]
    US0605["US-06-05<br/>Épingler"]
    US0606["US-06-06<br/>Terminer"]
    US0607["US-06-07<br/>Vue joueur"]
    US0608["US-06-08<br/>Notes du joueur<br/>après le MVP"]
    US0609["US-06-09<br/>Reprendre"]
    US0610["US-06-10<br/>Notes après coup"]
    UC05["UC-05<br/>Dossiers"]
    UC07["UC-07<br/>À la volée"]
    UC08["UC-08<br/>Partage"]
    UC09["UC-09<br/>Accès joueur"]
    US0601 --> US0602
    US0601 --> US0603
    US0601 --> US0604
    US0601 --> US0605
    US0601 --> US0606
    US0601 --> US0609
    US0606 --> US0610
    US0607 -.-> US0608
    UC09 --> US0607
    UC05 --> US0603
    UC07 --> US0605
    UC08 --> US0605
```

## UC-07 — Créer un élément à la volée

**But** : créer un document en quelques secondes, avec un seul titre, quand les joueurs vont là où rien
n'était prévu.

**Acteur** : le MJ.

**Préconditions** : une session `LIVE` ou `CLOSED`, avec un compte ou en mode local.

### Déroulement de la création à la volée

1. Le MJ ouvre la création rapide, d'un clic ou au clavier.
2. Il choisit : note de session, document libre, ou document typé (PNJ, lieu, personnage joueur…).
3. Il saisit un titre et valide.
4. Le document est créé dans l'espace de la session, privé MJ, dans le dossier qui convient à son type.
5. En `LIVE`, un document s'épingle de lui-même, et le MJ peut le retirer d'un geste. Une note de session
   se rattache à la session sans s'épingler.
6. Le MJ complète l'élément plus tard.

### Alternatives de la création à la volée

- **A1 — PNJ.** Un nom suffit.
- **A2 — Personnage joueur.** Un nom suffit. Le MJ l'associera à un joueur plus tard (UC-11).
- **A3 — Note de session.** Elle se rattache à la session, jamais aux épinglés.
- **A4 — Autre document.** Lieu, faction, objet, élément d'univers : un titre suffit.
- **A5 — Après la partie.** Depuis une session `CLOSED`, la création marche de la même façon. Rien ne
  s'épingle tout seul ; le MJ épingle à la main s'il le souhaite.

### Exceptions de la création à la volée

- **E1 — Titre vide**, ou fait d'espaces : la création est refusée.
- **E2 — Session `ARCHIVED`** : la création est impossible.

**Résultat** : l'élément existe dans l'espace, se lit aussitôt dans la vue session et se complète ensuite.

### Stories de la création à la volée

```mermaid
flowchart TD
    A["Créer, depuis la vue session"] --> C{Choix}
    C -->|Note de session| D["Titre"]
    C -->|PNJ| E["Nom seul"]
    C -->|Personnage joueur| F["Nom, sans joueur associé"]
    C -->|Document libre ou autre type| G["Titre"]
    D --> N["Note créée, privée MJ"]
    E --> H["Document créé, privé MJ"]
    F --> H
    G --> H
    N --> O["Rattachée à la session<br/>jamais épinglée"]
    H --> I{Session LIVE ?}
    I -->|Oui| J["Épinglé, retirable d'un geste"]
    I -->|Non, CLOSED| K["Épinglage à la main, si voulu"]
    O --> L["Rangé dans son dossier"]
    J --> L
    K --> L
    L --> M["Le MJ complète plus tard"]
```

```mermaid
flowchart LR
    US0701["US-07-01<br/>Créer en session LIVE"]
    US0702["US-07-02<br/>Ajouter en session CLOSED"]
    UC06["UC-06<br/>Vue session"]
    UC05["UC-05<br/>Dossiers"]
    UC06 --> US0701
    UC06 --> US0702
    UC05 --> US0701
    US0701 --> US0702
```

## UC-08 — Partager une information

**But** : montrer un document aux joueurs sans exposer le reste de la préparation.

**Acteurs** : le MJ ; les joueurs, qui lisent.

**Préconditions** : un espace partagé en ligne, et un document du MJ. Le partage demande un compte.

### Déroulement du partage

1. Le MJ ouvre un document et choisit « Partager ».
2. L'application dit que tous les membres et les invités actifs le verront.
3. Le MJ valide. Depuis la vue session, le geste suffit : aucune confirmation ne coupe la partie.
4. Les joueurs voient le document, dans leur vue joueur.

Le partage dure : il reste en place entre les séances, jusqu'à ce que le MJ le retire. Il vaut pour tout le
groupe. La [vision](../../../conception/vision/vision.md)
dit pourquoi le MVP ne partage pas joueur par joueur.

### Alternatives du partage

- **A1 — Retirer le partage.** Le document redevient privé MJ. S'il était épinglé, il le reste.
- **A2 — Partager une note de session.** Elle devient visible comme tout autre document, sans s'épingler.
- **A3 — Partager depuis la vue session.** En `LIVE`, le document partagé s'épingle aussi. En `CLOSED`, il
  est partagé sans être épinglé.
- **A4 — Partager un récapitulatif.** Le MJ écrit un document après la séance et le partage comme les
  autres.

### Exceptions du partage

- **E1 — Document déjà partagé.** Rien ne change, et l'application le dit.
- **E2 — Accès du joueur terminé.** Un invité expiré ou révoqué ne lit plus rien.

**Résultat** : les joueurs autorisés lisent le document, et tout le reste demeure caché.

### Stories du partage

```mermaid
flowchart TD
    A["Le MJ choisit un document"] --> B{Depuis où ?}
    B -->|L'espace| C["Partager, puis confirmer"]
    B -->|La vue session| D["Partager, sans confirmation"]
    C --> E["Visible par les joueurs"]
    D --> E
    E --> F{"Depuis une session LIVE,<br/>document durable ?"}
    F -->|Oui| G["Épinglé aussi<br/>les joueurs le voient en direct"]
    F -->|Non| H["Visible, sans épinglage"]
    G --> K{Retirer le partage ?}
    H --> K
    K -->|Oui| M["De nouveau privé MJ<br/>s'il était épinglé, il le reste"]
    K -->|Non| N["Le partage dure<br/>entre les séances aussi"]
```

```mermaid
flowchart LR
    US0801["US-08-01<br/>Partager"]
    US0802["US-08-02<br/>Retirer le partage"]
    US0803["US-08-03<br/>Partager en session"]
    UC06["UC-06<br/>Vue session"]
    UC07["UC-07<br/>À la volée"]
    UC03["UC-03<br/>Scénario"]
    UC06 --> US0803
    UC07 --> US0803
    UC03 --> US0801
    US0801 --> US0802
    US0801 --> US0803
```

## UC-09 — Entrer par un lien

**But** : faire entrer un joueur sans le perdre en route. C'est le MJ qui choisit Haversack, pas le joueur.
Lucas a déjà D&D Beyond, Discord et un carnet : si le lien mène à une inscription, il ferme l'onglet.

**Acteurs** : le joueur ; le MJ, qui envoie le lien.

**Préconditions** : un espace partagé en ligne, donc un MJ avec un compte. Un espace personnel n'a pas de
joueurs.

| Lien | Donne | Compte du joueur | Dure |
|---|---|---|---|
| Lien de session, créé dans la vue session | la session, et les documents partagés de l'espace | inutile | la séance, plus 24 heures |
| Lien d'espace, créé dans les paramètres (UC-11) | une place de membre | obligatoire | jusqu'à ce que le MJ la retire |

### Déroulement A, par un lien de session

1. Le MJ crée le lien et l'envoie par le moyen de son choix.
2. Le joueur l'ouvre. Il voit le nom de l'espace, celui du MJ, et ce que deviennent ses données. Le nom de
   la session ne s'affiche jamais ici (R-SPA-49), et aucun document encore.
3. Il saisit un nom d'affichage et atteste avoir au moins 16 ans (R-SPA-33). Ni adresse, ni mot de passe.
4. Il entre dans la vue joueur. Son accès est personnel : le MJ peut le révoquer sans toucher aux autres.
5. Son accès prend fin 24 heures après la fin de la session.

### Déroulement B, par un lien d'espace

1. Le MJ crée le lien dans les paramètres de la campagne et l'envoie.
2. Le joueur l'ouvre. Sans compte connecté, il voit le même écran, avec le nom de l'espace et celui du MJ,
   puis il se connecte ou crée un compte (UC-10).
3. Il devient membre aussitôt : le lien vaut l'accord du MJ. Avec l'offre gratuite, il faut une place libre (E2).
4. Il lit les documents partagés et l'historique des sessions, jusqu'à ce que le MJ retire sa place.

### Alternatives de l'entrée par un lien

- **A1 — Joueur déjà connecté.** Un lien de session ne lui demande pas de nom. S'il est membre, il entre avec
  sa place et son historique. Sinon, il reçoit un accès invité relié à son compte, qui finit comme les
  autres 24 heures après la session. S'il a un compte sans être connecté, il choisit « Se connecter » sur
  l'écran du lien, puis revient à la session de la même façon (R-SPA-50). S'inscrire depuis cet écran fait de
  même. Dans les deux cas, aucune demande ne part au MJ.
- **A2 — L'invité crée un compte depuis la vue joueur.** L'écran lui rappelle pourquoi : garder son accès.
  L'accès en cours suit le compte et garde la même échéance. Une demande part au MJ, que le compte soit neuf ou
  retrouvé (R-SPA-53). Pour devenir membre, il lui faut l'accord du MJ, ou un lien d'espace. Si l'espace est
  archivé entre-temps, l'accès suit le compte sans demande, et l'écran le dit (R-SPA-10).
- **A3 — Lien inutilisable.** Expiré, épuisé, révoqué, mal formé, ou celui d'un espace archivé ou en corbeille :
  l'écran dit « Ce lien n'est pas utilisable » et propose de contacter le MJ. Il ne dit pas pourquoi.
- **A4 — Accès encore valide.** Une personne déjà entrée, membre ou invitée, entre de nouveau même si le lien
  est expiré, épuisé, révoqué ou d'un espace archivé (RB-09-03, RB-11-06). Un lien mal formé ou d'un espace en
  corbeille refuse toujours.

### Exceptions de l'entrée par un lien

- **E1 — Lien invalide.** Même écran, même message.
- **E2 — Table pleine.** Avec l'offre gratuite du MJ, une session accepte six joueurs, membres et invités confondus.
  Le septième voit le même message, une fois son nom saisi s'il n'a pas de compte. Ce refus n'ajoute rien à ce que
  l'écran du lien montrait déjà. Cela vaut aussi pour un lien d'espace. Le MJ est prévenu, et l'offre Pro lui est
  présentée.

**Résultat** : sans compte, un accès à une session et un nom visible du MJ. Avec un lien d'espace, une place
de membre qui dure.

### Stories de l'entrée par un lien

```mermaid
flowchart TD
    MJ["Le MJ crée un lien, de session ou d'espace,<br/>et l'envoie"] --> A["Le joueur ouvre le lien"]
    A --> Z{"Accès encore valide, lien bien formé,<br/>espace hors corbeille ?"}
    Z -->|"Oui, à la session"| K
    Z -->|"Oui, membre par un lien d'espace"| M
    Z -->|Non| B{Lien utilisable ?}
    B -->|Non| E["Ce lien n'est pas utilisable<br/>Contacter le MJ"]
    B -->|Lien de session| G{Déjà connecté ?}
    B -->|Lien d'espace| L{Connecté à un compte ?}
    G -->|Non| S["Voit l'espace et le MJ"]
    S -->|Sans compte| H["Saisit un nom d'affichage<br/>et atteste ses 16 ans"]
    S -->|Se connecter ou créer un compte| G
    G -->|Oui, sans être membre| I["Entrée sans saisie de nom<br/>accès relié au compte, sans demande"]
    G -->|Oui, membre| X["Entre avec sa place de membre"]
    X --> K
    H --> T4{"Déjà six joueurs,<br/>offre gratuite ?"}
    I --> T4
    T4 -->|Oui| E2["Même message<br/>Le MJ est prévenu"]
    T4 -->|Non| J["Accès personnel à la session"]
    J --> K["Vue joueur de la session"]
    L -->|Oui| T5{"Déjà membre, offre Pro<br/>ou moins de six joueurs ?"}
    T5 -->|Oui| M["Membre de l'espace<br/>historique compris"]
    T5 -->|Non| E2
    L -->|Non| N["Voit l'espace et le MJ, puis<br/>se connecte ou crée un compte<br/>UC-10"]
    N --> T5
    K --> O{L'invité crée un compte<br/>depuis la vue joueur ?}
    O -->|Oui| P["L'accès suit le compte<br/>une demande part au MJ<br/>US-09-04"]
    P --> V{"Accord du MJ,<br/>et place libre ?"}
    V -->|Oui| M
    V -->|Pas encore| W["Garde son accès à la session<br/>même échéance"]
    O -->|Non| Q["Fin 24 h après la session"]
```

```mermaid
flowchart LR
    US0901["US-09-01<br/>Entrer sans compte"]
    US0902["US-09-02<br/>Lien inutilisable"]
    US0903["US-09-03<br/>Entrer comme membre"]
    US0904["US-09-04<br/>Créer un compte<br/>depuis l'accès invité"]
    UC08["UC-08<br/>Partage"]
    UC10["UC-10<br/>Compte"]
    UC11["UC-11<br/>Membres"]
    UC08 --> US0901
    US0901 --> US0902
    US0901 --> US0904
    UC10 --> US0903
    UC11 --> US0903
    UC10 --> US0904
```

## UC-12 — Consulter en tant que joueur

**But** : donner au joueur sa fiche et ce que le MJ a partagé, dès qu'il est entré.

**Acteur** : le joueur.

**Préconditions** : un accès actif, invité ou membre, à un espace partagé. UC-09 et UC-11 disent comment il
l'obtient.

### Déroulement de la consultation

1. Le joueur ouvre l'espace ou la session.
2. L'application vérifie son accès.
3. Si le MJ lui a associé un personnage, sa fiche s'affiche, même privée MJ.
4. Les documents partagés s'affichent.

### Alternatives de la consultation

- **A1 — Plusieurs personnages.** Le joueur choisit celui qu'il joue ce soir, et peut en changer à tout
  moment. Ce choix met une fiche en avant ; il ne change ni ses droits, ni les associations du MJ.
- **A2 — Accès à une seule session.** L'invité voit les documents partagés de l'espace, mais pas
  l'historique. Aucun joueur, même membre, ne parcourt les dossiers du MJ, ni ne sait ce qui est épinglé
  (R-SES-21).
- **A3 — Aucun personnage.** Le joueur lit les documents partagés. Un message lui dit que le MJ ne lui a pas
  encore associé de personnage.

### Exception de la consultation

- **E1 — Accès terminé.** La vue se ferme, et l'écran dit « Ce lien n'est pas utilisable ».

**Résultat** : le joueur lit sa fiche et les documents partagés, selon son accès.

### Stories de la consultation

Ce qui est couvert ailleurs : l'entrée par un lien (US-09-01 à US-09-04), la création du lien d'espace
(US-11-01) et l'association d'un personnage (US-11-04).

```mermaid
flowchart TD
    Entree["Le joueur entre"] --> Actif{Accès actif ?}
    Actif -->|Non| Renvoi["Écran d'erreur<br/>Ce lien n'est pas utilisable"]
    Actif -->|Oui| Perso{Personnages associés ?}
    Perso -->|Aucun| SansFiche["Vue sans fiche<br/>avec un message"]
    Perso -->|Un| Fiche["Fiche affichée<br/>US-12-01"]
    Perso -->|Plusieurs| Choix["Choix du personnage<br/>US-12-02"]
    Choix --> Fiche
    Fiche --> Portee{Quel accès ?}
    SansFiche --> Portee
    Portee -->|Une session| VueSession["Documents partagés<br/>Pas d'historique"]
    Portee -->|Membre| VueMembre["Documents partagés<br/>Historique des sessions"]
    Fiche --> Change{Changer de personnage ?}
    Change -->|Oui| Choix
```

```mermaid
flowchart LR
    US1201["US-12-01<br/>Lire sa fiche<br/>et les documents partagés"]
    US1202["US-12-02<br/>Choisir son personnage actif"]
    UC08["UC-08<br/>Partage"]
    UC09["UC-09<br/>Entrée par un lien"]
    UC11["UC-11<br/>Membres"]
    UC09 --> US1201
    UC11 --> US1201
    UC08 --> US1201
    US1201 --> US1202
```

## Parcours

Les notes vont de 1, pénible, à 5, agréable. Elles viennent des personas, pas de mesures. L'histoire de
chaque persona est dans [les parcours](../../../conception/parcours/README.md).

### UJ-UC-06 — Conduire une séance

Émilie improvise et prend beaucoup de notes. Thomas a préparé ses panneaux la veille. Nadia veut lancer en
moins de 30 secondes, sans rien configurer.

```mermaid
journey
    title Vue session
    section Lancement
        Ouvrir l'écran de lancement: 5: Émilie, Nadia
        Ouvrir l'écran de lancement: 4: Thomas
        Saisir le titre et choisir un scénario: 4: Émilie
        Saisir le titre et choisir un scénario: 5: Thomas
        Saisir le titre et choisir un scénario: 3: Nadia
        Arriver dans la session LIVE: 5: Émilie, Nadia
        Arriver dans la session LIVE: 3: Thomas
    section Navigation
        Découvrir les panneaux: 3: Émilie, Nadia
        Découvrir les panneaux: 5: Thomas
        Configurer les panneaux en direct: 2: Émilie, Nadia
        Configurer les panneaux en direct: 4: Thomas
        Retrouver un document dans un dossier: 4: Émilie
        Retrouver un document dans un dossier: 5: Thomas
        Retrouver un document dans un dossier: 2: Nadia
    section Notes et épinglés
        Prendre une note en privé MJ: 5: Émilie
        Prendre une note en privé MJ: 3: Thomas
        Prendre une note en privé MJ: 4: Nadia
        Rendre une note visible: 4: Émilie
        Rendre une note visible: 3: Thomas, Nadia
        Épingler un document: 4: Émilie, Thomas
        Épingler un document: 3: Nadia
        Retrouver un document épinglé: 5: Émilie
        Retrouver un document épinglé: 4: Thomas, Nadia
    section Fin
        Terminer la session: 4: Émilie, Thomas
        Terminer la session: 5: Nadia
        Ajouter une note après coup: 3: Émilie
        Ajouter une note après coup: 4: Thomas
        Ajouter une note après coup: 2: Nadia
        Archiver la session: 3: Émilie, Nadia
        Archiver la session: 4: Thomas
```

```mermaid
flowchart TD
    A["Écran de lancement"] --> B{Persona}
    B -->|Émilie| C["Titre seul, elle improvise"]
    B -->|Thomas| D["Titre et scénario<br/>panneaux déjà prêts"]
    B -->|Nadia| E["Titre, scénario ou non<br/>elle veut aller vite"]
    C --> F["Session LIVE"]
    D --> F
    E --> F
    F --> G["Vue session et ses panneaux"]
    G --> H{Les panneaux conviennent ?}
    H -->|Thomas, oui| I["Parcourt ses dossiers"]
    H -->|Émilie, peu importe| J["Prend des notes"]
    H -->|Nadia, à moitié| K["Cherche ses dossiers"]
    H -->|Thomas, rarement non| L["Change ses panneaux en direct"]
    L --> I
    I --> M["Retrouve le document"]
    K --> O{Trouvé ?}
    O -->|Oui| M
    O -->|Non| P["Recherche, UC-14"]
    P --> Q["Épingle le document"]
    M --> Q
    J --> NA["Note rattachée à la session<br/>jamais épinglée"]
    Q --> S["Termine la session<br/>CLOSED"]
    NA --> S
    S --> T{Notes après coup ?}
    T -->|Oui| U["Ajoute des notes"]
    T -->|Non| AR{Archiver ?}
    U --> AR
    AR -->|Oui| V["Session ARCHIVED"]
    AR -->|Non| W["Reste CLOSED"]
```

**Ce qui freine, et la réponse**

| Moment | Qui | Frein | Réponse |
|---|---|---|---|
| Lancer | Tous | Trop d'étapes avant le bouton | Un clic depuis l'espace |
| Choisir un scénario | Thomas, Sonia | Le champ semble obligatoire | « Facultatif » écrit sur le champ |
| Première ouverture | Thomas | Panneaux dans un ordre inattendu | Une invitation à les configurer |
| Configurer en direct | Émilie, Nadia | L'accès ne se voit pas | Une action dans la barre de la vue |
| Parcourir un dossier plein | Thomas, Nadia | Résumés trop pauvres | Titre et type en résumé, le reste à l'ouverture sur place |
| Prendre une note | Émilie | Saisie cachée sous les panneaux | Zone de notes toujours visible |
| Rendre une note visible | Émilie, Thomas | Action cachée dans un menu | Action posée sur la note |
| Épingler | Tous | Geste peu évident | Action posée sur le document |
| Retrouver un épinglé | Émilie, Nadia | Panneau en bas de page | Panneau à place fixe |
| Terminer | Nadia | Confirmation lourde | Une seule confirmation, simple |
| Ajouter une note après coup | Thomas | Il se croit encore en `LIVE` | Statut toujours affiché |
| Archiver | Thomas | Geste définitif mal compris | Avertissement clair avant de valider |

**Signes de réussite**

- La session est lancée en moins de 30 secondes.
- Les panneaux reviennent dans le même ordre d'une séance à l'autre.
- Un document est retrouvé et épinglé en moins de trois clics.
- Rien ne manque après la clôture : ni note, ni épinglé.

**D'une étape à l'autre.** La vue session montre le contenu préparé dans l'espace tel quel, avec les noms de
dossiers du moment. Créer, partager ou chercher se fait sans quitter la vue.

### UJ-UC-07 — Créer sans ralentir la table

Émilie invente un PNJ en moins de cinq secondes. Antoine crée un élément du bon type, pour le retrouver
ensuite. Nadia note après la partie ce qu'elle a oublié.

```mermaid
journey
    title Créer un élément à la volée
    section Ouvrir
        Repérer le bouton de création: 4: Émilie
        Repérer le bouton de création: 3: Antoine
        Repérer le bouton de création: 2: Nadia
        Ouvrir la création rapide: 5: Émilie
        Ouvrir la création rapide: 4: Antoine
        Ouvrir la création rapide: 3: Nadia
    section Créer
        Choisir le type: 4: Émilie
        Choisir le type: 5: Antoine
        Choisir le type: 3: Nadia
        Saisir le titre et valider: 5: Émilie
        Saisir le titre et valider: 4: Antoine, Nadia
        Voir le document créé: 5: Émilie, Antoine
        Voir le document créé: 4: Nadia
    section Après la partie
        Retrouver le document dans son dossier: 3: Émilie
        Retrouver le document dans son dossier: 5: Antoine
        Retrouver le document dans son dossier: 4: Nadia
        Compléter le document: 2: Émilie
        Compléter le document: 4: Antoine
        Compléter le document: 3: Nadia
```

```mermaid
flowchart TD
    A["Vue session, LIVE ou CLOSED"] --> B{Besoin}
    B -->|Émilie, PNJ imprévu| C["Choisit PNJ<br/>saisit le nom"]
    B -->|Antoine, type précis| D["Choisit le type, par exemple un lieu<br/>saisit le nom"]
    B -->|Note de session| NS["Choisit la note<br/>saisit le titre"]
    B -->|Nadia, après la partie| E["Choisit une note durable<br/>saisit le titre"]
    Z["Session ARCHIVED"] --> X["Création impossible"]
    C --> F["Document privé MJ<br/>dans le dossier de son type"]
    D --> F
    E --> F
    NS --> NSA["Note rattachée à la session<br/>jamais épinglée"]
    F --> I{Session LIVE ?}
    I -->|Oui| K["Épinglé"]
    I -->|Non, CLOSED| J["Non épinglé"]
    K --> M["La partie continue"]
    NSA --> M
    M --> N["Après la partie, le MJ<br/>retrouve l'élément dans son dossier"]
    J --> N
    N --> O["Il le complète"]
```

| Moment | Qui | Frein | Réponse |
|---|---|---|---|
| Trouver le bouton | Émilie | Caché dans un menu | Toujours visible dans la barre |
| Ouvrir | Tous | Panneau lent | Ouverture immédiate, sans animation qui bloque |
| Choisir le type | Antoine | Liste longue | Types fréquents et récents en tête |
| Saisir | Émilie, Nadia | Trop de champs, qui semblent obligatoires | Un seul champ obligatoire, le titre, avec le choix du type à côté |
| Valider | Émilie, Antoine | L'épinglage passe inaperçu | Un signal bref le confirme |
| Retrouver | Antoine | Document dans « Non classés » | Dossier choisi d'après le type |
| Compléter | Antoine | Élément perdu parmi les autres | Un filtre sur les documents créés en session, à étudier |
| Créer après la partie | Nadia | Elle ignore que c'est possible | Bouton actif en `CLOSED`, statut affiché |

La note de session et la note durable se ressemblent. L'écran doit dire la différence en clair :
la zone de notes ne crée que des notes de session (R-SES-34).

### UJ-UC-08 — Révéler au bon moment

Émilie partage sur le vif. Thomas révèle à l'instant choisi. Nadia montre une aide de jeu de temps en temps.

```mermaid
journey
    title Partager une information
    section Trouver le document
        Ouvrir un document de l'espace: 5: Thomas
        Ouvrir un document de l'espace: 4: Nadia
        Le trouver depuis la vue session: 4: Émilie
        Le trouver depuis la vue session: 3: Thomas
    section Partager
        Choisir Partager: 5: Thomas, Émilie, Nadia
        Confirmer si demandé: 3: Thomas
        Confirmer si demandé: 2: Émilie
        Confirmer si demandé: 4: Nadia
        Voir la confirmation: 4: Thomas, Émilie
        Voir la confirmation: 3: Nadia
    section Vérifier
        Document visible dans l'espace: 5: Thomas
        Document visible dans l'espace: 4: Nadia
        Document épinglé en session: 5: Émilie
        Document épinglé en session: 4: Thomas
    section Retirer
        Retrouver le document partagé: 4: Thomas
        Retrouver le document partagé: 3: Nadia
        Choisir Retirer le partage: 5: Thomas
        Choisir Retirer le partage: 4: Nadia
        Voir qu'il est de nouveau privé: 4: Thomas, Nadia
```

Le déroulement est dessiné avec [les stories du partage](#stories-du-partage).

| Qui | Frein | Réponse |
|---|---|---|
| Émilie | Une confirmation coupe la partie | Aucune confirmation en session |
| Thomas | Il ne sait pas d'un coup d'œil ce qui est partagé | Un repère de visibilité sur chaque document |
| Émilie | L'épinglage automatique passe inaperçu | Un signal bref confirme les deux |
| Tous | « Retirer le partage » se trouve mal | La même place que « Partager » |

### UJ-UC-09 — Rejoindre la table

Lucas n'a pas de compte : c'est le cas décisif. Émilie et Thomas envoient le lien.

```mermaid
journey
    title Rejoindre une table
    section Le MJ envoie le lien
        Ouvrir la vue session: 5: Émilie
        Ouvrir la vue session: 4: Thomas
        Créer un lien de session: 5: Émilie, Thomas
        Copier le lien et l'envoyer: 5: Émilie
        Copier le lien et l'envoyer: 4: Thomas
    section Le joueur entre
        Ouvrir le lien: 5: Lucas
        Voir une page sans inscription: 5: Lucas
        Saisir un nom d'affichage: 4: Lucas
        Arriver dans la vue joueur: 5: Lucas
    section Il consulte
        Lire les documents partagés: 5: Lucas
    section Il devient membre
        Créer un lien d'espace: 5: Thomas
        Envoyer le lien: 5: Thomas
        Créer un compte si besoin: 3: Lucas
        Lire l'historique: 5: Lucas
    section Le lien ne marche plus
        Ouvrir un lien expiré: 2: Lucas
        Lire le message: 3: Lucas
        Demander un nouveau lien au MJ: 3: Lucas
```

Le déroulement est dessiné avec [les stories de l'entrée par un lien](#stories-de-lentrée-par-un-lien).

| Qui | Frein | Réponse |
|---|---|---|
| Lucas | On lui redemande un nom alors qu'il est connecté | L'entrée reconnaît son compte |
| Lucas | Il ignore quand son accès finit | « Accès valide jusqu'au… » dans sa vue, une fois la session terminée |
| Lucas | Créer un compte en fin de soirée est pénible | Un parcours court, qui dit ce qu'il garde |
| Lucas | Il ne sait pas pourquoi le lien échoue | Un message sobre, avec une chose à faire : contacter le MJ |
| Thomas | Il ne sait plus quels liens sont actifs | L'état de chaque lien avec les membres (UC-11) |

Deux idées à garder : copier le lien en un clic sans quitter la vue session, et proposer un compte par un
bandeau discret, une fois par session au plus.

### UJ-UC-12 — Retrouver sa fiche

Lucas découvre sa fiche. Thomas est joueur ce soir, avec deux personnages.

```mermaid
journey
    title La vue du joueur
    section Lucas, membre
        Arriver dans la vue joueur: 5: Lucas
        Lire les documents partagés: 5: Lucas
        Trouver sa fiche: 4: Lucas
        Lire sa fiche: 4: Lucas
    section Lucas, invité d'une session
        Arriver par un lien de session: 5: Lucas
        Lire les documents partagés: 5: Lucas
        Constater l'absence d'historique: 2: Lucas
    section Thomas et ses deux personnages
        Arriver dans la vue joueur: 5: Thomas
        Voir le choix entre Veran et Kael: 4: Thomas
        Choisir celui de ce soir: 4: Thomas
        Lire sa fiche: 5: Thomas
        Passer à l'autre personnage: 3: Thomas
```

Le déroulement est dessiné avec [les stories de la consultation](#stories-de-la-consultation).

| Qui | Frein | Réponse |
|---|---|---|
| Lucas | Pas de fiche, et pas d'explication | « Le MJ ne vous a pas encore associé de personnage. » |
| Lucas | Il ne comprend pas l'absence d'historique | Un libellé dit que son accès vaut pour cette session, et comment l'étendre |
| Thomas | Le choix du personnage le retarde | Un choix en un geste, modifiable ensuite |
| Thomas | Le MJ ne sait pas qui il joue | Après le MVP, si les entretiens le demandent |

## À vérifier en entretien

Les questions sur la vue session, le partage et l'accès du joueur sont dans
[l'annexe du guide d'entretien](../../../conception/decouverte/guide-d-entretien.md#annexe--questions-par-use-case).

## Après le MVP

La [matrice de priorités](../../../conception/vision/matrice-de-priorites.md) donne le rang de chacun.

| Sujet | Ce qui est déjà fixé |
|---|---|
| Notes de session du joueur (US-06-08) | « En tant que joueur, je veux prendre des notes visibles de moi seul. » Elles seront `PLAYER_PRIVATE`, cachées au MJ (RB-06-26), écrites seulement en `LIVE` (RB-06-27), et un invité devra avoir un personnage associé (RB-06-28). Cas de recette CR-UC06-17, CR-UC06-22, CR-UC06-23, CR-UC06-24 |
| Durée de vie de ces notes | Elles suivent leur auteur, jamais le personnage (RB-12-02) : un joueur qui reprend un personnage n'hérite de rien (CR-UC12-04, CR-UC12-12). La création d'un compte les garde (RB-09-14). Sans compte, elles sont effacées à la fin de l'accès (RB-09-19, CR-UC09-16), et l'invité est averti à temps (RB-09-22) |
| Notes libres, sans personnage | Refusées d'abord : une note demande un personnage associé (RB-12-03) |
| Notes d'un invité gardées d'une session à l'autre | Rien de décidé |
| Personnage actif gardé entre les sessions | Au MVP, c'est un choix de l'écran, non enregistré |
| Personnage actif visible du MJ | Ce serait un état de la session, pas de l'appartenance |
| Notification au joueur lors d'un partage, ou au MJ quand un joueur se connecte | AR-06 fixe le principe : rien d'actif au MVP |
| Modèle de vue session, réutilisable d'un espace à l'autre | — |
| Historique des partages | — |
| Récapitulatif envoyé à l'invité par e-mail | Demande une adresse, que l'invité ne donne pas |
| Partage pour un seul joueur ou personnage | Si des tables sont bloquées par le partage au groupe |

Un partage qui expirerait tout seul et l'accord manuel du MJ avant chaque entrée par un lien ne sont pas
prévus.
