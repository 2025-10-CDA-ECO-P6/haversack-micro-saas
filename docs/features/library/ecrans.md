---
type: feature
title: "Bibliothèque : écrans"
description: Ce que le MJ voit et peut faire dans la navigation par dossiers, l'éditeur de document et l'éditeur de scénario.
---

# Bibliothèque : écrans

Aucun écran n'est codé. Trois écrans, tous côté MJ, en préparation. Ce qu'ils partagent avec les autres est
dans [l'interface](../../reference/interface.md). Un joueur lit les documents dans la vue joueur, décrite par
la feature sessions, sans jamais voir les dossiers (AR-03).

## Navigation par dossiers

Le MJ parcourt les dossiers de son espace, voit les documents de chacun et en crée de nouveaux.

Maquette : [navigation par dossiers](../../../conception/ux/maquettes/sv3-preparation/navigation-dossiers/navigation-dossiers.dc.html).
Couvre : UC-05, UC-04, AR-11, AR-16, AR-20. Espaces : `CAMPAIGN`, `ONE_SHOT`, `PERSONAL`.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Zone de navigation par dossiers | Les dossiers de l'espace, dans l'ordre choisi. « Non classés » y est un dossier comme un autre, placé à la fin | toujours visible ; « Non classés » masqué s'il est vide, sauf s'il est le seul dossier d'un espace personnel | MJ |
| Liste des documents | Titre et type des documents du dossier choisi | toujours visible | MJ |
| Corbeille | Documents supprimés, avec le temps qu'il leur reste | à la demande | MJ |

**Actions**

- Ouvrir un dossier → ses documents s'affichent (UC-05)
- Créer un document dans le dossier ouvert → un petit formulaire demande son titre, puis l'éditeur s'ouvre ; le
  document est dans ce dossier, et part de son modèle s'il en a un (R-LIB-44, UC-05 A3)
- Créer une note rapide → l'éditeur s'ouvre aussitôt, avec un titre généré (R-LIB-07)
- Ouvrir un document → l'éditeur s'ouvre (UC-04)
- Créer un dossier, avec un nom et, si le MJ le veut, un type et un modèle par défaut → il apparaît en fin de liste
  (UC-05)
- Renommer un dossier, quel qu'il soit → le nom change, les documents restent (UC-05 A1, AR-20)
- Changer l'ordre d'un dossier, par son numéro → l'ordre est gardé (UC-05 A2)
- Régler le type et le modèle par défaut d'un dossier → les prochains documents en tiennent compte (UC-05)
- Supprimer un dossier vide → il disparaît. S'il contient des documents, une surface de confirmation donne
  leur nombre et demande leur destination, sans choix fait d'avance (UC-05 E2, E3)
- Déplacer un ou plusieurs documents → ils quittent le dossier pour le dossier choisi (UC-05, AR-11)
- Ranger un document de l'espace personnel dans une campagne → l'écran dit que les liens vers d'autres documents
  seront abandonnés, puis le document est copié dans la campagne, privé MJ, et l'original part à la corbeille
  (R-LIB-37)
- Supprimer un document → il part à la corbeille, d'où on peut le restaurer pendant 30 jours (UC-04 A7)
- Restaurer un document depuis la corbeille → il retrouve son dossier, ses liens et sa visibilité. S'il était
  partagé, l'écran rappelle d'abord que les joueurs le verront de nouveau, et demande de confirmer (R-LIB-29)

**États**

- Vide : le dossier n'a pas de document ; une invite propose d'en créer un, avec un titre seul.
- Chargé : la liste montre le titre et le type de chaque document.
- Espace archivé : tout se lit, rien ne se modifie. La corbeille reste visible, mais rien ne s'y restaure
  (R-LIB-31).
- Erreur : sans réseau, une notification non bloquante le signale. Les dossiers et les documents déjà
  chargés restent lisibles ([NFR-OFF-05](../../reference/exigences.md#nfr-off-05--perte-de-réseau-pendant-la-préparation-en-ligne)).

**Accessibilité** : l'ajout et le déplacement d'un document sont annoncés sans déplacer le focus
(NFR-ACC-02). Tout se fait au clavier (NFR-ACC-01). Ordre de lecture : dossiers, puis documents.

**Mode local** : tout fonctionne sans compte, sauf la corbeille : supprimer efface aussitôt, après confirmation
(R-LOC-34).

**Après le MVP** : réordonner les dossiers par glisser-déposer.

**Écarts avec la maquette**

- Elle dessine des poignées de déplacement sur les dossiers. Au MVP, l'ordre se règle par un numéro.
- Elle n'a pas de corbeille : une [maquette à part](../../../conception/ux/maquettes/sv3-preparation/corbeille/corbeille.dc.html)
  la montre. Elle n'a pas non plus de réglage du type et du modèle d'un dossier.
- Elle ne montre pas le petit formulaire qui demande le titre d'un nouveau document (R-LIB-44).
- En mode local, elle annonce « Connexion au cloud perdue » et une synchronisation au retour. Le mode local n'a
  rien à synchroniser : couper le réseau n'y affiche rien.
- Elle cite NFR-OFF-04, l'exigence de la session. En préparation, c'est NFR-OFF-05.

## Éditeur de document

Le MJ crée ou modifie un document : un titre, des blocs libres, et le reste s'il le veut.

Maquette : [éditeur de document](../../../conception/ux/maquettes/sv3-preparation/editeur-document/editeur-document.dc.html).
Couvre : UC-04, UC-07, AR-11, AR-19. Espaces : `CAMPAIGN`, `ONE_SHOT`, `PERSONAL`.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| En-tête du document | Titre, seul champ obligatoire, et type, « Aucun type » au départ | toujours visible | MJ |
| Contenu libre | Les blocs, les uns sous les autres | toujours visible, jamais repliée (AR-19) | MJ |
| Propriétés | Champs du type choisi | seulement si le type en a ; repliée par défaut | MJ |
| Visibilité et métadonnées | Privé MJ ou visible par les joueurs, dossier, tags, « Utiliser comme modèle » | configurable | MJ |
| Documents liés | Titres des documents cités, cliquables, et champ « + lier un document » | repliée par défaut | MJ |

Rester sans type est un choix normal, pas un document incomplet.

**Actions**

- Corriger le titre → il est enregistré ; un titre vide est refusé (UC-04 E1)
- Choisir un type → ses propriétés apparaissent ; les blocs ne changent pas (UC-04 A2)
- Changer ou retirer le type d'un scénario dont des propriétés sont remplies → l'écran nomme celles qui seront
  perdues et demande de confirmer ; annuler ne change rien (R-LIB-39)
- Écrire → le document s'enregistre deux secondes après la dernière frappe, et quand on le quitte (R-LIB-49)
- Mettre en forme un texte → deux niveaux de titre, listes à puces et numérotées, gras et italique
- Ajouter un bloc, à la fin ou entre deux autres → un menu propose texte, description, liste, image et
  séparateur ; checklist et tableau viennent ensuite, [dans le MVP](domaine.md#blocs) (UC-04). Le « + » entre deux
  blocs et la poignée d'un bloc apparaissent au survol ou au focus ; le « + » de fin reste visible
- Monter, descendre ou supprimer un bloc, à la souris ou au clavier → l'ordre change, et le changement est
  annoncé (NFR-ACC-01, NFR-ACC-02)
- Ajouter ou retirer un tag → le document le porte ou non (UC-04)
- Lier un document, en cherchant son titre → il apparaît dans les documents liés (UC-04)
- Changer de dossier → le document quitte l'ancien (UC-05). Depuis l'espace personnel, le ranger dans une campagne
  suit la [navigation par dossiers](#navigation-par-dossiers) (R-LIB-37)
- Utiliser comme modèle → le document devient proposé dans les réglages des dossiers (UC-05)
- Supprimer → le document part à la corbeille, et l'éditeur se ferme (UC-04 A7)

**États**

- Vide : le titre seul, et une invite à ajouter un bloc. Le document est déjà enregistré, privé MJ.
- Chargé : tout ce qui a été enregistré, avec la mention « Enregistré ».
- Depuis un modèle : une mention dit que le document part d'une copie.
- Espace archivé : tout se lit, rien ne se modifie, et une mention dit pourquoi. Désarchiver se fait dans les
  paramètres de l'espace, par son propriétaire.
- Erreur : sans réseau, une notification non bloquante le signale. Le MJ continue d'écrire ; tout part au
  retour, dans l'ordre de saisie
  ([NFR-OFF-05](../../reference/exigences.md#nfr-off-05--perte-de-réseau-pendant-la-préparation-en-ligne)).
- Document trop lourd : l'enregistrement est refusé, un message donne la limite, et le texte reste à l'écran
  (R-LIB-45).
- Onglet fermé hors ligne avec une saisie non envoyée : le navigateur avertit avant de fermer (R-LIB-50).
- Conflit : le document a changé ailleurs. Le MJ choisit « Garder ma version » ou « Prendre la version enregistrée ».
  Le texte écarté reste affiché jusqu'au choix, pour être copié (R-LIB-48).

**Accessibilité** : l'ajout, le retrait et le déplacement d'un bloc, et le changement de visibilité, sont
annoncés sans déplacer le focus (NFR-ACC-02). Ordre de lecture : titre, contenu, propriétés, visibilité.

**Partage**

- Partager demande une confirmation : « visible par tous les membres et les invités actifs » (UC-08). Le
  document le reste jusqu'au retrait.
- Retirer le partage le rend privé aussitôt.
- L'éditeur partage, il n'épingle pas : épingler est un geste de la vue session, et les deux sont
  indépendants (AR-12).
- Dans un espace personnel, le partage est absent : il n'y a pas de joueurs.

**Mode local** : écrire, typer, ranger et lier marchent sans compte. Le partage et l'image y sont désactivés : ils
demandent un compte, et une invite contextuelle le dit (RB-01-06, R-LOC-33, AR-13).

**Après le MVP** : la zone « Référencé par », sous les documents liés, repliée, en lecture seule (AR-11,
US-04-06) ; les types personnalisés.

**Écarts avec la maquette**

- Elle montre « Référencé par » : cette zone attend après le MVP.
- Elle propose « Note perso joueur » parmi les visibilités. Le MJ n'en a que deux, privé MJ et visible par les
  joueurs.
- Elle donne à un PNJ les propriétés rôle, faction et attitude. Au MVP, un PNJ n'en a pas : ces informations
  vont dans les blocs.
- Elle déplie les propriétés au-dessus du contenu. Elles sont repliées par défaut, et le contenu passe avant.
- Elle n'a ni « + lier un document » ni « Utiliser comme modèle ».
- Elle montre toujours la poignée de chaque bloc, et aucun « + » entre deux blocs. Les deux apparaissent au survol ou
  au focus.
- Elle cite NFR-OFF-04, l'exigence de la session. En préparation, c'est NFR-OFF-05.

## Éditeur de scénario

Le MJ structure un scénario : informations générales, scènes, documents liés. C'est l'éditeur de document,
avec ce qui suit en plus.

Maquette : [éditeur de scénario](../../../conception/ux/maquettes/sv3-preparation/editeur-scenario/editeur-scenario.dc.html).
Couvre : UC-03, AR-19. Espaces : `CAMPAIGN`, `ONE_SHOT`, `PERSONAL`.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Informations générales | Titre, résumé, contexte, objectif narratif et statut | toujours visible | MJ |
| Scènes | Liste numérotée, à gauche. Choisir une scène l'ouvre au centre | dès qu'une scène existe ; absente sinon (UC-03 A1) | MJ |
| Édition de la scène | Titre et blocs de la scène, ses documents liés et ses révélations | quand une scène est choisie ; sinon, le contenu du scénario | MJ |
| Révélations joueurs | Les documents préparés pour les joueurs, liés à la scène, avec leur visibilité | dans la scène ouverte | MJ |

Le scénario et la scène partagent le même écran. Un fil d'Ariane, « Scénario › Scène 2 », dit où l'on écrit et
ramène au scénario.

**Actions**

- Saisir les informations générales → elles sont enregistrées avec le scénario (UC-03)
- Choisir un statut → il est enregistré avec le scénario (US-03-06). L'écran qui liste les scénarios et les filtre
  par statut est [à décider](besoin.md#à-décider)
- Ajouter une scène, en donnant son titre → elle est créée, liée et ouverte (UC-03)
- Monter ou descendre une scène → son numéro change (RB-03-03)
- Retirer une scène → elle quitte le scénario mais reste dans l'espace ; le message le dit (RB-03-04)
- Lier un document au scénario ou à la scène, y compris une scène existante (UC-03 A2)
- Créer un document depuis le scénario ou la scène, en donnant son titre → il est lié aussitôt (UC-03 A3)
- Ajouter une révélation, en donnant son titre → un document privé est créé et lié. Le MJ n'a pas à savoir que
  c'est un document à part (US-03-04)
- Partager une révélation, d'ici ou de la vue session → les joueurs la voient ; la scène reste privée (UC-08)

**États**

- Vide : le titre seul, sans liste de scènes.
- Chargé : informations générales et scènes dans leur ordre.
- Erreur : comme l'éditeur de document.

**Accessibilité** : l'ajout, le retrait et le déplacement d'une scène sont annoncés sans déplacer le focus
(NFR-ACC-02). Ordre de lecture : informations générales, scènes, scène ouverte.

**Mode local** : comme l'éditeur de document.

**Après le MVP** : « Marquer comme réutilisable » et « Rejouer » (UC-13).

**Écarts avec la maquette**

- Elle dessine des poignées de déplacement sur les scènes. Au MVP, on monte ou on descend une scène.
- Elle affiche le statut « En préparation ». Les quatre statuts sont brouillon, prêt, joué et archivé.
- Elle présente les « informations partageables » comme un champ de la scène. Ce sont des révélations : des
  documents à part, que l'on partage un par un.
- Elle donne à la scène des champs « objectif » et « notes privées ». Au MVP, ce sont des blocs de la scène.

## Arbitrages

### AR-08 — Place des scénarios réutilisables

**Décision** : l'espace personnel est le foyer des scénarios réutilisables, visible au tableau de bord dès le
MVP. La bibliothèque « Mes scénarios », avec « Rejouer » et l'historique, vient après le MVP, dans l'espace
personnel. Depuis le tableau de bord, « Mes scénarios » sera un raccourci vers cette vue filtrée, pas un nouvel
écran de premier rang.

**Raison** : la bibliothèque est l'espace personnel lui-même (UC-13). La navigation n'aura donc rien à ajouter.

**Écarté** : garder une place vide au tableau de bord, alors que l'espace personnel y est déjà ; dessiner la
bibliothèque dès le MVP.

**Condition de retour** : quand UC-13 entre en réalisation.

### AR-16 — Dossiers de l'espace personnel

**Décision** : un espace personnel naît avec « Non classés » seul. Le propriétaire crée ses dossiers. Tant
qu'il n'en a pas d'autre, « Non classés » est affiché même vide. Ensuite, il suit la règle commune : masqué
s'il est vide, affiché sinon.

**Raison** : « Personnages » et « Joueurs » supposent une table de jeu. Et sans aucun dossier affiché, un espace
personnel neuf n'aurait aucun repère.

**Écarté** : les quatre dossiers de départ, sans objet pour une personne seule ; aucun dossier, car un document
doit toujours en avoir un.

**Condition de retour** : aucune.

### AR-20 — Dossiers par défaut modifiables

**Décision** : Personnages, Joueurs, Scénarios et Notes sont un point de départ. Le MJ peut les renommer et les
supprimer. Leur nom n'a aucun sens pour Haversack. Une seule exception : Notes porte le rôle `NOTES`, qui reçoit
les notes rapides et les notes de session. Ce rôle survit à un renommage ; si le dossier est supprimé, ces notes
vont dans « Non classés ». « Non classés » se renomme, mais ne se supprime jamais.

**Raison** : Thomas range par acte, Antoine par catégorie, Nadia ne range pas. Une arborescence figée gênerait
ceux qui ont déjà la leur. Il suffit d'un seul repli garanti pour qu'aucun document ne se perde.

**Écarté** : des dossiers de départ renommables mais non supprimables ; aucun dossier au départ, trop coûteux
pour qui n'a pas d'habitude ; plusieurs dossiers intouchables.

**Condition de retour** : aucune sur le principe. La liste et les noms proposés peuvent changer.
