---
type: feature
title: "Espaces : écrans"
description: Ce que montrent et permettent le tableau de bord, la création d'un espace, la vue campagne, ses paramètres et l'espace personnel, avec les arbitrages AR-10, 14, 15, 17, 21 et 22.
---

# Espaces : écrans

Six écrans, tous du côté du MJ, pour grand écran et tablette. Ce que tous les écrans partagent est dans
[l'interface](../../reference/interface.md#châssis-commun). Quand une maquette et cette page divergent, cette
page fait foi.

## Tableau de bord

Le MJ y retrouve tous ses espaces et passe de l'un à l'autre.

Maquette : [tableau de bord](../../../conception/ux/maquettes/sv2-entree-espace/tableau-de-bord/tableau-de-bord.dc.html).
Couvre : UC-02, UC-06 (A5), US-02-00, US-02-03, AR-15, AR-17, AR-22. Espaces : tous.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Espace personnel | Carte en tête, distincte, marquée « hors quota », avec « Vos notes et contenus, hors campagne » | Toujours visible, jamais grisée | Propriétaire |
| Espaces partagés | Une carte par espace actif, nom et type, triées par dernière modification (R-SPA-46) | Toujours visible | MJ ; un joueur membre y voit aussi les espaces où il joue |
| Session en cours | Repère sur la carte, pour reprendre en un clic | Quand une session est `LIVE` | MJ |
| Compteur | Espaces partagés actifs sur la limite, par exemple « 2 / 3 » | Avec un compte gratuit | MJ |
| Espaces sur cet appareil | Une carte par espace local pas encore migré, marquée « sur cet appareil » | Avec un compte, s'il en reste | MJ |
| Nouvelle campagne | Ouvre la création ou, à la limite, explique la limite | Toujours visible et active | MJ |
| Espaces archivés | Liste à part, repliée | S'il y en a au moins un | MJ ; un joueur membre, pour les espaces où il joue |
| Corbeille | Espaces supprimés, avec leur date d'effacement | S'il y en a au moins un | Propriétaire |

**Actions**

- Ouvrir une carte → l'espace s'ouvre, sur la préparation ou sur la vue joueur selon le rôle (UC-02)
- Reprendre une session → la vue session s'ouvre en `LIVE`, sans réglage (UC-06, A5)
- Créer, sous la limite → le formulaire de création s'ouvre (UC-02)
- Créer, à la limite → un message non bloquant explique la limite et présente Pro ; le formulaire ne s'ouvre pas
  (RB-02-12)
- Lancer ou reprendre la migration d'un espace de l'appareil → la
  [confirmation de migration](../local-mode/ecrans.md) s'ouvre (R-LOC-15)
- Ouvrir un espace archivé → il s'ouvre en lecture seule ; son propriétaire le désarchive dans ses
  paramètres (AR-22)
- Restaurer un espace supprimé → il revient dans l'état où il était, si la limite le permet (R-SPA-13)

**États**

- Vide : l'espace personnel, « Nouvelle campagne », et le compteur « 0 / 3 ».
- Chargé : les cartes, les espaces partagés par dernière modification.
- Limite atteinte : « Nouvelle campagne » explique la limite ; archiver ou supprimer un espace libère une place.

**Accessibilité** : l'apparition de « session en cours » est annoncée sans déplacer le focus (NFR-ACC-02).

**Mode local** : aucune limite, donc aucun compteur. Pas de corbeille non plus : supprimer efface aussitôt,
après confirmation (R-LOC-34).

La corbeille a sa propre [maquette](../../../conception/ux/maquettes/sv3-preparation/corbeille/corbeille.dc.html).

## Création d'un espace

Le MJ crée une campagne ou un one-shot.

Maquette : [création d'un espace](../../../conception/ux/maquettes/sv2-entree-espace/creation-espace/creation-espace.dc.html).
Couvre : UC-02, US-02-01. Espaces : `CAMPAIGN`, `ONE_SHOT`.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Formulaire | Nom obligatoire, description et système facultatifs, type campagne ou one-shot | Toujours visible | MJ |

**Actions**

- Valider avec un nom → l'espace est créé et s'ouvre sur sa vue campagne (UC-02)
- Valider sans nom → un message sous le champ demande un nom ; rien n'est perdu (E1)

**États**

- Vide : le curseur est dans le champ du nom ; la validation est inactive.
- Chargé : la validation est active dès qu'il y a un nom.
- Erreur : le message s'affiche, la saisie reste, le MJ peut réessayer (E2).
- Limite atteinte depuis l'ouverture du formulaire : le serveur refuse, avec le message du tableau de bord ; la
  saisie reste.

**Accessibilité** : les erreurs sont annoncées sans déplacer le focus (NFR-ACC-02).

**Mode local** : l'écran est complet sans compte.

Les dossiers ne se règlent pas ici. Ils se renomment ensuite, dans l'espace.

## Vue campagne

Le MJ atteint depuis un seul endroit tout ce qui prépare sa table.

Maquette : [vue campagne](../../../conception/ux/maquettes/sv3-preparation/vue-campagne/vue-campagne.dc.html).
Couvre : UC-02, UC-04, UC-05, UC-06, UC-08, UC-11, AR-01, AR-09, AR-10, AR-11, AR-18. Espaces : `CAMPAIGN`,
`ONE_SHOT`.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Zone de navigation par dossiers | Parcourir l'espace | Toujours visible | MJ |
| Liste des documents | Documents du dossier courant, titre et type, le plus récemment modifié d'abord | Toujours visible | MJ |
| Zone d'accès à la vue session | Lancer, configurer ou reprendre la session | Toujours visible | MJ |
| Sessions passées | Les sessions terminées : titre, dates et état, la plus récente d'abord | S'il y en a au moins une | MJ |
| Zone d'accès aux paramètres | Archiver, inviter, exporter | Secondaire | MJ |

**Actions**

- Lancer la session → son titre est demandé (RB-06-01), puis la vue session s'ouvre en `LIVE` (UC-06)
- Configurer la vue → la vue session s'ouvre en configuration, sans rien lancer (AR-18)
- Reprendre la session en cours → retour en `LIVE` (AR-09)
- Ouvrir une session passée → la [vue session](../sessions/ecrans.md) s'ouvre en `CLOSED`, ou en lecture pour une
  session `ARCHIVED`
- Créer un document → un petit formulaire demande son titre, puis l'éditeur s'ouvre ; le document va dans le dossier
  courant (UC-04, R-LIB-44)
- Inviter des joueurs → les paramètres s'ouvrent sur le lien ; cette vue ne crée aucun lien (AR-10)

**États**

- Vide : les quatre dossiers sont là ; une invitation propose un premier document ou une session.
- Chargé : dossiers et documents, avec le repère « session en cours » s'il y a lieu.
- Archivé : tout se lit, rien ne se modifie ; un bandeau mène aux paramètres, où le propriétaire peut
  désarchiver ou supprimer.
- Erreur de réseau : un message non bloquant ; la lecture continue sur ce qui est déjà chargé (NFR-OFF-05).

**Accessibilité** : le repère « session en cours » et l'état de synchronisation sont annoncés sans déplacer le
focus (NFR-ACC-02).

**Mode local** : inviter et partager sont visibles mais désactivés, avec « Inviter des joueurs nécessite un
compte ». Lancer une session reste possible.

## Paramètres de campagne

Le propriétaire invite, archive, supprime et exporte.

Maquette : [paramètres de campagne](../../../conception/ux/maquettes/sv3-preparation/parametres-campagne/parametres-campagne.dc.html).
Couvre : UC-02, UC-06, UC-11, US-11-01, AR-10, AR-18, AR-22. Espaces : `CAMPAIGN`, `ONE_SHOT`.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Vue session | Aperçu des dossiers mis en avant, et renvoi vers leur réglage | Toujours visible | MJ |
| Lien d'invitation | Créer et copier un lien d'espace, avec expiration et nombre d'utilisations | Toujours visible | `OWNER` |
| Membres | Ouvre la [gestion des membres](#gestion-des-membres) | Toujours visible | `OWNER` |
| Archivage | Archiver ou désarchiver | Repliée | `OWNER` |
| Suppression | Mettre l'espace en corbeille | Repliée | `OWNER` |
| Export | Télécharger l'espace dans un format ouvert (RB-01-16) | Secondaire | `OWNER` |

**Actions**

- Créer un lien → il s'affiche et se copie en un clic, avec un retour discret (UC-11)
- Archiver → l'écran dit les conséquences (lecture seule, liens inutilisables, réversible), puis demande
  confirmation (RB-02-22)
- Désarchiver → l'espace redevient actif, ou un message explique la limite (RB-02-23)
- Supprimer → l'écran dit que l'espace disparaît pour tous, jusqu'à quelle date il se restaure, puis demande
  confirmation (R-SPA-11, R-SPA-16). Pendant une session `LIVE`, l'action est désactivée, avec l'explication et
  l'accès à la session (R-SPA-40)
- Exporter → un fichier est téléchargé

**Modes**

| | Espace actif | Espace archivé |
|---|---|---|
| Bandeau | Aucun | « Espace archivé, lecture seule », avec « Désarchiver » |
| Vue session | Renvoi vers la configuration | Consultable, non modifiable |
| Lien d'invitation | Actif | Désactivé ; désarchiver le réactive |
| Archivage | Désactivé pendant une session `LIVE`, avec l'explication (RB-02-21) | Remplacé par « Désarchiver » |
| Suppression | Désactivée pendant une session `LIVE`, avec l'explication et l'accès à la session (R-SPA-40) | Disponible |
| Export | Disponible | Disponible |

**Partage** : un lien ouvre l'espace, il ne change la visibilité d'aucun document.

**États**

- Vide : aucun lien ; le formulaire indique « illimité » pour les utilisations.
- Chargé : le lien actif, avec son échéance et ses utilisations restantes.
- Erreur : un message non bloquant ; la saisie est gardée.

**Accessibilité** : le lien créé, l'archivage et le désarchivage sont annoncés sans déplacer le focus
(NFR-ACC-02).

**Mode local** : le lien est désactivé, avec une invite à créer un compte. Archiver, désarchiver et exporter
marchent sans compte et sans limite.

### Gestion des membres

Maquette : [membres](../../../conception/ux/maquettes/sv3-preparation/membres/membres.dc.html). UC-11 et ses quatre
stories en ont besoin pour révoquer un lien, retirer un membre, associer un personnage et accepter un invité devenu
titulaire d'un compte. Il doit montrer :

- les membres, avec leur nom, leur état et leurs personnages ; un membre peut en avoir plusieurs ;
- les demandes `PENDING`, à accepter ou refuser ;
- les invitations, avec leur état et leurs utilisations restantes ;
- les membres retirés, à réinviter.

Retirer un membre affiche : « Le personnage de ce joueur reste dans l'espace. Seul l'accès est retiré. » Si un
lien actif existe encore, l'écran propose aussi de le révoquer (R-SPA-23).

Accepter une demande au-delà de la limite affiche : « La limite de 6 joueurs par session est atteinte. » La demande
reste en attente, et l'écran présente Pro (RB-09-21).

Cet écran fait partie du MVP : il s'ouvre depuis les paramètres. Un lien se crée dans les paramètres, pas ici.

## Espace personnel

La personne capture et range son contenu hors campagne.

Maquette : [espace personnel](../../../conception/ux/maquettes/sv4-espace-personnel/vue-espace-personnel/vue-espace-personnel.dc.html).
Couvre : UC-01, UC-04, UC-05, US-02-00, AR-11, AR-14, AR-15, AR-16, AR-17, AR-20. Espaces : `PERSONAL`.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Phrase d'intention | « Vos notes et contenus, hors campagne » | Toujours visible | Propriétaire |
| Zone de navigation par dossiers | « Non classés » au départ, puis les dossiers de la personne | Toujours visible | Propriétaire |
| Liste des documents | Documents du dossier courant, titre et type | Toujours visible | Propriétaire |
| Export | Télécharger l'espace dans un format ouvert (RB-01-16) | Secondaire | Propriétaire |

**Actions**

- Capturer une idée → un petit formulaire demande son titre, puis l'éditeur s'ouvre (R-LIB-44) ; sans dossier choisi,
  elle va dans « Non classés »
- Ranger → créer, renommer ou supprimer un dossier, déplacer un document (UC-05)
- Ranger un document dans une campagne → l'écran prévient que ses liens ne suivent pas et qu'il arrive en
  `GM_ONLY`, puis demande confirmation ; l'original va à la corbeille (R-LIB-37). En mode local, il est effacé
- Exporter → un fichier est téléchargé

**États**

- Vide : « Non classés » seul, visible même vide, et une invitation à écrire.
- Chargé : l'arborescence de la personne.
- Erreur de réseau : la saisie est gardée et envoyée au retour (NFR-OFF-05).

**Accessibilité** : la création et le déplacement d'un document sont annoncés sans déplacer le focus
(NFR-ACC-02).

**Absents** : vue session, partage, invitation, membres, archivage et suppression (AR-14).

**Après le MVP** : « Mes scénarios », un raccourci vers les scénarios réutilisables (UC-13).

## Arbitrages

### AR-10 — Place du lien d'invitation

**Décision** : un lien se crée là où l'acte a lieu. Le lien de session est dans la vue session : on l'envoie en
jouant. Le lien d'espace est dans les paramètres de campagne : on l'envoie en préparant. Il demande un compte et
crée un membre ; seul le lien de session fait entrer un invité. L'écran des membres s'ouvre
depuis les paramètres. La vue joueur enrichie est dessinée plus tard.

**Raison** : partager avec des joueurs (UC-08, UC-09) demande au moins un lien et une vue joueur de base. Révoquer
et associer un personnage demandent l'écran des membres. Un seul endroit par lien évite deux écrans qui se
contredisent.

**Écarté** : tout dessiner d'emblée, sans avoir validé l'essentiel ; ne rien dessiner, car le partage ne
marcherait pas ; proposer le même lien à plusieurs endroits.

**Condition de retour** : quand la vue joueur enrichie (UC-12) entre en réalisation.

### AR-14 — Surface réduite de l'espace personnel

**Décision** : l'espace personnel est une vraie destination dès le MVP, avec dossiers, éditeur et recherche. La
vue session, les joueurs, le partage et les membres en sont absents, pas grisés.

**Raison** : une seule personne y entre. Une fonction grisée laisserait croire qu'on peut la débloquer.

**Écarté** : préparer le modèle et n'ouvrir l'espace qu'après le MVP ; la même surface qu'une campagne, avec
des fonctions grisées.

**Condition de retour** : aucune.

### AR-15 — Capture immédiate à la première ouverture

**Décision** : une personne qui entre sans compte arrive là où elle peut écrire tout de suite. Ce qu'elle écrit
va dans son espace personnel. Créer une campagne est proposé, jamais imposé. Un nouveau compte sans donnée
locale arrive, lui, sur la création d'une campagne (UC-10), ou dans l'espace dont il a ouvert le lien.

**Raison** : Nadia et Rémi veulent essayer sans étape préalable. Celui qui crée un compte d'emblée a déjà un
projet de partie.

**Écarté** : un tableau de bord vide, qui remet une étape avant l'usage ; un choix « capturer ou créer » à
l'arrivée.

**Condition de retour** : les entretiens, qui diront si ce premier écran convient.

### AR-17 — Espace personnel hors du compteur

**Décision** : le compteur ne porte que sur les espaces partagés actifs. L'espace personnel est à part,
visiblement hors quota, jamais bloqué ni grisé.

**Raison** : le compter ferait croire au MJ qu'il lui reste une place de moins (RB-02-19).

**Écarté** : l'espace personnel dans le compteur ; la même liste sans aucune marque.

**Condition de retour** : aucune sur le principe. La forme est une carte en tête, marquée « hors quota ».

### AR-21 — Libellé « Pro »

**Décision** : l'offre payante s'appelle « Pro » à l'écran, partout.

**Raison** : c'est déjà le mot de la vision. `PRO` est un nom de code.

**Écarté** : « Premium », un second mot pour la même chose ; « Payant », peu engageant.

**Condition de retour** : aucune.

### AR-22 — Espaces archivés

**Décision** : on retrouve un espace archivé au tableau de bord, et on le désarchive dans ses paramètres, là où
on l'a archivé. Le refus à la limite reprend le message de la création.

**Raison** : seul le tableau de bord montre tous les espaces. Un geste et son inverse sont au même endroit. Un
espace archivé se lit encore, donc ses paramètres restent accessibles.

**Écarté** : désarchiver depuis le tableau de bord, un second endroit pour le même geste ; lister les archives
dans les paramètres, qui sont ceux d'un espace déjà trouvé ; fermer l'accès à un espace archivé.

**Condition de retour** : aucune.

## Écarts avec les maquettes

| Maquette | Ce qui est décidé |
|---|---|
| Tableau de bord : « 2 / 3 » en mode local | Aucun compteur sans compte |
| Tableau de bord : titre « Mes espaces de jeu » | « Mes espaces » : « espace de jeu » n'apparaît jamais à l'écran (AR-05) |
| Tableau de bord : carte personnelle en dernier, « capture immédiate · préparation uniquement » | Carte en tête, avec « Vos notes et contenus, hors campagne » |
| Tableau de bord et corbeille : joueurs, sessions et système de jeu sur les cartes | La carte montre le nom et le type, avec ou sans compte |
| Tableau de bord : « Nouvelle campagne » désactivée à la limite | Elle reste active et explique la limite (RB-02-12) |
| Tableau de bord et paramètres : « Quota de 3 campagnes » | « 3 campagnes ou one-shots actifs » |
| Tableau de bord : rien sur une migration en attente | Une carte par espace resté sur l'appareil |
| Tableau de bord : aucune corbeille | Les espaces supprimés s'y restaurent, comme le montre la maquette de la corbeille |
| Création : aucun choix de type | Campagne par défaut, one-shot au choix (UC-02) |
| Création : retour au tableau de bord | Le nouvel espace s'ouvre sur sa vue campagne |
| Vue campagne : aucune session passée | Une zone les liste et les ouvre |
| Vue campagne : perte du réseau montrée avec le mode local | Le mode local n'a pas de synchronisation ; ce message ne concerne que les comptes, et l'exigence est NFR-OFF-05 |
| Paramètres : aucune suppression | Supprimer met en corbeille pour 30 jours |
| Paramètres : expiration « 24 h » et 5 utilisations affichées | Aucune limite par défaut (RB-11-02) |
| Paramètres : aucune entrée vers les membres | La gestion des membres s'ouvre d'ici |
| Paramètres : un lien déjà là, sans « Créer un lien » ni utilisations restantes | L'action et le nombre restant sont affichés |
| Membres : limite de 4 joueurs par session | La limite est de 6 (RB-09-21) |
| Espace personnel : aucun export | Il s'exporte aussi (RB-01-16) |

Au MVP, « Voir l'offre Pro » ouvre une page qui décrit l'offre et dit qu'elle n'est pas encore en vente. Elle ne
demande ni adresse, ni paiement.
