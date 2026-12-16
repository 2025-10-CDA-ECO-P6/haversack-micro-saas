---
type: reference
title: Exigences non fonctionnelles
description: Ce que l'utilisateur doit ressentir ou pouvoir vérifier partout dans le produit, en performance, hors connexion, confidentialité, accessibilité, langue et écoconception.
---

# Exigences non fonctionnelles

Vingt-huit exigences valent pour toutes les features. Les vingt premières se constatent en utilisant le produit, sans
connaître son code ; les huit d'écoconception se mesurent. Une règle propre à une feature est citée ici par son identifiant (UC, US, RB) et vit
dans cette feature.

Elles couvrent les priorités Must Have et Should Have de la
[matrice de priorités](../../conception/vision/matrice-de-priorites.md), sauf UC-13, qui vient plus tard.

| Famille | Exigences |
|---|---|
| [Performance perçue](#performance-perçue) | NFR-PERF-01 à 04 |
| [Hors connexion](#hors-connexion) | NFR-OFF-01 à 05 |
| [Confidentialité](#confidentialité) | NFR-CONF-01 à 04 |
| [Accessibilité](#accessibilité) | NFR-ACC-01 à 04 |
| [Langue](#langue) | NFR-I18N-01 à 03 |
| [Écoconception](#écoconception) | NFR-ECO-01 à 08 |

## Cibles mesurables

| Sujet | Cible |
|---|---|
| Accessibilité | WCAG 2.1 niveau AA guide la réalisation. Ce n'est pas un critère de recette : les critères ci-dessous le sont |
| Performance | Aucun seuil en millisecondes n'est fixé. La recette est une observation notée pour chaque exigence |
| Poids et vitesse du front | NFR-ECO-01 : 250 ko et 15 requêtes au premier chargement, pour l'App comme pour la Landing. Contrôlé en CI par `src/Web/packages/browser-smoke`, avec une exception notée pour la Landing. À la construction, `src/Web/apps/App/angular.json` et `src/Web/apps/Landing/angular.json` gardent les seuils d'Angular : alerte à 500 kB, erreur à 1 MB |
| Stockage en mode local | Aucun quota du produit : seule la capacité de l'appareil limite |

Les limites des offres sont dans la [vision](../../conception/vision/vision.md#3-modèle-de-monétisation).
Elles ne valent que pour les espaces en ligne.

## Performance perçue

### NFR-PERF-01 — Fluidité de la navigation en session

En cours de partie, le MJ retrouve le document qu'il cherche avant que la conversation à table n'ait marqué
de pause perceptible. Consulter un PNJ, épingler un document ou lancer une recherche ne crée pas d'attente
visible pour les joueurs.

**Pourquoi** : le temps perdu à chercher casse le rythme de jeu. Une vue session qui fait attendre déplace
le problème au lieu de le résoudre.

**Portée** : session `LIVE`, en mode local comme avec un compte. La préparation et la vue joueur n'ont pas
cette contrainte.

- Changer de panneau, ouvrir un document en vue condensée et revenir : personne à table ne voit d'attente.
- Un document épinglé apparaît aussitôt dans son panneau, sans confirmation à attendre.
- Un document épinglé s'ouvre, lisible, avant toute pause dans la conversation.
- Une campagne très remplie se parcourt aussi vite qu'une campagne presque vide.
- À la reprise d'une session interrompue (UC-06 A5), les panneaux configurés reviennent sans attente visible.

Liens : UC-06 ; US-06-01 à US-06-05 ; RB-06-05, RB-06-09, RB-06-15, RB-06-16.

### NFR-PERF-02 — Réactivité à la première interaction

L'application s'affiche et devient utilisable dès que le MJ ou le joueur l'ouvre, sans écran de chargement
prolongé qui retarderait le début d'une session.

**Pourquoi** : l'entrée sans friction est le premier différenciant. Un MJ qui prépare en trente minutes le
soir abandonne un outil lent à ouvrir.

**Portée** : la synchronisation d'un compte peut continuer en arrière-plan. Les pertes de réseau relèvent de
NFR-OFF-04 et NFR-OFF-05.

- Un MJ qui a déjà du contenu agit dès le premier écran, sans phase de chargement distincte.
- Un nouvel utilisateur peut créer son premier contenu dès l'ouverture.
- Un joueur voit le contenu partagé sans phase de chargement entre le lien et l'affichage (la saisie du nom
  mise à part).
- Après six semaines d'absence, le contenu est dans l'état où il a été laissé, sans initialisation visible.
- Sur un réseau lent, le contenu local est disponible sans attendre le réseau.

Liens : UC-06, UC-09 ; US-06-01 ; RB-06-02.

### NFR-PERF-03 — Continuité pendant les actions de session

Créer une note à la volée, épingler un document ou partager une information pendant une session active ne
gèle pas l'interface et n'oblige pas le MJ à attendre une confirmation avant de continuer.

**Pourquoi** : le MJ fait ces gestes parce qu'un joueur vient de le surprendre. Un gel à ce moment coupe la
narration.

**Portée** : session `LIVE`, réseau normal. L'ajout après la session (UC-07 A5) n'est pas concerné.

- Une note créée avec son seul titre est rattachée à la session, et le MJ enchaîne sans indicateur bloquant.
- Un PNJ ou un lieu créé avec son seul nom est épinglé et consultable aussitôt.
- Après un partage, le MJ enchaîne sans gel, et le document devient visible dans la vue joueur.
- Un épinglage, manuel ou automatique, ne crée pas d'attente.
- Plusieurs actions rapprochées ne ralentissent pas l'interface : la dernière est aussi fluide que la première.

Le passage d'une note de « privé MJ » à « visible par les joueurs » suit la même exigence.

Liens : UC-06, UC-07 (nominal, A1, A3, A4), UC-08 A3 ; US-06-04, US-06-05, US-UC-07, US-UC-08 ; RB-06-13,
RB-06-17.

### NFR-PERF-04 — Résultats de recherche immédiats

La recherche dans un espace montre des résultats avant que le MJ n'ait eu le temps de détourner le regard de
la table.

**Pourquoi** : en session, la recherche sert quand le document manque dans les panneaux. Lente, elle renvoie
le MJ à ses anciens fichiers.

**Portée** : recherche par titre, dans l'espace ouvert, en préparation comme en session, par le MJ ou par le
joueur (UC-14 A4). La recherche dans le texte des documents et entre espaces est hors MVP.

- Les résultats suivent la frappe, sans validation.
- En session, ils s'ouvrent dans un panneau latéral et la vue session reste active.
- Pour le MJ, les éléments liés à la session (épinglés, notes, scénario et documents qu'il relie) viennent en tête,
  sans délai de plus. Pour un joueur, rien ne vient en tête : l'ordre révélerait ce qui est épinglé (RB-14-08).
- Pour le MJ, un filtre par type s'applique aussitôt aux résultats affichés.
- Un espace très rempli répond aussi vite qu'un espace presque vide.
- L'absence de résultat s'affiche aussi vite que des résultats.

Liens : UC-06 A3, UC-14 ; US-14-01 à US-14-03 ; RB-14-01, RB-14-02, RB-14-03, RB-14-07, RB-14-08.

## Hors connexion

La synchronisation hors connexion entre plusieurs appareils est exclue du MVP. Elle ne concerne aucune des
exigences qui suivent.

### NFR-OFF-01 — Utilisation intégrale sans connexion en mode local

Un MJ en mode local peut préparer une campagne, capturer du contenu dans son espace personnel, structurer des
scénarios, organiser ses documents, lancer et piloter une vue session, sans aucune connexion réseau.

**Pourquoi** : le mode local promet de commencer sans rien demander. Un outil local qui exige le réseau ne
laisse pas ses données à l'utilisateur.

**Portée** : préparation, session, création à la volée et recherche locale. Le partage, l'accès joueur et la
sauvegarde en ligne demandent un compte et une connexion.

- Réseau coupé avant l'ouverture, le MJ crée une campagne, des documents et des dossiers. Aucune erreur,
  aucune fonction de préparation grisée. Seule exception, annoncée à l'écran : l'image, qui demande un compte
  (R-LOC-33).
- Il lance une session sur une campagne déjà préparée : panneaux, documents, notes et création à la volée
  répondent, sans gel dû au réseau.
- Dans un lieu sans réseau, le comportement est le même qu'avec une connexion.
- Les fonctions en ligne restent visibles, marquées indisponibles, avec une invite à créer un compte. Elles
  n'affichent pas d'erreur réseau.

Liens : UC-01, UC-06 ; US-UC-01 ; RB-01-01, RB-01-04, RB-01-06.

### NFR-OFF-02 — Durabilité des données locales

Les données saisies en mode local se retrouvent intactes à l'ouverture suivante, sur le même appareil et dans
le même navigateur, même après avoir fermé le navigateur ou redémarré l'appareil.

**Pourquoi** : un MJ qui joue une fois par mois doit retrouver sa préparation. Un outil qui oublie vaut moins
qu'un carnet.

**Portée** : espaces, documents, dossiers et configurations. Un effacement par l'utilisateur, ou par
l'appareil en manque de place, relève de NFR-OFF-03 et d'UC-01 A3.

- Après fermeture et réouverture du navigateur, aucun contenu ne manque, aucun document n'est partiel.
- Après plusieurs semaines, le contenu, les dossiers et la configuration de la vue session sont inchangés.
- Après un redémarrage de l'appareil, tout est dans le même état.
- Si l'appareil refuse de garantir la conservation, les données sont gardées au mieux et un bandeau non
  bloquant dit le risque.

Liens : UC-01 (A2, E1) ; US-01-02 ; RB-01-04, RB-01-14.

### NFR-OFF-03 — Aucune perte silencieuse de données locales

Si les données locales risquent de ne plus être disponibles, l'application avertit le MJ explicitement, sans
le bloquer, et lui propose une action pour les mettre en sécurité.

**Pourquoi** : l'appareil ne peut pas toujours garantir la conservation. Ce risque est admis ; le taire ne
l'est pas.

**Portée** : deux alertes différentes, avec deux messages. La garantie refusée est un risque futur ; le
stockage plein est un échec immédiat. Le seuil de remplissage n'est pas fixé ici (RB-01-05). L'effacement
volontaire par l'utilisateur est hors portée.

- Garantie de conservation refusée : un message visible sans navigation décrit le risque en mots simples et
  propose une action.
- Stockage plein : un message dit que l'enregistrement a échoué, que l'existant est intact, et propose une
  action.
- L'action proposée est concrète : créer un compte pour migrer, ou exporter.
- Aucune perte possible dans le périmètre de l'application n'arrive sans message affiché avant. Cela vaut pour la
  copie locale d'un espace importé, effacée une fois l'import confirmé (R-LOC-37).
- L'alerte n'arrête ni l'action en cours ni l'interface.

Liens : UC-01 (A3, E1) ; US-01-06 ; RB-01-05, RB-01-12, RB-01-13, RB-01-14.

### NFR-OFF-04 — Perte de réseau pendant une session en ligne

Un MJ avec un compte qui perd sa connexion en session continue à saisir des notes et à consulter les
documents déjà chargés. L'application garde les modifications en attente et les synchronise au retour du
réseau, sans action de sa part.

**Pourquoi** : on joue dans des appartements, des cafés, des associations. Une coupure de deux minutes ne
doit pas arrêter toute une table.

**Portée** : coupure passagère, un seul appareil, session active. Charger un document jamais ouvert et
partager en direct demandent le réseau. Se déconnecter avec une saisie en attente la perd, après un avertissement
(R-ACC-18).

- Le contenu en cours de saisie reste à l'écran, et une notification dit que la synchronisation attend.
- Pendant la coupure, le MJ écrit de nouvelles notes, lit les documents chargés et change de panneau.
- Au retour du réseau, tout part sans action, et la notification disparaît ou dit que c'est fait.
- Après une longue coupure, les modifications partent dans l'ordre de leur saisie.
- La notification ne couvre pas la vue session, ne la suspend pas et ne demande rien.
- Aucune note n'est perdue, et l'écran correspond à l'état synchronisé.

Liens : UC-06 E1, UC-08, UC-09 ; US-06-04, US-06-09 ; RB-06-14, RB-06-29.

### NFR-OFF-05 — Perte de réseau pendant la préparation en ligne

Un MJ avec un compte qui perd sa connexion pendant qu'il modifie un document ou un scénario, hors session, ne
perd pas son travail. Les modifications sont gardées puis synchronisées au retour du réseau, sans action de
sa part.

**Pourquoi** : préparer prend des heures, seul. Une saisie perdue ne se rattrape pas toujours avant la partie.

**Portée** : coupure passagère, un seul appareil. Le contenu jamais ouvert demande le réseau. Se déconnecter avec une
saisie en attente la perd, après un avertissement (R-ACC-18).

- Le contenu en cours reste à l'écran et modifiable, et une notification dit que la synchronisation attend.
- Au retour du réseau, tout part sans action, et la notification disparaît ou dit que c'est fait.
- Après une longue coupure, les modifications partent dans l'ordre de leur saisie.
- Aucune modification n'est perdue, et l'écran correspond à l'état synchronisé.

Liens : UC-03 E2, UC-04 ; US-UC-03, US-UC-04.

## Confidentialité

### NFR-CONF-01 — Séparation entre les notes du MJ et la vue des joueurs

Un joueur, avec un compte ou par un lien, ne voit jamais ce que le MJ a gardé privé, quels que soient les
documents qu'il explore. Cette séparation est permanente et ne demande aucune action de plus au MJ.

**Pourquoi** : le MJ décide seul de ce qui est révélé, et quand. Si la frontière dépendait de son attention,
il ne confierait pas ses secrets à l'outil.

**Portée** : du MJ vers le joueur. Les notes propres au joueur sont
[hors MVP](../../conception/vision/matrice-de-priorites.md#notes-personnelles-joueur). Le partage vaut pour
tous les joueurs à la fois, pas joueur par joueur. Une exception est voulue : le joueur lit la fiche du
personnage que le MJ lui a associé, même privée (RB-12-01).

- Pendant une session, le joueur ne voit que les documents rendus « visibles par les joueurs », sans que le
  MJ ait eu à masquer les autres.
- Un invité voit la même chose qu'un joueur avec un compte, dans la portée de son accès.
- Un document épinglé mais non partagé n'apparaît pas : épingler n'est pas partager.
- L'adresse directe d'un document non partagé est refusée par un `404`, qui ne révèle pas qu'il existe.

Liens : UC-06, UC-09, UC-11 ; US-UC-09 ; RB-09-04, RB-12-01.

### NFR-CONF-02 — Isolation des données en mode local

En mode local, aucune donnée saisie par le MJ ne quitte son appareil sans une action explicite de sa part :
création de compte avec migration, ou export. L'application ne contacte aucun service extérieur pour ce
contenu.

**Pourquoi** : « vos données restent à vous » est le premier différenciant. Une seule transmission cachée
viderait la promesse.

**Portée** : tout le contenu local, espace personnel compris. Des compteurs d'usage, sans contenu, restent sur
l'appareil et partent avec la migration (R-LOC-31). Le risque d'un appareil partagé relève de NFR-CONF-04.

- Avec une connexion disponible, préparer et jouer n'envoie aucun contenu à un service extérieur.
- Réseau coupé, rien ne change pour la préparation et la session, et aucun avertissement réseau n'apparaît.
- Une action qui demande un compte affiche une invite claire et non bloquante. Rien n'est transmis avant la
  création du compte et la confirmation de la migration.
- À la création du compte, l'application montre les espaces trouvés, leur volume et leur date, et attend une
  confirmation avant de migrer.

Liens : UC-01 (A1) ; US-UC-01, US-UC-10 ; RB-01-01, RB-01-09, RB-01-15, RB-10-04.

### NFR-CONF-03 — Suppression effective des données personnelles

Quand un utilisateur supprime son compte, ses données personnelles sont réellement supprimées du produit, et
il en reçoit la confirmation. Il ne peut pas revenir en arrière : un nouveau compte repart vide.

**Pourquoi** : le droit à l'effacement est une obligation (RGPD, article 17), et pouvoir partir sans laisser
de traces est une condition de confiance.

**Portée** : les comptes, gratuits ou Pro. Les données d'un invité sans compte suivent la fin de son accès
(RB-09-18, RB-09-20). Le détail par catégorie de données est dans les features concernées.

- La demande aboutit à une confirmation visible. Nom d'affichage, adresse et moyens de connexion ne sont plus
  accessibles.
- L'écran dit qu'une copie peut rester 30 jours dans les sauvegardes, et renvoie à la politique de confidentialité.
- Ses espaces sont supprimés avec le compte. L'écran demande de régler d'abord ceux qui ont d'autres membres,
  mais le serveur ne bloque pas.
- Après le MVP, quand un joueur pourra écrire dans l'espace d'un autre : ce qu'il y a partagé reste sous une identité
  anonyme, documents `GM_ONLY` compris. Seuls ses documents `PLAYER_PRIVATE` sont supprimés (RB-10-18).
- Une reconnexion avec la même adresse et le même mot de passe échoue, avec un message générique qui ne dit pas si le compte a
  existé.

Un compte n'existe qu'après la saisie du code reçu par e-mail, ou après une connexion Google, qui prouve
l'adresse. Elle est donc toujours confirmée avant une demande de suppression.

Liens : UC-09, UC-10 (A4) ; US-UC-10.

### NFR-CONF-04 — Transparence sur un appareil partagé

En mode local, l'application dit toujours au MJ, de façon visible et non bloquante, qu'une autre personne
ayant accès à l'appareil peut lire ses données. Elle lui propose un moyen de les protéger.

**Pourquoi** : le mode local n'a ni compte ni mot de passe. Dire cette limite vaut mieux que promettre une
sécurité absente.

**Portée** : informer, pas protéger. Les données locales ne sont pas chiffrées au MVP, et l'application ne
cherche pas à savoir si l'appareil est partagé.

- Un bandeau l'annonce dès les premières interactions et propose de créer un compte.
- Il reste tant que le MJ est en mode local, sans gêner l'usage.
- Il est distinct du bandeau de durabilité (NFR-OFF-03) : deux risques, deux messages, jamais fusionnés.
- Son action mène à la création de compte (UC-10), proposée et jamais imposée.

Liens : UC-01, UC-10 ; US-UC-01 ; RB-01-14.

## Accessibilité

Les exigences tiennent aux conditions réelles d'une partie : lumière tamisée, mains occupées, lecture en un
coup d'œil. Le contenu écrit par le MJ, les outils tiers et les réglages de l'appareil sont hors portée.

### NFR-ACC-01 — Utilisation sans souris ni écran tactile

Toutes les fonctions sont accessibles au clavier seul ou avec un dispositif équivalent. Aucune action
critique (créer, consulter, partager, rechercher) ne demande une souris ou un écran tactile.

**Pourquoi** : en partie, une main est souvent prise. Pour certaines personnes, le clavier est le seul accès.
Les lecteurs d'écran en dépendent aussi.

- En session, au clavier seul : changer de panneau, ouvrir un document, l'épingler, prendre une note, la
  rendre visible par les joueurs, lancer une recherche.
- En préparation, au clavier seul : de l'ouverture de l'application à la création d'une campagne, puis au
  titre d'une session et à la vue session.
- Côté joueur, au clavier seul : saisir son nom, entrer dans la vue joueur, parcourir les documents partagés.
- L'élément qui a le focus est toujours visible.
- Aucun parcours du MVP ne contient d'action impossible à atteindre ou sans effet au clavier.
- L'ordre de passage suit la page, du général au particulier, sans saut entre zones sans rapport.

Liens : UC-02 à UC-09, UC-11, UC-12, UC-14 ; US-06-03, US-06-04, US-06-05, US-14-01, US-14-03.

### NFR-ACC-02 — Compatibilité avec les lecteurs d'écran

Le contenu et les actions sont lisibles et utilisables avec les lecteurs d'écran habituels. Les éléments
interactifs sont identifiables, les zones sont structurées, et les changements d'état sont annoncés.

**Pourquoi** : un produit qui se dit ouvert à tous ne peut pas exclure en silence les personnes malvoyantes.
La vue session, qui change sans cesse, est le cas le plus exigeant.

**Portée** : les outils à jour. Les outils anciens ou non maintenus sont hors portée.

- Un MJ crée une campagne, donne un titre et lance une session avec le seul retour du lecteur d'écran.
- En vue session, il identifie les panneaux, ouvre un document et revient, en sachant toujours où il est.
- Sont annoncés sans déplacer le focus : note créée, document épinglé, visibilité changée, résultats chargés,
  notification affichée (perte de connexion, stockage sous pression).
- Un joueur ouvre le lien, saisit son nom, parcourt la liste et lit les documents partagés sans aide.
- Chaque bouton, champ et lien annonce son rôle et son libellé.

Liens : UC-06, UC-09, UC-14 ; US-06-01, US-06-03, US-06-04, US-06-07, US-14-03 ; NFR-ACC-01.

### NFR-ACC-03 — Lisibilité en faible éclairage

Le contraste entre le texte et le fond suffit pour lire l'application dans la lumière d'une soirée de jeu :
lampe d'ambiance, pièce partiellement éclairée.

**Pourquoi** : on joue le soir. Monter la luminosité ou se pencher vers l'écran casse l'ambiance de la table.

**Portée** : sans dépendre d'un mode sombre ni d'un réglage de l'appareil. L'obscurité totale et le plein
soleil sont hors portée.

- Documents, notes et résultats de recherche se lisent sans toucher à la luminosité ni se rapprocher.
- Les messages non bloquants (synchronisation, stockage) se lisent sans les chercher.
- Les libellés, boutons et indicateurs se lisent, y compris en vue condensée.
- La vue joueur se lit sur l'appareil du joueur, sans réglage préalable.
- Aucun élément, dans son état par défaut, n'éblouit au point de gêner la lecture du texte voisin.

Liens : UC-06, UC-09, UC-14 ; US-06-03, US-06-04, US-06-07, US-14-03.

### NFR-ACC-04 — Taille de texte en session

Le texte de la vue session est assez grand pour une lecture rapide à distance normale de l'écran, sans zoom
ni réglage.

**Pourquoi** : en partie, le MJ cherche un nom ou lit trois lignes pendant que la table parle. Se pencher
vers l'écran coupe le contact avec les joueurs.

**Portée** : uniquement pendant une session. Ne pas la citer pour un écran de préparation. La projection en
salle est hors portée.

- Le titre d'un document dans un panneau se lit d'un coup d'œil, sans se rapprocher.
- Les premières lignes d'une note se lisent sans quitter la table.
- Les titres des résultats de recherche se lisent sans zoomer ni ouvrir chaque résultat.
- Les documents partagés se lisent depuis la place du joueur, sur son propre appareil.
- Cette taille est celle de l'ouverture : rien à régler avant de jouer.

Liens : UC-06, UC-09, UC-14 ; US-06-03, US-06-04, US-06-07, US-14-03.

## Langue

### NFR-I18N-01 — Interface en français

Toute l'interface est en français correct et cohérent : libellés, erreurs, notifications, aides,
confirmations. Aucun texte en langue étrangère n'apparaît dans l'usage normal.

**Pourquoi** : le MVP s'adresse aux tables francophones. Un fragment étranger donne l'impression d'un outil
inachevé, ou fait pour d'autres.

**Portée** : les textes écrits par l'application, côté MJ et côté joueur. Le contenu des utilisateurs relève
de NFR-I18N-03.

- Sur tous les écrans du MJ, aucun libellé, message ou titre n'est en langue étrangère.
- Il en va de même sur tous les écrans du joueur.
- Les états rares (aucun résultat, perte de connexion, stockage sous pression, suppression de compte) sont en
  français et compréhensibles sans connaître l'outil.
- Une personne qui ne lit que le français termine tous les parcours du MVP.

Liens : UC-01 à UC-14, sauf UC-13 ; US-UC-01, US-UC-06, US-UC-09, US-UC-10, US-UC-14.

### NFR-I18N-02 — Ajouter une langue sans refonte

Ajouter une langue d'interface est un travail de traduction, pas de reconception. Les écrans et les parcours
restent les mêmes quelle que soit la longueur des libellés.

**Pourquoi** : aucune autre langue n'est prévue au MVP, mais une mise en page figée autour du français
obligerait à tout refaire le jour venu.

**Portée** : la capacité d'accueil, pas la traduction ni les formats de date, de nombre ou de monnaie.

- Une nouvelle langue s'ajoute sans changer les parcours ni casser la mise en page.
- Avec des libellés deux fois plus longs, rien ne se chevauche, ne déborde ou n'est coupé sans l'indiquer.
- Avec des libellés bien plus courts, la page reste lisible et équilibrée.
- Aucun enchaînement d'écrans ne dépend de la longueur d'un texte.
- Les confirmations, erreurs et notifications restent entières et lisibles, longues ou courtes.

Liens : UC-01, UC-02, UC-06, UC-09, UC-14 ; US-UC-01, US-UC-02, US-UC-06, US-UC-14.

### NFR-I18N-03 — Contenu dans toutes les langues

La langue de l'interface n'impose rien au contenu. Le MJ écrit ses titres, notes et documents dans la langue
qu'il veut, y compris une langue inventée pour sa campagne.

**Pourquoi** : un MJ nomme ses lieux en japonais ou en elfique. Un outil qui le gêne à ce moment choisit son
univers à sa place.

**Portée** : saisie, enregistrement, affichage et recherche par titre. La mise en page de droite à gauche ou
verticale est hors MVP. L'outil ne corrige pas l'orthographe.

- Un titre, une note ou une description en anglais, en espagnol, en japonais ou en langue inventée se
  retrouve tel que saisi, sans erreur.
- Un titre aux caractères inhabituels s'affiche correctement dans la bibliothèque et en vue session.
- Une partie d'un titre étranger ou inventé suffit à le trouver, comme en français.
- Le document s'affiche sans défaut en vue session, en vue joueur et dans les résultats.
- Un groupe qui joue dans une autre langue ne perd aucune fonction.

Liens : UC-03, UC-04, UC-06, UC-07, UC-08, UC-14 ; US-UC-03, US-UC-04, US-UC-06, US-UC-07, US-UC-08,
US-UC-14.

## Écoconception

Seuils de départ, acceptés le 15 décembre 2026 et à revoir avec les premiers écrans. Les raisons sont dans
[le cadrage](dossier-projet/ecoconception.md).

| Identifiant | Exigence | Contrôle prévu | Aujourd'hui |
|---|---|---|---|
| NFR-ECO-01 Poids | Les limites O3a et O3b du [budget](dossier-projet/ecoconception.md#budget-environnemental) | Navigateur automatisé, en CI | Premier chargement contrôlé. App : sous la limite. Landing : au-dessus, exception notée |
| NFR-ECO-02 Compression | Toute réponse HTML, CSS, JavaScript ou JSON de plus de 1 ko est compressée, sauf exception de sécurité écrite | Test HTTP sur chaque app et sur l'API | App : oui pour son JavaScript. Landing : non. API : non vérifié |
| NFR-ECO-03 Seconde visite | Sans nouvelle version, 30 ko au plus et aucun JavaScript retéléchargé | Deux visites de suite | À mesurer |
| NFR-ECO-04 Session calme | Sans partage, la vue du joueur fait au plus 60 requêtes par heure, et aucune quand l'onglet est caché. Le mode de secours, quand le canal est fermé, n'y est pas soumis ([réglages](../architecture/temps-reel.md#les-réglages)) | Horloge simulée | À coder |
| NFR-ECO-05 Images | Au plus 300 ko et deux fois la largeur affichée ; l'original seulement à la demande | Test avec une image de 10 MiB | À coder |
| NFR-ECO-06 Matériel | Les parcours indispensables marchent avec un processeur de dix ans, un navigateur de deux ans, et à 512 kbit/s | Essai à la main, matériel noté ; débit simulé | À essayer |
| NFR-ECO-07 Tiers et polices | Aucune requête vers un autre domaine, sauf la connexion Google choisie. Un fichier s'envoie par l'API (R-LIB-53). Au plus deux fichiers de police, 100 ko en tout | Navigateur automatisé | Vrai sur la page d'exemple |
| NFR-ECO-08 Fin de vie | L'objectif O5 du même budget | Revue du tableau des durées, puis tests | Non tenu |
