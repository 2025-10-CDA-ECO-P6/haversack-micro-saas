---
type: feature
title: "Sessions : acceptation"
description: Les scénarios qui disent quand la feature sessions est faite, story par story.
---

# Sessions : acceptation

Un scénario par comportement attendu. Les étiquettes relient chacun à sa story, à ses règles et à son cas de
recette. Rien n'est codé : aucun de ces scénarios n'a encore de test.

`PUBLIC` se lit « visible par les joueurs », `GM_ONLY` « privé MJ ». « Vue session » désigne l'écran du MJ,
« vue joueur » celui du joueur. Les scénarios des notes du joueur viendront avec elles,
[après le MVP](besoin.md#après-le-mvp).

## UC-06 — Vue session

### US-06-01 — Lancer une session

En tant que MJ, je veux lancer une session avec un titre et, si je le veux, un scénario, afin d'arriver tout
de suite dans la vue session.

```gherkin
@US-06-01 @RB-06-02 @CR-UC06-01
Scénario : Le MJ lance une session avec un scénario
  Étant donné que le MJ dispose d'un espace avec un scénario "Nuit des Ombres"
  Quand il lance une session intitulée "Séance 3" avec ce scénario
  Alors la session est créée en LIVE et porte ce scénario
  Et la vue session s'ouvre avec les panneaux configurés

@US-06-01 @RB-06-03 @CR-UC06-02
Scénario : Le MJ lance une session sans scénario
  Étant donné que le MJ dispose d'un espace
  Quand il lance une session intitulée "Improvisation" sans scénario
  Alors la session est créée en LIVE, sans scénario
  Et la vue session s'ouvre

@US-06-01 @RB-06-01 @CR-UC06-03
Scénario : Un titre vide est refusé au lancement
  Étant donné que le MJ est sur l'écran de lancement
  Quand il valide sans titre, ou avec des espaces seulement
  Alors aucune session n'est créée
  Et un message d'erreur est affiché

@US-06-01 @R-SES-02
Scénario : Une seule session en cours par espace
  Étant donné qu'une session de l'espace est en LIVE
  Quand le MJ en lance une autre dans le même espace
  Alors le lancement est refusé
  Et l'écran propose de reprendre la session en cours

@US-06-01 @R-SES-01
Scénario : Pas de session dans un espace personnel
  Étant donné que le MJ est dans son espace personnel
  Quand il tente d'y lancer une session
  Alors le lancement est refusé

@US-06-01 @R-SES-06
Scénario : Pas de session dans un espace archivé
  Étant donné que l'espace est archivé
  Quand le MJ tente d'y lancer une session
  Alors la réponse est 409
```

### US-06-02 — Configurer les panneaux

En tant que MJ, je veux choisir et ordonner les dossiers mis en avant, afin d'avoir les bonnes informations
sous les yeux.

```gherkin
@US-06-02 @RB-06-05 @RB-06-07b @CR-UC06-04
Scénario : Le MJ configure ses panneaux sans lancer de session
  Étant donné que le MJ est sur son espace
  Quand il ouvre la vue session en mode configuration
  Alors il peut ajouter, retirer et réordonner les panneaux
  Et chaque changement s'enregistre sans action de sa part
  Et aucune session n'est créée

@US-06-02 @RB-06-05 @R-SES-09 @CR-UC06-05
Scénario : Le MJ change ses panneaux pendant une session
  Étant donné qu'une session est en LIVE
  Quand le MJ change ses panneaux depuis la vue session
  Alors le changement est visible et enregistré aussitôt
  Et la session reste en LIVE, sans interruption

@US-06-02 @RB-06-06 @CR-UC06-06
Scénario : La configuration tient d'une session à l'autre
  Étant donné que le MJ a configuré ses panneaux
  Quand il lance une nouvelle session
  Alors les mêmes panneaux s'affichent, dans le même ordre

@US-06-02 @RB-06-07 @R-SES-08
Scénario : La configuration de départ
  Étant donné un nouvel espace partagé, jamais configuré
  Quand le MJ ouvre la vue session
  Alors les panneaux sont Personnages, Joueurs, Scénarios et Notes
  Et "Non classés" n'y figure pas

@US-06-02 @R-SES-11
Scénario : Un dossier supprimé quitte la vue
  Étant donné un panneau "Factions" et un document épinglé rangé dans ce dossier
  Quand le MJ supprime le dossier "Factions"
  Alors le panneau disparaît
  Et le document reste épinglé
```

### US-06-03 — Parcourir les dossiers en session

En tant que MJ, je veux parcourir mes dossiers depuis la vue session, afin de trouver une information sans en
sortir.

```gherkin
@US-06-03 @RB-06-08 @RB-06-10 @CR-UC06-07
Scénario : Le MJ consulte un dossier pendant la session
  Étant donné qu'une session est en LIVE et que le dossier "PNJ" est mis en avant
  Quand le MJ ouvre le panneau "PNJ"
  Alors les documents du dossier s'affichent en résumé, avec leur titre et leur type
  Et la vue session reste ouverte

@US-06-03 @RB-06-09 @CR-UC06-08 @CR-TRANS-07
Scénario : Le joueur ne voit pas les documents non partagés
  Étant donné qu'une session est en LIVE
  Et que le document "Plan secret" n'est pas partagé
  Quand le joueur consulte la vue joueur
  Alors "Plan secret" n'y figure pas
```

### US-06-04 — Prendre des notes de session

En tant que MJ, je veux prendre des notes rapides et choisir celles que les joueurs voient, afin de garder la
trace de la partie.

```gherkin
@US-06-04 @RB-06-11 @R-SES-16 @CR-UC06-09 @CR-TRANS-05
Scénario : Le MJ crée une note en privé MJ
  Étant donné qu'une session est en LIVE
  Quand le MJ saisit une note "Ragnar ment sur son passé"
  Alors la note est créée en GM_ONLY et rattachée à la session, avec un titre tiré de la date
  Et elle n'est pas visible dans la vue joueur

@US-06-04 @RB-06-12 @RB-06-13 @CR-UC06-10
Scénario : Le MJ rend une note visible
  Étant donné une note de session en GM_ONLY
  Quand le MJ la rend visible par les joueurs
  Alors elle apparaît dans la vue joueur sans rechargement

@US-06-04 @RB-06-14 @CR-UC06-11
Scénario : Le réseau tombe pendant la saisie
  Étant donné que le MJ perd la connexion pendant qu'il écrit une note
  Quand il continue d'écrire
  Alors le texte est gardé sur l'appareil
  Et la note est envoyée d'elle-même au retour du réseau

@US-06-04 @R-SES-17
Scénario : La note trouve son dossier
  Étant donné que le MJ a supprimé le dossier de rôle NOTES
  Quand il crée une note de session
  Alors la note est rangée dans "Non classés"

@US-06-04 @R-SES-34 @R-SES-16
Scénario : La zone de notes ne crée que des notes de session
  Étant donné qu'une session est en LIVE
  Quand le MJ écrit dans la zone de notes, puis crée un document libre à la volée
  Alors le premier texte est une note rattachée à la session, sans épinglage
  Et le second est un document durable, épinglé et sans rattachement

@US-06-04 @R-SES-34 @R-LIB-07
Scénario : Le titre d'une note ne suit pas son texte
  Étant donné une note écrite dans la zone de notes le 15 mai 2026 à 21:34
  Quand le MJ en change le texte
  Alors son titre est toujours tiré du 15 mai 2026 à 21:34
```

### US-06-05 — Épingler un document

En tant que MJ, je veux épingler des documents, afin de garder sous la main ceux qui comptent ce soir.

```gherkin
@US-06-05 @RB-06-15 @CR-UC06-12
Scénario : Le MJ épingle un document
  Étant donné qu'une session est en LIVE et que le document "Carte du donjon" existe
  Quand le MJ épingle "Carte du donjon"
  Alors il apparaît dans les documents épinglés
  Et il n'a pas changé dans l'espace

@US-06-05 @RB-06-16 @CR-UC06-13
Scénario : Le MJ retire un document des épinglés
  Étant donné que "Carte du donjon" est épinglé
  Quand le MJ le retire
  Alors il quitte les documents épinglés
  Et il reste dans son dossier

@US-06-05 @RB-06-17 @CR-UC06-14
Scénario : Un document créé à la volée s'épingle
  Étant donné qu'une session est en LIVE
  Quand le MJ crée un document durable à la volée
  Alors le document s'ajoute aux épinglés

@US-06-05 @R-SES-14 @CR-TRANS-07
Scénario : Épingler ne partage pas
  Étant donné qu'un document GM_ONLY est épinglé dans la session
  Quand un joueur consulte la vue joueur
  Alors ce document n'y figure pas

@US-06-05 @R-SES-15
Scénario : Un document épinglé passe par la corbeille
  Étant donné un document épinglé que le MJ met en corbeille
  Quand le MJ consulte les épinglés
  Alors le document n'y figure plus
  Et il y revient si le MJ le restaure

@US-06-05 @R-SES-12
Scénario : Le MJ épingle après la partie
  Étant donné une session en CLOSED et un document "Carte du donjon" non épinglé
  Quand le MJ l'épingle
  Alors il apparaît dans les documents épinglés de cette session

@US-06-05 @RB-06-17 @R-SES-12
Plan du scénario : Une note de session ne s'épingle pas à la main
  Étant donné une session en <état> et une de ses notes
  Quand le MJ ouvre la note dans la vue session
  Alors l'action d'épingler n'y figure pas
  Et l'API refuse une demande directe, et les épinglés n'ont pas changé

  Exemples :
    | état   |
    | LIVE   |
    | CLOSED |

@R-SES-29
Scénario : Un document effacé quitte les sessions
  Étant donné une session en CLOSED, avec un document épinglé et une note rattachée
  Et une session en ARCHIVED, avec un autre document épinglé et un scénario joué
  Quand ces quatre documents sont effacés définitivement
  Alors aucune des deux sessions ne les cite encore
  Et les deux sessions gardent leur état
```

### US-06-06 — Terminer une session

En tant que MJ, je veux terminer la session, afin de la clore tout en pouvant encore la compléter.

```gherkin
@US-06-06 @RB-06-18 @CR-UC06-15 @CR-TRANS-04
Scénario : Le MJ termine la session
  Étant donné qu'une session est en LIVE
  Quand le MJ la termine
  Alors elle passe en CLOSED
  Et elle ne peut pas revenir en LIVE

@US-06-06 @R-SES-32
Scénario : Une session oubliée se termine d'elle-même
  Étant donné une session en LIVE, avec un invité, sans action du MJ depuis plus de 24 heures
  Quand le passage régulier a eu lieu
  Alors elle est en CLOSED
  Et l'accès de l'invité prend fin 24 heures plus tard
  Et le MJ, à son retour, lit qu'elle s'est terminée d'elle-même

@US-06-06 @R-SES-32
Scénario : Le message de fin automatique reste jusqu'à l'archivage
  Étant donné une session en CLOSED, qui s'est terminée d'elle-même
  Quand le MJ l'ouvre une deuxième fois
  Alors le message de fin automatique est encore affiché
  Quand il archive la session
  Alors le message n'est plus affiché

@US-06-06 @R-SES-32
Plan du scénario : Ce qui compte comme une action du MJ
  Étant donné une session en LIVE, lancée il y a 30 heures
  Et que le seul geste du MJ depuis est, il y a 12 heures : <geste>
  Quand le passage régulier a eu lieu
  Alors la session est en <état>

  Exemples :
    | geste                                             | état   |
    | écrire une note de la session                     | LIVE   |
    | modifier une de ses notes, depuis la bibliothèque | LIVE   |
    | partager un document                              | LIVE   |
    | retirer un partage, depuis la bibliothèque        | LIVE   |
    | corriger le titre de la session                   | LIVE   |
    | ouvrir la vue session, sans rien changer          | CLOSED |

@US-06-06 @R-SES-32
Scénario : Une partie étalée sur un week-end continue
  Étant donné une session lancée il y a 30 heures, où le MJ a pris une note il y a 12 heures
  Quand le passage régulier a eu lieu
  Alors la session est toujours en LIVE

@US-06-06 @R-SES-32
Scénario : Une session locale oubliée se termine à l'ouverture
  Étant donné une session en LIVE, en mode local, sans action du MJ depuis plus de 24 heures
  Quand le MJ ouvre l'application
  Alors la session est en CLOSED
  Et sa date de fin est celle de la dernière action du MJ, plus 24 heures
  Et un message lui dit qu'elle s'est terminée d'elle-même

@US-06-06 @R-SES-33
Scénario : Le MJ corrige le titre d'une session
  Étant donné une session en LIVE intitulée "Sénace 3"
  Quand le MJ la renomme "Séance 3"
  Alors le nouveau titre apparaît dans la vue joueur à sa relecture suivante
  Et la session reste en LIVE

@US-06-06 @RB-06-19 @CR-UC06-16
Scénario : Le MJ ajoute une note après la fin
  Étant donné qu'une session est en CLOSED
  Quand le MJ crée une note de session
  Alors la note est rattachée à cette session

@US-06-06 @RB-06-20 @RB-06-21 @CR-UC06-18 @CR-TRANS-04
Scénario : Le MJ archive la session
  Étant donné qu'une session est en CLOSED
  Quand le MJ l'archive et confirme l'avertissement
  Alors elle passe en ARCHIVED
  Et toute modification est refusée

@US-06-06 @R-SES-35
Plan du scénario : Les notes d'une session archivée sont figées
  Étant donné une note rattachée à une session en ARCHIVED
  Quand le MJ tente, depuis la bibliothèque, de <geste>
  Alors la demande est refusée
  Et la note se lit toujours, sans changement

  Exemples :
    | geste                    |
    | changer son titre        |
    | changer son texte        |
    | changer son type         |
    | changer ses tags         |
    | changer ses liens        |
    | changer son partage      |
    | la mettre en corbeille   |

@US-06-06 @R-SES-35
Scénario : Une note figée peut changer de dossier
  Étant donné une note d'une session en ARCHIVED, rangée dans le dossier "Notes"
  Quand le MJ supprime ce dossier et choisit "Non classés" pour ses documents
  Alors le dossier est supprimé, et la note est dans "Non classés"
  Et la note est toujours figée

@US-06-06 @R-SES-35 @R-SES-29
Plan du scénario : Une note déjà en corbeille suit la corbeille
  Étant donné une note rattachée à une session, et mise en corbeille
  Et que le MJ a ensuite archivé la session
  Quand <événement>
  Alors <résultat>

  Exemples :
    | événement                                    | résultat                                             |
    | le MJ la restaure dans les 30 jours          | elle revient dans la session et ne se modifie plus   |
    | les 30 jours passent sans restauration       | elle est effacée et la session ne la cite plus       |

@US-06-06 @R-SES-05
Scénario : Archiver l'espace n'archive pas ses sessions
  Étant donné un espace avec une session en CLOSED
  Quand le MJ archive l'espace, puis le désarchive
  Alors la session est toujours en CLOSED

@US-06-06 @RB-06-21
Scénario : Une session en cours ne s'archive pas
  Étant donné qu'une session est en LIVE
  Quand le MJ tente de l'archiver
  Alors l'archivage est refusé

@US-06-06 @R-SES-04
Scénario : Le résumé s'écrit après la séance
  Étant donné une session en CLOSED
  Quand le MJ écrit son résumé
  Alors le résumé est enregistré
  Et il ne figure pas dans la vue joueur

@US-06-06 @R-SES-04
Scénario : Pas de résumé pendant la séance
  Étant donné une session en LIVE
  Quand le MJ tente d'en écrire le résumé
  Alors l'écriture est refusée
```

### US-06-07 — Suivre la séance en tant que joueur

En tant que joueur, je veux suivre la session depuis ma vue, afin de lire ce que le MJ partage.

```gherkin
@US-06-07 @RB-06-22 @RB-06-23 @CR-UC06-19
Scénario : Le joueur ouvre la vue joueur
  Étant donné qu'une session est en LIVE et que le joueur est membre de l'espace
  Quand il ouvre la vue joueur
  Alors il voit les documents partagés

@US-06-07 @RB-06-24 @CR-UC06-20 @CR-TRANS-07
Scénario : Le joueur ne voit pas les notes en privé MJ
  Étant donné qu'une session est en LIVE et qu'elle a une note GM_ONLY
  Quand le joueur consulte la vue joueur
  Alors la note n'y figure pas

@US-06-07 @RB-06-04 @RB-06-22 @CR-UC06-21
Scénario : Pas de vue joueur en mode local
  Étant donné que la session est en mode local
  Quand un joueur cherche à la suivre
  Alors aucune vue joueur n'existe
  Et le MJ ne peut pas créer de lien

@US-06-07 @R-SES-03 @R-SES-10 @CR-UC06-28
Scénario : Le joueur vise la vue session du MJ
  Étant donné qu'un joueur a accès à la session
  Quand il ouvre l'adresse de la vue session
  Alors l'écran le ramène à la vue joueur
  Et l'API répond 404 pour la configuration de la vue
  Et elle répond 403 s'il tente de terminer la session

@US-06-07 @RB-06-25 @CR-UC06-29 @CR-TRANS-01
Scénario : Un document privé d'un joueur n'existe pas pour le MJ
  Étant donné un document PLAYER_PRIVATE dont le MJ n'est pas l'auteur
  Quand le MJ le demande par son identifiant, ou liste les documents de la session
  Alors la réponse est la même que pour un identifiant inconnu
  Et le document ne figure dans aucune liste, sans que rien ne le signale
```

### US-06-09 — Reprendre une session interrompue

En tant que MJ, je veux reprendre une session coupée par le réseau ou une fermeture, afin de ne rien perdre.

```gherkin
@US-06-09 @RB-06-29 @RB-06-30 @CR-UC06-25
Scénario : Le MJ reprend après une interruption
  Étant donné qu'une session, où le MJ a agi il y a moins de 24 heures, était en LIVE au moment de la coupure
  Quand le MJ rouvre l'espace
  Alors la session est toujours en LIVE
  Et il retrouve ses notes, ses épinglés et ses panneaux

@US-06-09 @RB-06-29
Scénario : Le MJ reprend en mode local
  Étant donné une session en LIVE, en mode local, où le MJ a agi il y a moins de 24 heures
  Quand le MJ ferme puis rouvre son navigateur
  Alors la session est toujours en LIVE, dans l'état où il l'a laissée
```

### US-06-10 — Compléter une session terminée

En tant que MJ, je veux ajouter des notes à une session terminée, afin de compléter la trace de la partie.

```gherkin
@US-06-10 @RB-06-19 @CR-UC06-26
Scénario : Le MJ ajoute une note après coup
  Étant donné qu'une session est en CLOSED
  Quand le MJ crée une note "Ragnar a menti sur son passé — confirmé"
  Alors la note est rattachée à cette session, en GM_ONLY

@US-06-10 @RB-06-19 @RB-06-20
Scénario : Le MJ retrouve ses sessions passées
  Étant donné un espace avec une session en CLOSED et une autre, plus ancienne, en ARCHIVED
  Quand le MJ ouvre la vue campagne
  Alors les deux figurent dans les sessions passées, la plus récente d'abord, avec titre, dates et état
  Et la première s'ouvre en CLOSED, où il peut ajouter une note
  Et la seconde s'ouvre en lecture

@US-06-10 @RB-06-20 @CR-UC06-27 @CR-TRANS-04
Scénario : Pas de note dans une session archivée
  Étant donné qu'une session est en ARCHIVED
  Quand le MJ tente de créer une note de session
  Alors la création est refusée
```

### Mesurer l'usage

```gherkin
@R-SES-31
Scénario : Constater qu'une session a servi
  Étant donné qu'un MJ a ouvert une session et y a épinglé un document
  Quand on mesure l'usage de la vue session
  Alors cette session compte comme utilisée
  Et la mesure ne contient ni titre, ni texte, ni nom

@R-SES-36
Scénario : Constater qu'un partage a servi
  Étant donné un document partagé, qu'un joueur a ouvert
  Quand on mesure l'usage du partage
  Alors ce partage compte comme consulté
  Et la mesure ne dit ni quel joueur l'a ouvert, ni ce que contient le document
```

## UC-07 — Création à la volée

### US-07-01 — Créer pendant la session

En tant que MJ, je veux créer un élément avec un titre seul, afin de ne pas ralentir la partie et de le
retrouver ensuite.

```gherkin
@US-07-01 @RB-07-01 @RB-07-02 @RB-07-03 @RB-07-04 @CR-UC07-01 @CR-TRANS-05
Scénario : Le MJ crée un PNJ
  Étant donné qu'une session est en LIVE
  Quand le MJ ouvre la création rapide, choisit PNJ et saisit "Baronne Elara"
  Alors un PNJ "Baronne Elara" est créé dans l'espace, en GM_ONLY
  Et il est épinglé
  Et il est rangé dans le dossier Personnages

@US-07-01 @RB-07-04 @RB-06-17 @CR-UC07-02
Scénario : Le MJ crée une note de session
  Étant donné qu'une session est en LIVE
  Quand le MJ ouvre la création rapide, choisit la note de session et saisit "Connexion faction Corbeau"
  Alors la note est créée en GM_ONLY et rattachée à la session
  Et elle n'est pas épinglée
  Et elle est rangée dans le dossier Notes

@US-07-01 @RB-07-02 @RB-07-03 @RB-07-04 @CR-UC07-03
Scénario : Le MJ crée un lieu
  Étant donné qu'une session est en LIVE
  Quand le MJ crée un lieu intitulé "Auberge du Pont Brisé"
  Alors le document est créé dans l'espace, en GM_ONLY
  Et il est épinglé

@US-07-01 @RB-07-01 @RB-07-03 @RB-07-04 @CR-UC07-09
Scénario : Le MJ crée un personnage joueur
  Étant donné qu'une session est en LIVE
  Quand le MJ crée un personnage joueur avec un nom seul
  Alors la fiche est créée en GM_ONLY, sans joueur associé, et épinglée
  Et le MJ peut la retirer des épinglés, et l'associer à un joueur plus tard

@US-07-01 @RB-07-09
Scénario : Le MJ ouvre la création rapide au clavier
  Étant donné qu'une session est en LIVE
  Quand le MJ appuie sur Alt+N
  Alors la création rapide s'ouvre, sans usage de la souris

@US-07-01 @RB-07-01 @CR-UC07-04
Scénario : Un titre vide est refusé à la création
  Étant donné qu'une session est en LIVE
  Quand le MJ valide la création sans titre
  Alors rien n'est créé
  Et un message d'erreur est affiché

@US-07-01 @RB-07-05 @RB-07-09 @CR-UC07-05
Scénario : Pas de création dans une session archivée
  Étant donné qu'une session est en ARCHIVED
  Quand le MJ cherche à ouvrir la création rapide, d'un clic ou par Alt+N
  Alors l'action est désactivée et rien ne s'ouvre
  Et l'API refuse une demande directe

@US-07-01 @RB-07-04
Scénario : Tout ou rien
  Étant donné qu'une session est en LIVE
  Quand la création d'un PNJ échoue au moment de l'épingler
  Alors ni le PNJ, ni l'épinglage ne sont enregistrés
```

`Alt+N` se vérifie aussi à la main, avec les navigateurs et les lecteurs d'écran : l'un d'eux peut déjà s'en servir.

### US-07-02 — Ajouter après la partie

En tant que MJ, je veux créer un élément depuis une session terminée, afin de retrouver ce que j'ai improvisé
sans le noter.

```gherkin
@US-07-02 @RB-07-06 @RB-07-04 @CR-UC07-06
Scénario : Le MJ ajoute un PNJ après la partie
  Étant donné qu'une session est en CLOSED
  Quand le MJ crée le PNJ "Capitaine Draven" depuis la création rapide
  Alors le document est créé dans l'espace de la session, en GM_ONLY
  Et il n'est pas épinglé

@US-07-02 @RB-07-07 @CR-UC07-07
Scénario : Le document survit à l'archivage de la session
  Étant donné un document créé à la volée depuis une session en CLOSED
  Quand le MJ archive cette session
  Alors le document est toujours dans l'espace

@US-07-02 @RB-07-08 @CR-UC07-08
Scénario : Pas d'ajout dans une session archivée
  Étant donné qu'une session est en ARCHIVED
  Quand le MJ cherche à y ajouter un élément
  Alors l'action est désactivée
```

## UC-08 — Partage

### US-08-01 — Partager un document

En tant que MJ, je veux rendre un document visible par les joueurs, afin de leur transmettre une information
qui dure.

```gherkin
@US-08-01 @RB-08-01 @RB-08-02 @RB-08-03 @RB-08-04 @CR-UC08-01
Scénario : Le MJ partage un document
  Étant donné qu'un document "Carte du donjon" est en GM_ONLY
  Quand le MJ le partage
  Alors il passe en PUBLIC
  Et tous les joueurs de l'espace et les invités actifs le voient
  Et il reste visible à la séance suivante

@US-08-01 @RB-08-02 @CR-UC08-02
Scénario : Le MJ partage une révélation depuis une scène
  Étant donné qu'une révélation "Inscription sur la porte" est en GM_ONLY
  Quand le MJ la partage
  Alors elle passe en PUBLIC
  Et les joueurs voient l'inscription

@US-08-01 @RB-08-05 @CR-UC08-03
Scénario : Le document est déjà partagé
  Étant donné qu'un document est en PUBLIC
  Quand le MJ le partage
  Alors rien ne change
  Et l'écran dit que les joueurs le voient déjà

@US-08-01 @RB-08-02 @CR-UC08-04
Scénario : Un document privé d'un joueur ne se partage pas
  Étant donné un document PLAYER_PRIVATE
  Quand son auteur tente de le partager par cette action
  Alors le partage est refusé

@US-08-01 @RB-08-01 @CR-UC08-05 @CR-TRANS-14
Scénario : Un joueur ne partage pas
  Étant donné un joueur membre et un document GM_ONLY
  Quand il demande le partage de ce document par son identifiant
  Alors la réponse est 404
  Et elle est 403 si le document est PUBLIC
```

### US-08-02 — Retirer le partage

En tant que MJ, je veux rendre un document de nouveau privé, afin de garder la main sur ce que voient les
joueurs.

```gherkin
@US-08-02 @RB-08-06 @RB-08-07 @CR-UC08-06
Scénario : Le MJ retire un partage
  Étant donné qu'un document "Carte du donjon" est en PUBLIC
  Quand le MJ retire le partage
  Alors il passe en GM_ONLY
  Et les joueurs ne le voient plus

@US-08-02 @RB-08-07 @CR-UC08-07 @CR-TRANS-09
Scénario : Le retrait se voit en direct
  Étant donné qu'une session est en LIVE et que "Carte du donjon" est en PUBLIC
  Quand le MJ retire le partage
  Alors le document quitte la vue joueur sans rechargement

@US-08-02 @RB-08-08 @CR-UC08-08
Scénario : Le document est déjà privé
  Étant donné qu'un document est en GM_ONLY
  Quand le MJ retire le partage
  Alors rien ne change

@US-08-02 @RB-08-08b @RB-08-08c @CR-UC08-09 @CR-TRANS-09
Scénario : Un document épinglé reste épinglé
  Étant donné un document PUBLIC épinglé dans une session LIVE
  Quand le MJ retire le partage
  Alors le document reste dans les épinglés du MJ
  Et les joueurs ne le voient plus
```

### US-08-03 — Partager depuis la vue session

En tant que MJ, je veux partager un document sans quitter la partie, afin que les joueurs le voient aussitôt.

```gherkin
@US-08-03 @RB-08-09 @RB-08-10 @CR-UC08-10
Scénario : Le MJ partage une révélation en session
  Étant donné qu'une session est en LIVE
  Et qu'une révélation "Indice : inscription sur la porte" est en GM_ONLY
  Quand le MJ la partage depuis la vue session
  Alors elle passe en PUBLIC et s'ajoute aux épinglés
  Et les joueurs voient l'indice dans la vue joueur

@US-08-03 @RB-08-09 @RB-06-17 @CR-UC08-11
Scénario : Le MJ partage une note de session
  Étant donné qu'une session est en LIVE
  Et qu'une note de session "Connexion faction Corbeau" est en GM_ONLY
  Quand le MJ la partage depuis la vue session
  Alors elle passe en PUBLIC et les joueurs la voient
  Et elle reste dans les notes de la session, sans être épinglée

@US-08-03 @RB-08-11 @CR-UC08-12
Scénario : Le MJ partage depuis une session terminée
  Étant donné qu'une session est en CLOSED
  Quand le MJ partage un document depuis sa vue
  Alors le document passe en PUBLIC
  Et il ne s'ajoute pas aux épinglés
```

## UC-09 — Entrée par un lien

### US-09-01 — Entrer dans une session sans compte

En tant que joueur, je veux entrer avec un lien et un nom, afin de lire ce que le MJ partage sans créer de
compte.

```gherkin
@US-09-01 @RB-09-01 @RB-09-02 @RB-09-04 @R-SPA-33 @R-SES-23 @CR-UC09-01
Scénario : Le joueur entre par un lien de session
  Étant donné un lien de session utilisable
  Quand Lucas l'ouvre, saisit "Lucas" comme nom d'affichage et atteste avoir au moins 16 ans
  Alors il reçoit un accès personnel à cette session, sans e-mail ni mot de passe
  Et il voit les documents PUBLIC de l'espace
  Et le MJ voit le nom "Lucas" dans la vue session

@US-09-01 @RB-09-05
Scénario : Le MJ crée un lien de session
  Étant donné que Thomas a un compte et conduit la session "Session 04"
  Quand il crée un lien depuis la vue session
  Alors le lien mène à cette session
  Et aucun accès invité n'existe avant qu'un joueur ne s'en serve

@US-09-01 @RB-09-03 @CR-UC09-02
Scénario : Un membre connecté ouvre le lien
  Étant donné que Lucas est membre de l'espace et connecté à son compte
  Quand il ouvre un lien de session
  Alors aucun nom ne lui est demandé
  Et il entre avec sa place de membre et son historique

@US-09-01 @RB-09-03 @CR-UC09-02
Scénario : Une personne connectée, mais pas membre, ouvre le lien
  Étant donné que Lucas est connecté à son compte, sans être membre de l'espace
  Quand il ouvre un lien de session
  Alors aucun nom ne lui est demandé
  Et il reçoit un accès invité relié à son compte, pour cette session seule

@US-09-01 @RB-09-01 @R-SPA-39 @CR-UC09-03
Scénario : L'accès prend fin 24 heures après la session
  Étant donné qu'une session est en CLOSED depuis plus de 24 heures
  Quand Lucas revient par son lien
  Alors il voit "Ce lien n'est pas utilisable"

@US-09-01 @RB-09-21 @CR-UC09-04
Scénario : Le septième joueur est refusé
  Étant donné un MJ avec l'offre gratuite et une session à six joueurs
  Quand un septième, qui n'est pas membre, ouvre le lien et saisit son nom
  Alors aucun accès n'est créé
  Et il voit "Ce lien n'est pas utilisable", sans rien de plus que ce que l'écran du lien montrait déjà
  Et le MJ apprend que la limite est atteinte, et l'offre Pro lui est présentée

@US-09-01 @RB-09-20 @R-SPA-49 @CR-UC09-05
Scénario : Le joueur sait ce que deviennent ses données
  Étant donné que Lucas ouvre un lien de session utilisable
  Quand l'écran de saisie du nom s'affiche
  Alors il lit le nom de l'espace et celui du MJ, mais pas celui de la session
  Et il lit que son nom, la partie rejointe, son personnage et des traces techniques sont gardés
  Et il lit combien de temps, et quand ils sont effacés
  Et aucun document de l'espace n'est encore affiché

@US-09-01 @RB-09-18 @CR-UC09-17 @CR-TRANS-17
Scénario : Le nom de l'invité est effacé
  Étant donné un accès invité terminé, qui n'est pas devenu un compte
  Quand la fin de l'accès est atteinte
  Alors son nom n'est plus ni utilisé ni affiché
  Et il est effacé au plus tard 90 jours après

@US-09-01 @R-SES-23
Scénario : Deux joueurs portent le même nom
  Étant donné que deux invités ont saisi "Marc"
  Quand le MJ regarde les joueurs de la session
  Alors un court suffixe les distingue
```

### US-09-02 — Lien inutilisable

En tant que joueur, je veux un message clair quand mon lien ne marche pas, afin de savoir quoi faire.

```gherkin
@US-09-02 @RB-09-07 @RB-09-08 @RB-09-09 @CR-UC09-06 @CR-TRANS-10
Scénario : Le lien a expiré
  Étant donné qu'une session est terminée depuis plus de 24 heures, et avec elle l'accès de Lucas
  Quand Lucas ouvre son ancien lien
  Alors il voit "Ce lien n'est pas utilisable" et l'invitation à contacter le MJ
  Et rien ne lui est dit de l'espace

@US-09-02 @RB-09-06 @RB-09-08 @CR-UC09-07 @CR-TRANS-10 @CR-TRANS-15
Scénario : L'accès a été révoqué
  Étant donné que le MJ a révoqué l'accès de Lucas
  Quand Lucas revient à la session avec cet accès
  Alors il voit le même écran que pour un lien expiré
  Et les accès des autres joueurs marchent toujours

@US-09-02 @RB-09-03
Scénario : Un invité revient par un lien révoqué
  Étant donné que Lucas est entré dans une session encore en LIVE, puis que le MJ a révoqué le lien
  Quand Lucas rouvre ce lien dans le même navigateur
  Alors il retrouve la vue joueur
  Et une autre personne qui ouvre ce lien voit "Ce lien n'est pas utilisable"

@US-09-02 @RB-09-06 @R-SPA-38
Scénario : Un compte révoqué ne rentre pas par le même lien
  Étant donné que Karim est entré avec son compte, puis que le MJ a révoqué son accès
  Quand Karim ouvre de nouveau le lien de la session
  Alors il voit "Ce lien n'est pas utilisable"

@US-09-02 @RB-09-08 @CR-UC09-08 @CR-TRANS-10
Scénario : Le lien est mal formé ou inventé
  Étant donné un lien qui ne correspond à rien
  Quand un joueur l'ouvre
  Alors il voit le même écran que pour un lien expiré

@US-09-02 @RB-09-08
Scénario : L'espace est archivé
  Étant donné un lien d'un espace archivé
  Quand une personne sans accès valide l'ouvre
  Alors elle voit le même écran que pour un lien expiré

@US-09-02 @RB-09-06 @CR-UC09-14 @CR-TRANS-09
Scénario : Un invité est révoqué pendant la session
  Étant donné qu'un invité suit une session en LIVE
  Quand le MJ révoque son accès, puis partage un document
  Alors sa connexion est coupée
  Et il ne reçoit aucun signal après la révocation

@US-09-02 @RB-09-06 @R-SES-37
Scénario : Un invité est révoqué après l'archivage de la session
  Étant donné une session en ARCHIVED, terminée il y a 2 heures, et un invité dont l'accès dure encore
  Quand le MJ ouvre cette session et révoque l'accès
  Alors l'invité ne lit plus rien
  Et la session est toujours en ARCHIVED, sans autre changement

@US-09-02 @R-SES-37
Scénario : La zone des joueurs disparaît avec le dernier accès invité
  Étant donné une session en ARCHIVED, dont tous les accès invités sont finis
  Quand le MJ ouvre cette session
  Alors la zone des joueurs n'y figure pas

@US-09-02 @CR-UC09-15
Scénario : Le jeton de l'invité ne fuit pas
  Étant donné un invité connecté au canal temps réel
  Quand on relit les adresses appelées et les journaux
  Alors le jeton de son accès n'y figure jamais
```

### US-09-03 — Devenir membre par un lien d'espace

En tant que joueur régulier, je veux rejoindre l'espace pour de bon, afin de lire l'historique et les
documents entre les séances.

```gherkin
@US-09-03 @RB-09-10 @RB-09-11 @RB-09-13 @CR-UC09-09
Scénario : Un joueur avec un compte devient membre
  Étant donné un lien d'espace utilisable et un joueur connecté à son compte
  Quand il ouvre le lien
  Alors il devient membre de l'espace aussitôt
  Et il lit l'historique des sessions et les documents PUBLIC

@US-09-03 @RB-09-11 @RB-09-12 @CR-UC09-10
Scénario : Un joueur sans compte en crée un
  Étant donné qu'un joueur sans compte ouvre un lien d'espace
  Quand il crée son compte (UC-10)
  Alors il devient membre de l'espace, sans rouvrir le lien

@US-09-03 @RB-09-10 @CR-UC09-11
Scénario : Le MJ retire un membre
  Étant donné un membre entré par un lien d'espace
  Quand le MJ le retire
  Alors l'espace lui répond 404 dès la requête suivante
```

### US-09-04 — Créer un compte depuis un accès invité

En tant qu'invité, je veux créer un compte depuis la vue joueur, afin de garder mon accès et de pouvoir
devenir membre.

```gherkin
@US-09-04 @RB-09-15 @RB-09-17 @CR-UC09-12
Scénario : L'accès invité suit le compte
  Étant donné que Lucas est invité d'une session
  Quand il crée un compte depuis la vue joueur
  Alors son accès est relié à ce compte et il lit toujours la session
  Et son accès garde la même échéance, 24 heures après la fin de la session
  Et une demande PENDING attend le MJ : il n'est pas encore membre de l'espace

@US-09-04 @RB-09-16 @CR-UC09-13
Scénario : Le MJ accepte l'ancien invité comme membre
  Étant donné qu'un invité vient de créer un compte depuis la vue joueur
  Quand le MJ l'accepte depuis la liste des membres
  Alors il devient membre de l'espace
```

## UC-12 — Vue joueur

### US-12-01 — Lire sa fiche et les documents partagés

En tant que joueur, je veux voir ma fiche et les documents partagés dès mon entrée, afin de jouer sans rien
demander au MJ.

```gherkin
@US-12-01 @RB-12-01 @CR-UC12-01
Scénario : Le joueur a un personnage
  Étant donné que Lucas est entré par un lien de session
  Et que le MJ lui a associé "Aldric", dont la fiche est en GM_ONLY
  Quand la vue joueur s'affiche
  Alors Lucas voit la fiche d'Aldric, en lecture seule
  Et il voit les documents PUBLIC de l'espace

@US-12-01 @RB-12-01 @CR-UC12-02
Scénario : Le joueur n'a pas de personnage
  Étant donné que Lucas est entré, sans personnage associé
  Quand la vue joueur s'affiche
  Alors il voit les documents PUBLIC
  Et il lit "Le MJ ne vous a pas encore associé de personnage."

@US-12-01 @RB-12-04 @R-SES-21 @CR-UC12-03
Scénario : L'invité n'a pas l'historique
  Étant donné que Lucas est entré par un lien de session
  Quand la vue joueur s'affiche
  Alors il voit les documents PUBLIC de l'espace
  Et il ne voit aucune autre session

@US-12-01 @R-SES-21 @R-SES-14
Scénario : Le joueur ne sait pas ce qui est épinglé
  Étant donné deux documents PUBLIC, dont un seul est épinglé dans la session
  Quand un joueur, membre ou invité, consulte la vue joueur
  Alors les deux documents sont présentés de la même façon
  Et la réponse du serveur ne dit pas lequel est épinglé

@US-12-01 @RB-12-05 @R-SES-21
Scénario : Le membre a l'historique
  Étant donné que Lucas est membre de l'espace
  Quand il ouvre l'espace
  Alors il voit les documents PUBLIC et toutes les sessions

@US-12-01 @RB-12-01 @CR-UC12-05 @CR-TRANS-07
Scénario : Les documents privés du MJ sont absents
  Étant donné que l'espace contient un document GM_ONLY
  Quand Lucas consulte la vue joueur
  Alors ce document n'y figure pas

@US-12-01 @R-SES-24
Scénario : Les dossiers du MJ sont absents
  Étant donné un joueur, membre ou invité
  Quand il consulte la vue joueur
  Alors aucun dossier n'y figure
```

### US-12-02 — Choisir son personnage actif

En tant que joueur, je veux choisir le personnage que je joue ce soir, afin de lire la bonne fiche.

```gherkin
@US-12-02 @RB-12-06 @CR-UC12-06
Scénario : Le joueur choisit son personnage à l'entrée
  Étant donné que le MJ a associé Thomas à "Veran" et à "Kael"
  Quand Thomas ouvre la vue joueur
  Alors il lui est proposé de choisir entre "Veran" et "Kael"

@US-12-02 @RB-12-10 @CR-UC12-07
Scénario : La fiche suit le choix
  Étant donné que Thomas a choisi "Veran"
  Quand la vue joueur s'affiche
  Alors la fiche de "Veran" est mise en avant

@US-12-02 @RB-12-09 @RB-12-10 @R-SES-20 @CR-UC12-08
Scénario : Le joueur change de personnage en cours de session
  Étant donné que Thomas joue "Veran"
  Quand il choisit "Kael"
  Alors la fiche de "Kael" s'affiche
  Et les documents qu'il peut lire n'ont pas changé

@US-12-02 @RB-12-08 @CR-UC12-09
Scénario : Un seul personnage, aucun choix
  Étant donné que le MJ a associé Lucas au seul personnage "Aldric"
  Quand Lucas ouvre la vue joueur
  Alors la fiche d'Aldric s'affiche directement

@US-12-02 @RB-12-07 @CR-UC12-10
Scénario : Le choix ne touche pas aux associations
  Étant donné que Thomas passe de "Veran" à "Kael"
  Quand le MJ consulte la liste des membres
  Alors Thomas est toujours associé aux deux personnages
```

## Accès direct par identifiant

Chaque cas devient un test d'intégration. Les règles et la liste commune sont dans [l'accès aux
espaces](../../architecture/acces-aux-espaces.md#les-cas-daccès-direct-par-identifiant). Pour un `404`, la réponse
entière est la même que pour un identifiant absent. Un invité sans compte reçoit `401` pour la configuration de la vue
et pour toute écriture, quel que soit l'identifiant : ces routes sont réservées aux comptes.

| Cas | Réponse | Recette |
|---|---|---|
| Non-membre, session, document ou fiche d'un autre espace | `404` | CR-UC12-11, CR-TRANS-14 |
| Membre de deux espaces, session de l'un par la route de l'autre | `404` | CR-TRANS-14 |
| Invité, autre session du même espace | `404` | CR-UC12-03 |
| Joueur ou invité, configuration de la vue session | `404` | CR-UC06-28 |
| Joueur ou invité, note `GM_ONLY` de sa session, ou document `GM_ONLY` qui y est épinglé | `404` | CR-TRANS-07 |
| Joueur ou invité, résumé d'une session qu'il voit | absent de la réponse | — |
| Joueur ou invité : terminer, archiver, épingler, créer une note dans une session qu'il voit | `403` | CR-TRANS-14 |
| Non-membre : lancer une session dans l'espace | `404` | CR-TRANS-14 |
| Joueur membre : lancer une session | `403` | CR-TRANS-14 |
| MJ, épingler un document d'un autre de ses espaces | refus, comme un document absent | CR-TRANS-14 |
| MJ, toute écriture dans un espace archivé | `409` | — |

```gherkin
@US-12-01 @RB-12-04 @CR-UC12-11 @CR-TRANS-14
Scénario : Une session d'un autre espace est introuvable
  Étant donné une personne qui a accès à l'espace A et aucun accès à l'espace B
  Quand elle demande par leur identifiant une session, un document ou une fiche de l'espace B
  Alors la réponse est 404, identique à celle d'un identifiant inconnu
```

## Règles sans scénario

| Règle | Comment on la vérifie |
|---|---|
| R-SES-07 | Un test d'intégration : une seconde configuration du même espace est refusée par la base ; un test unitaire pour l'espace personnel |
| R-SES-13 | Un test unitaire : après deux épinglages du même document, la session n'en garde qu'un |
| R-SES-18 | Un test d'intégration : avec deux sessions du même espace, la liste des notes ne rend que celles de la session ouverte |
| R-SES-19 | Un test unitaire par cas : dossier du type, rôle `NOTES`, aucun des deux |
| R-SES-22 | Un test d'intégration : un membre qui a aussi un accès invité lit ce que lit un membre |
| R-SES-25 | Un test d'intégration : chaque route d'écriture refuse un joueur et un invité |
| R-SES-26 | Un test d'intégration : terminer une session donne une échéance à chacun de ses accès invités |
| R-SES-27 | Les scénarios d'[accès direct par identifiant](#accès-direct-par-identifiant) |
| R-SES-28 | Un test d'intégration : après l'effacement de l'espace, aucune ligne de sessions ne le cite |
| R-SES-30 | Le même test, en partant de la suppression du compte |
