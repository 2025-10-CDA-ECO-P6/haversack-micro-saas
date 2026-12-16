---
type: feature
title: "Sessions : écrans"
description: Ce que montrent la vue session du MJ, la création rapide et les écrans du joueur, et pourquoi.
---

# Sessions : écrans

Cinq écrans : deux pour le MJ, trois pour le joueur. Aucun n'est codé. Les termes de région, la navigation et
le châssis commun sont dans [l'interface](../../reference/interface.md). En cas d'écart avec une maquette,
cette page fait foi.

## Vue session MJ

Le MJ y conduit sa séance : ses dossiers, ses notes et le partage, sans changer d'écran.

Maquette : [vue session MJ](../../../conception/ux/maquettes/sv-session/vue-session-mj/vue-session-mj.dc.html).
Couvre : UC-06, UC-07, UC-08, UC-14 ; US-06-01 à US-06-06, US-06-09, US-06-10 ; AR-04, AR-09, AR-12, AR-18,
AR-19. Espaces : `CAMPAIGN`, `ONE_SHOT`.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Indicateur de statut de session | Dit le mode en cours : aucune session, en cours, terminée | Toujours visible | MJ |
| Indicateur de partage | Liste ce que les joueurs voient en ce moment | Toujours visible | MJ |
| Zone de notes | Saisie des notes de session, privées MJ au départ | Toujours visible | MJ |
| Barre de recherche | Recherche par titre | Toujours visible | MJ |
| Panneau des documents épinglés | Les favoris de la séance, à place fixe | Par défaut | MJ |
| Panneaux de dossiers | Les dossiers mis en avant, documents en résumé | Configurable | MJ |
| Panneau latéral | Résultats de recherche, ou document ouvert | À la demande | MJ |
| Action de lien de session | Crée et copie le lien à envoyer aux joueurs | En `LIVE` | MJ |
| Zone des joueurs | Qui a accès, sous quel nom ; associer un personnage, révoquer un accès invité (R-SES-23, R-SPA-27, R-SPA-36). Avec l'offre gratuite, elle dit aussi quand les six places sont prises, et invite à passer à l'offre Pro (RB-09-21). À jour en direct quand un invité entre | En `LIVE` et `CLOSED` | MJ |
| Formulaire de lancement | Le titre, obligatoire, et un scénario de l'espace, marqué « facultatif » | Au lancement | MJ |
| Zone de résumé | Le récit de la séance | En `CLOSED` | MJ |

**Actions**

- Lancer la session → un petit formulaire demande le titre et, si le MJ le veut, un scénario (RB-06-01, RB-06-03).
- Valider le lancement → la session passe en `LIVE`, les joueurs peuvent entrer (UC-06). Sans titre, rien n'est créé
  et le formulaire le dit.
- Reprendre une session en cours → la vue s'ouvre en `LIVE`, telle qu'elle était (UC-06 A5).
- Ouvrir une session passée, depuis la [vue campagne](../spaces/ecrans.md#vue-campagne) → la vue s'ouvre en `CLOSED`,
  ou en lecture pour une session `ARCHIVED`.
- Choisir et ordonner les panneaux → enregistré aussitôt, gardé d'un mode à l'autre (AR-18).
- Ouvrir un document → il se lit sur place, sans quitter la vue. Échap ramène aux panneaux. « Ouvrir dans
  l'éditeur » mène à la préparation.
- Partager → le document devient visible ; en `LIVE`, un document durable s'épingle aussi (UC-08 A3).
- Retirer le partage → il quitte la vue joueur en direct et reste épinglé (AR-06).
- Épingler ou retirer → seul le panneau des épinglés change (AR-12).
- Créer à la volée → la [création rapide](#création-rapide) s'ouvre (UC-07).
- Rechercher → les résultats s'ouvrent dans le panneau latéral, sans interrompre la vue (UC-14, NFR-PERF-04).
- Créer un lien de session → il est copié en un geste (UC-09, AR-10).
- Révoquer un accès invité → il est coupé aussitôt, et l'écran propose de révoquer aussi le lien (R-SPA-38).
- Terminer → une confirmation simple, puis le mode `CLOSED` (RB-06-21).
- Corriger le titre → enregistré aussitôt (R-SES-33).
- Revenir après une fin automatique → un message dit que la session s'est terminée d'elle-même après 24 heures sans
  action (R-SES-32).
- Archiver → un avertissement dit que c'est définitif, et que les notes ne changeront plus (UC-06 A7, R-SES-35).

**Modes**

| Mode | Déclenché par | Actif | Désactivé | Absent |
|---|---|---|---|---|
| Configuration | Aucune session en cours | Panneaux, recherche | Indicateur de partage, partage, notes : jusqu'au lancement | Terminer, lien, résumé |
| `LIVE` | Le lancement | Tout | — | Résumé |
| `CLOSED` | « Terminer », ou l'ouverture d'une session passée | Panneaux, recherche, notes, résumé, épinglés, création rapide, partage sans épinglage, zone des joueurs, correction du titre, archivage | Indicateur de partage, qui ne suit que le direct | Lancer, lien |

Une session `ARCHIVED` se lit sans aucune action. L'indicateur le dit.

**Place à l'écran en `LIVE`** (AR-19)

1. Jamais cachés : statut, partage, notes, recherche.
2. Le nombre de panneaux de dossiers ouverts à la fois est borné. Les autres passent dans le rail de bascule.
3. Quand le panneau latéral s'ouvre, le dernier panneau de dossier dans l'ordre du MJ cède sa place.
4. Les épinglés ne cèdent jamais leur place à une recherche.

**États**

- Vide : zone de notes visible et peu de panneaux, avec une invitation à configurer ou à lancer (AR-04).
- Chargé : les panneaux choisis, dans l'ordre du MJ.
- Erreur : réseau coupé. Un signal discret le dit, la saisie continue et reste sur l'appareil (NFR-OFF-04,
  RB-06-14).

**Partage.** L'indicateur de partage et le panneau des épinglés disent deux choses différentes : ce que les
joueurs voient, et ce que le MJ garde sous la main. Un document peut être dans l'un, dans l'autre, ou dans
les deux. La vue du MJ ne contient pas la vue joueur, et inversement (NFR-CONF-01).

**Mode local.** Notes, dossiers, recherche, épinglés et création à la volée marchent sans compte. Le partage
et le lien de session sont désactivés ; les choisir affiche
l'[invite à créer un compte](../local-mode/ecrans.md#ar-13--invite-à-créer-un-compte) (AR-13).

**Accessibilité.** Sont annoncés sans déplacer le focus : un changement de mode, une note ou un document
créé, une visibilité changée, des résultats de recherche, l'état de synchronisation (NFR-ACC-02). De loin, on
lit d'abord le statut, puis les notes, les panneaux, les épinglés et la recherche (NFR-ACC-04).

**Après le MVP** : les notes du joueur, le partage à un seul joueur.

**Écarts de la maquette**

- Elle montre des « notes préparatoires » en mode configuration. Une note de session demande une session : la
  zone reste visible, mais inactive. Pour préparer, le MJ écrit un document.
- Elle annonce la consultation `CLOSED` en lecture seule. Le MJ peut encore épingler, créer et partager.
- Elle montre « référencé par », qui vient après le MVP (AR-11).
- Elle ne montre pas la zone des joueurs.
- Elle lance la session d'un seul bouton, sans demander le titre ni le scénario.
- Quand la place manque, elle replie d'abord la recherche, puis les épinglés. L'ordre voulu est sous
  « Place à l'écran ».
- Elle montre un bloc « SECRET — PRIVÉ MJ » dans une fiche. Un bloc n'a pas de visibilité : partager cette fiche
  révélerait le secret. Il se met dans un autre document, lié au premier.
- Elle montre un rôle, une faction et une attitude sur la fiche d'un PNJ. Seul un scénario a des propriétés au MVP
  (R-LIB-38).
- Elle met le résumé dans la zone de notes. Il a sa propre zone, en `CLOSED`.
- Elle trouve « Dame Corâline » en cherchant « corâr ». Ce titre ne contient pas ce texte, donc il n'apparaît pas.

## Création rapide

Le MJ crée un document ou une note avec un titre, par-dessus la vue session.

Maquette :
[création rapide](../../../conception/ux/maquettes/sv-session/panneau-creation-rapide/panneau-creation-rapide.dc.html).
Couvre : UC-07 ; US-07-01, US-07-02 ; RB-07-04, RB-07-09. Espaces : `CAMPAIGN`, `ONE_SHOT`.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Formulaire de création rapide | Un titre, et le choix entre note de session, document libre ou type | Toujours visible | MJ |

**Actions**

- Valider avec un titre → l'élément est créé et le formulaire se ferme.
- Fermer sans valider → la vue session revient telle qu'elle était, et rien n'est créé.

| | Document durable | Note de session |
|---|---|---|
| En `LIVE` | Créé et épinglé, retirable d'un geste | Rattachée à la session, sans épinglage |
| En `CLOSED` | Créé, à épingler à la main si besoin | Rattachée à la session, sans épinglage |

Le formulaire s'ouvre en `LIVE` et en `CLOSED`. Il est absent du mode configuration, sans session, et
désactivé dans une session `ARCHIVED`. Dans tous les cas, l'élément reste privé MJ : créer n'est pas
partager.

**États**

- Vide : la validation attend un titre.
- Chargé : titre saisi, validation possible.
- Erreur : réseau coupé. La création est gardée sur l'appareil, comme les notes (NFR-OFF-04).

**Accessibilité.** La création confirmée est annoncée avec le titre, et la fermeture aussi, sans déplacer le
focus (NFR-ACC-02). Un raccourci clavier ouvre le formulaire (NFR-ACC-01). De loin, le titre passe en premier
(NFR-ACC-04).

**Écarts de la maquette**

- Une de ses notes réserve l'épinglage automatique au partage. Il vaut aussi pour la création d'un document durable,
  en `LIVE` (RB-07-04).
- Elle remet le type à plus tard. Le choix entre note de session, document libre et type est dans le formulaire.
- Elle a une case « Épingler à la vue session ». Il n'y en a pas : en `LIVE`, l'épinglage est automatique ; en
  `CLOSED`, il se fait ensuite à la main (RB-07-04).

## Accès par lien

Le joueur y voit à quelle table il est invité, et donne son nom pour entrer.

Maquette :
[accès par lien](../../../conception/ux/maquettes/sv5-joueur/acces-lien-saisie-nom/acces-lien-saisie-nom.dc.html).
Couvre : UC-09 ; US-09-01, US-09-04 ; RB-09-02, RB-09-18, RB-09-20, R-SPA-32, R-SPA-33 ; AR-03. Espaces :
partagés, sans que leur type soit montré.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Zone d'information du lien | Nom de l'espace ou de la session, et du MJ | Toujours visible | Joueur |
| Formulaire de saisie du nom | Le nom d'affichage, et la case « J'ai au moins 16 ans » (R-SPA-33) | Toujours visible | Joueur |
| Zone d'information RGPD | Ce qui est gardé, par qui, pourquoi, combien de temps, et comment exercer ses droits | Toujours visible | Joueur |

**Actions**

- Saisir un nom, cocher la case et valider → le joueur entre dans la vue joueur, et le MJ voit ce nom (UC-09).
- Créer un compte → l'inscription s'ouvre, sans perdre le lien (UC-09 A2).

Une personne déjà connectée ne voit pas cet écran : elle entre directement (RB-09-03).

**États**

- Chargé : les trois zones. Aucun document ne s'affiche, qu'il y en ait de partagés ou non : l'accès n'existe
  pas encore.
- Saisie incomplète : sans nom ou sans la case cochée, le joueur n'entre pas et l'écran dit ce qui manque.
- Erreur : lien inutilisable, ou table déjà complète une fois le nom saisi. Dans les deux cas,
  l'[écran d'erreur](#erreur-daccès) prend la place.

**Texte d'information.** Le nom d'affichage est gardé pendant la session et 24 heures de plus. Il cesse alors
d'être affiché, et il est effacé au plus tard 90 jours après la fin de l'accès. Le texte nomme aussi le responsable,
le but, la base légale (l'intérêt légitime), la façon d'exercer ses droits et une adresse de contact. Un lien mène à
la politique de confidentialité (R-SPA-32).

**Accessibilité.** L'entrée dans la vue joueur est annoncée (NFR-ACC-02). On lit d'abord l'information du
lien, puis le champ et la case, puis l'information RGPD (NFR-ACC-04).

**Écarts de la maquette**

- Elle affiche du contenu partagé avant la saisie du nom. Rien ne s'affiche avant.
- Elle parle des notes du joueur, qui viennent après le MVP.
- Elle ne nomme ni la table, ni le MJ.
- Elle n'a pas la case des 16 ans, et son information RGPD ne donne ni le responsable, ni le but, ni la base légale,
  ni les droits.

## Vue joueur

Le joueur y lit les documents partagés et la fiche de son personnage.

Maquette : [vue joueur](../../../conception/ux/maquettes/sv5-joueur/vue-joueur-base/vue-joueur-base.dc.html).
Couvre : UC-12, UC-06, UC-09 A2 ; US-06-07, US-12-01, US-12-02 ; AR-03, AR-06. Espaces : partagés, sans que
leur type soit montré.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Zone de documents partagés | Les documents que le joueur peut lire, à jour en direct pendant la session | Toujours visible | Joueur |
| Zone de fiche de personnage | La fiche du personnage actif, en lecture seule | Si un personnage est associé | Joueur |
| Choix du personnage actif | Passe d'une fiche à l'autre | Avec plusieurs personnages | Joueur |
| Historique des sessions | Les sessions de l'espace | Pour un membre | Joueur |

**Actions**

- Ouvrir un document → il se lit, sans se modifier (R-SES-25).
- Choisir un autre personnage → sa fiche s'affiche ; rien d'autre ne change (RB-12-07, RB-12-09).
- Créer un compte, pour un invité → son accès suit le compte (UC-09 A2).

**États**

- Vide : « Rien n'est partagé pour l'instant ». Sans personnage, un message dit que le MJ n'en a pas encore
  associé.
- Chargé : documents, et fiche s'il y en a une. L'invité lit que son accès vaut pour cette session et, une
  fois qu'elle est terminée, jusqu'à quand.
- Erreur : accès expiré ou révoqué. La vue se ferme et l'[écran d'erreur](#erreur-daccès) s'affiche.

**Partage.** Un document partagé apparaît tout de suite, avec un repère discret de nouveauté. Un partage
retiré disparaît aussi vite (AR-06). Le joueur ne voit ni dossier, ni épinglage, ni réglage, ni résumé, et
rien ne lui dit qu'un document caché existe (NFR-CONF-01).

**Accessibilité.** L'arrivée et le départ d'un document sont annoncés (NFR-ACC-02). On lit d'abord les
documents, puis la fiche (NFR-ACC-04).

**Recherche.** Un champ en tête de la vue cherche dans les titres visibles
([recherche du joueur](../search/ecrans.md#recherche-du-joueur)).

**Après le MVP** : la zone des notes du joueur.

**Écarts de la maquette**

- Elle montre la zone des notes du joueur.
- Elle ne montre ni l'historique, ni le choix du personnage, ni la recherche, ni la durée de l'accès invité.

## Erreur d'accès

Le joueur que le lien ne laisse pas entrer y apprend quoi faire, et rien d'autre.

Maquette : [erreur d'accès](../../../conception/ux/maquettes/sv5-joueur/erreur-acces/erreur-acces.dc.html).
Couvre : UC-09 A3, E1, E2 ; US-09-02 ; RB-09-08, RB-09-09, RB-09-21 ; AR-03. Espaces : aucun n'est nommé.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Zone de message d'erreur | « Ce lien n'est pas utilisable », et l'invitation à contacter le MJ | Toujours visible | Joueur |

Aucune action. L'écran n'a qu'un état, le même pour un lien expiré, révoqué, inventé, celui d'un espace
archivé ou en corbeille, ou une table complète. C'est cette égalité qui protège l'espace : la différence entre
deux messages serait déjà une information.

## Arbitrages

### AR-06 — Partage en direct côté joueur

**Décision** : un document partagé apparaît aussitôt, avec un repère discret. Un partage retiré disparaît
aussitôt. Aucune notification active au MVP : ni message qui surgit, ni compteur. L'apparition reste annoncée
aux lecteurs d'écran.

**Raison** : la vue joueur se lit à table, vite. Un message qui surgit détournerait l'attention de la partie.
Que le retrait soit aussi rapide que le partage découle du modèle : ce qui n'est plus partagé ne se lit plus.
L'annonce aux lecteurs d'écran est une autre question, réglée par NFR-ACC-02.

**Écarté** : une notification au moment du partage. Rien ne montre encore que les joueurs en ont besoin.

**Condition de retour** : les entretiens montrent que les joueurs ratent les nouveaux partages. La même
réponse vaudra pour le MJ : au MVP, sa zone des joueurs se met à jour quand un invité entre, sans notification.

### AR-12 — Partager n'est pas épingler

**Décision** : deux gestes distincts sur chaque document. En `LIVE`, partager un document durable l'épingle ;
épingler ne partage jamais. Un indicateur permanent dit ce que les joueurs voient, à part du panneau des
épinglés.

**Raison** : UC-08 rend les deux indépendants. Retirer un partage laisse le document épinglé, et un épinglé
non partagé reste caché aux joueurs. Sans deux repères, le MJ pourrait révéler un secret en croyant le ranger.

**Écarté** : un seul geste, où épingler partagerait.

**Condition de retour** : aucune.

### AR-18 — Configuration dans la vue session seule

**Décision** : le choix et l'ordre des panneaux se font dans la vue session, en mode configuration. Les
paramètres de campagne y renvoient, sans rien configurer eux-mêmes.

**Raison** : US-06-02 demande que la configuration se fasse dans la vue, même sans session. Deux endroits
pour le même réglage finiraient par se contredire. Le renvoi aide le MJ qui cherche d'abord dans les
paramètres.

**Écarté** : une zone de configuration dans les paramètres, qui ferait doublon ; aucun accès depuis les
paramètres, où certains MJ la cherchent.

**Condition de retour** : aucune.

## Les deux indicateurs du châssis

**Statut de session.** Il reste visible quel que soit le défilement. Sans lui, un MJ peut croire qu'il est en
direct alors que la session est terminée, et que les joueurs lisent ce qu'il écrit (AR-09).

**Partage.** Il répond d'un coup d'œil à « que voient-ils, là ? », sans ouvrir chaque document (AR-12).
