# Backlog

Le travail avance par **sprints**. Un sprint livre une tranche complète : de l'écran à la base, testée, qui se montre. Il
n'a pas de durée fixe, car la capacité de travail n'est pas connue : il finit quand sa tranche marche.

Chaque sprint porte aussi ses bonnes pratiques d'écoconception, et suit le même cycle : **coder, mesurer, améliorer,
mesurer de nouveau**. On mesure avant d'améliorer : après, la comparaison n'est plus possible.

## Les sprints

| Sprint | La tranche | Bonnes pratiques | Avant l'examen d'écoconception |
|---|---|---|---|
| 1. Un document en ligne | Se connecter, créer et ouvrir une campagne, y écrire un document, le retrouver et le modifier | P1 compresser ; P4 un budget par écran ; P5 matériel ancien | Oui |
| 2. Des images | Ajouter une image à un document, et la relire | P2 taille utile ; P3 ne pas retélécharger | Oui |
| 3. En production | Mettre ces deux tranches en ligne sur le serveur à domicile, pour quelques testeurs avec des données d'essai, et choisir la taille de la machine d'OVH par un essai de charge | P6 une seule machine, sur mesure | Oui |
| 4. Sans compte | Préparer dans le navigateur, exporter un espace, passer au compte, et pouvoir supprimer ce compte | Le budget s'applique aux nouveaux écrans | Si le temps le permet |
| 5. La partie | Mener une session, avec sa vue et ses notes, en ligne et sans compte | Le budget de la vue session | Non |
| 6. Les joueurs | Après la [décision marché](../docs/reference/dossier-projet/note-de-cadrage.md#points-de-décision) : partager, inviter, mettre à jour en direct | Une session calme (NFR-ECO-04) | Non |

Les six pratiques sont dans [le référentiel](../docs/reference/dossier-projet/ecoconception/referentiel.md). Après le
sprint 3, les six sont appliquées : c'est ce que la certification peut demander, pour un examen fin mars ou début avril
2027. Si le temps manque, on coupe dans la tranche, jamais dans les mesures.

Les sprints 4, 5 et 6 sont les jalons J1, J2 et J3 de
[la note de cadrage](../docs/reference/dossier-projet/note-de-cadrage.md#jalons). Le reste du MVP, comme la corbeille ou
l'inscription à l'écran, se place à la préparation de chaque sprint, selon
[la matrice de priorités](vision/matrice-de-priorites.md).

**Seul le sprint en cours est découpé en tickets.** Découper les suivants maintenant serait deviner : ce qu'on apprend dans
un sprint change le suivant. Quand le dépôt public existera, chaque ticket deviendra une issue. Cette page continue de
faire foi : l'issue la recopie et suit l'avancement.

Comment passer d'une idée à un ticket prêt est dans
[concevoir une feature](../docs/guides/concevoir-une-feature.md).

### À savoir avant les sprints 2 et 3

- **Sprint 2** : une image s'envoie par l'API, qui la contrôle pendant l'envoi et l'affiche aussitôt (R-LIB-53). La
  feature [fichiers](../docs/features/fichiers.md) doit encore apprendre ce contrôle immédiat. La version réduite est
  faite sur le serveur et ne compte pas dans les 500 Mo (R-LIB-55). La façon de la faire se choisit avec le ticket.
- **Sprint 3** : faire d'abord le ticket de la [mesure d'usage](vision/matrice-de-priorites.md#instrumentation-de-validation-du-mvp),
  avant les premiers testeurs. Il porte la préparation (R-LIB-46) ; la vue session (R-SES-31) et le partage (R-SES-36)
  viennent avec leur sprint. Les compteurs ont leur propre feature, `usage`, à concevoir avec ce ticket. Un compte créé sans
  passer par le mode local est compté à part.
- **Sprint 3** : régler les comptes avant d'ouvrir, dans un ticket : durée d'une connexion (R-ACC-19), mot de passe
  (R-ACC-20, R-ACC-21).
- **Sprint 3** : les testeurs n'ont pas d'écran d'inscription. Le porteur crée leurs comptes, remet un mot de passe
  oublié et supprime les comptes, par l'API. Ils n'ont que des données d'essai, et aucun e-mail n'est nécessaire.
- **Page d'accueil** : la produire en fichiers fixes demande d'abord de prouver une autre protection contre les scripts
  ([1007](../docs/decisions/1007-angular-pour-les-deux-apps.md)).
- **Sprint 3** : décrire le serveur à domicile (modèle, année, processeur, mémoire), prévoir un wattmètre et un nom de
  domaine ([points ouverts](../docs/reference/dossier-projet/points-ouverts.md)). Les [précautions](../docs/reference/dossier-projet/dossier-d-architecture.md#déploiement) sont dans la vue de
  déploiement. Le passage chez OVH et l'ouverture au public attendent
  [le juriste](../docs/reference/dossier-projet/rgpd/cadrage-validation-pre-lancement-eu.md), comme la
  [cohorte pilote](decouverte/plan-de-recrutement.md#la-cohorte-pilote).

## Sprint 1 — Un document en ligne

**Une tranche complète, avec un compte**, choisie par le porteur du projet le 15 décembre 2026. C'est aussi le parcours
que mesure la démarche d'écoconception (UF1, dans
[les mesures](../docs/reference/dossier-projet/ecoconception/mesures.md#stratégie)).

### L'ordre

```mermaid
flowchart LR
    T1["T1<br/>Outil de mesure"] --> T2["T2<br/>Se connecter"]
    T2 --> T3["T3<br/>Campagnes"]
    T3 --> T4["T4<br/>Dossiers et documents"]
    T4 --> T5["T5<br/>Éditeur"]
    T4 --> T6["T6<br/>Recherche"]
    T5 --> T7["T7<br/>Parcours complet<br/>et mesure avant"]
    T6 --> T7
    T7 --> T8["T8<br/>Optimiser<br/>et mesure après"]
```

En texte : l'outil de mesure vient d'abord, puis la connexion, les campagnes, les dossiers et documents. L'éditeur et la
recherche peuvent se faire dans n'importe quel ordre. Le parcours complet les réunit et se mesure ; l'optimisation vient
en dernier.

Un ticket livre quelque chose qui se montre, avec ses tests et ses pages à jour. Si un ticket est trop gros pour une
seule demande de fusion, il se coupe entre le serveur et l'écran.

### Les tickets

#### T1 — Mesurer une page automatiquement — fait

- **Résultat** : une commande ouvre une page et note requêtes, octets et éléments, en cinq passes.
- **Contenu** : le script Playwright et son fichier de relevé ; un contrôle en CI du budget de premier chargement
  (NFR-ECO-01).
- **Terminé quand** : le relevé de l'App et de la Landing d'aujourd'hui est refait en cinq passes, avec son commit. Le
  contrôle échoue sur la Landing, trop lourde : ce dépassement connu est noté et suivi jusqu'à T8.

#### T2 — Se connecter et se déconnecter

- **Résultat** : une personne qui a un compte entre dans l'app et en sort.
- **Scénarios** : [US-10-02](../docs/features/comptes/acceptation.md), sauf l'arrivée par un lien d'espace.
- **Contenu** : [l'écran de connexion](../docs/features/comptes/ecrans.md#connexion) et le cadre commun des écrans. Le
  serveur existe déjà. La déconnexion est dans [le profil](../docs/features/comptes/ecrans.md#profil) (R-ACC-16), réduit
  ici à cette action.
- **Pendant la tranche** : ni l'accueil ni le tableau de bord n'existent encore. Se connecter mène à une page vide, avec
  l'accès au profil ; T3 y met le tableau de bord. Se déconnecter ramène à l'écran de connexion. Google, l'inscription et
  « Mot de passe oublié ? » ne sont pas affichés, même après un refus, et le nom d'affichage n'est pas demandé.
- **Terminé quand** : la connexion, son refus et la déconnexion sont testés dans un navigateur, et tout se fait au
  clavier (NFR-ACC-01).

#### T3 — Créer et ouvrir une campagne

- **Résultat** : le tableau de bord liste mes espaces, et j'en crée un.
- **Scénarios** : [US-02-00 et US-02-01](../docs/features/espaces/acceptation.md), hors mode local ; US-02-03 pour la
  limite de trois espaces. Ce qu'ils disent des dossiers se joue en T4 ; l'archivage attend.
- **Contenu** : la feature espaces, le port `ISpaceAccess`, la réponse `404`, l'effacement avec le compte ; les écrans
  [Tableau de bord](../docs/features/espaces/ecrans.md#tableau-de-bord) et
  [Création](../docs/features/espaces/ecrans.md#création-dun-espace). L'espace créé s'ouvre sur une
  [vue campagne](../docs/features/espaces/ecrans.md#vue-campagne) réduite à son nom et au retour ; T4 y ajoute les dossiers.
- **Pendant la tranche** : l'espace personnel existe sur le serveur, mais sa carte n'est pas affichée. À la limite, le
  message la donne sans proposer d'archiver, de supprimer ni de voir l'offre Pro : rien de cela n'existe encore. Le
  serveur répond `409`, comme pour [les quotas de fichiers](../docs/features/fichiers.md#quotas).
- **Générateur** : son accès `owner` ne convient pas, car le droit vient de l'espace (ADR 1004). À regarder au début :
  partir de `owner` et remplacer le filtre, ou écrire la feature à la main.
- **Terminé quand** : une autre personne reçoit pour ma campagne la même réponse que pour un espace qui n'existe pas, et
  deux créations simultanées ne dépassent pas la limite.

#### T4 — Ranger des documents

- **Résultat** : une campagne naît avec ses dossiers, et j'y crée un document avec un simple titre.
- **Scénarios** : [US-04-01](../docs/features/bibliotheque/acceptation.md), pour créer et lire ; les dossiers de départ de
  US-02-00 et US-02-01.
- **Contenu** : la feature bibliothèque, avec dossiers de départ et documents sans type. Les dossiers et leurs documents se
  lisent dans la [vue campagne](../docs/features/espaces/ecrans.md#vue-campagne) ; l'écran de navigation par dossiers, qui
  sert à les organiser, attend. Le passage de rattrapage crée les dossiers des campagnes faites en T3. Un petit formulaire demande le titre
  (R-LIB-44). Le document s'ouvre en lecture : l'éditeur arrive en T5. Les dossiers n'ont pas encore de type par défaut.
- **Terminé quand** : les accès directs par identifiant
  [prévus](../docs/architecture/acces-aux-espaces.md#les-cas-daccès-direct-par-identifiant) sont testés pour un
  non-membre, et le test d'architecture sur `ISpaceAccess` a été vu échouer.

#### T5 — Écrire dans un document

- **Résultat** : j'écris dans un document, et l'écran me dit que c'est enregistré.
- **Scénarios** : US-04-01, pour modifier, coupure réseau comprise ; R-LIB-11 à R-LIB-13 pour la sûreté du contenu,
  R-LIB-45 pour la taille, R-LIB-47 pour l'ordre des blocs.
- **Contenu** : [l'éditeur de document](../docs/features/bibliotheque/ecrans.md#éditeur-de-document), avec paragraphe, titre,
  liste, gras et italique.
- **Pendant la tranche** : un document a un seul bloc de texte. La forme JSON des nœuds suit l'éditeur choisi.
- **Décidé** : l'enregistrement (R-LIB-49), le conflit entre deux onglets (R-LIB-48), l'onglet fermé hors ligne
  (R-LIB-50), et la déconnexion avec une saisie non envoyée (R-ACC-18).
- **À vérifier** : 1 Mio avec un vrai long scénario.
- **Terminé quand** : un contenu inconnu est refusé par le serveur, aucun script ne peut s'exécuter, et deux onglets qui
  modifient le même document ne s'écrasent pas en silence.

#### T6 — Retrouver un document

- **Résultat** : je tape une partie du titre, et le document apparaît.
- **Scénarios** : [US-14-01](../docs/features/recherche/acceptation.md), pour le MJ.
- **Contenu** : la feature recherche et [son écran](../docs/features/recherche/ecrans.md#recherche-en-préparation), sans filtre
  par type. La feature n'a pas de données à elle, mais le test d'isolation lui demande un port de lecture à son nom, dont
  l'adaptateur passe par library ([domaine](../docs/features/recherche/domaine.md)).
- **Terminé quand** : « foret » trouve « Forêt », et un document d'un autre espace n'apparaît jamais.

#### T7 — Jouer le parcours entier, et le mesurer

- **Résultat** : un test de bout en bout joue toute la tranche, et un premier relevé est enregistré.
- **Contenu** : le jeu de données fictif, le test, cinq passes par profil (ordinateur ; matériel lent et réseau à
  512 kbit/s).
- **Terminé quand** : le relevé « UF1, avant optimisation » est dans
  [les mesures](../docs/reference/dossier-projet/ecoconception/mesures.md#relevés-suivants), avec son commit. **Rien n'est
  optimisé avant.**

#### T8 — Optimiser, et mesurer de nouveau

- **Résultat** : les pratiques applicables à la tranche sont en place, et leur effet est connu, même s'il est faible.
- **Contenu** : P1, compresser ; P4, un budget par écran ; P5, un essai sur un ordinateur ancien. P2 et P3 viennent au
  sprint 2, P6 au sprint 3.
- **Terminé quand** : chaque pratique a un test vu échouer une fois, et le relevé « après » est comparé au premier, dans
  les mêmes conditions. Les blocages rencontrés sont notés.

### Hors de la tranche

| Laissé pour plus tard | Conséquence pendant la tranche |
|---|---|
| Inscription à l'écran, Google, mot de passe oublié, nom affiché | Le compte d'essai se crée par l'API |
| Mode local et migration | L'app demande de se connecter |
| Invitations, partage, sessions, temps réel | Le MJ est seul dans sa campagne |
| Espace personnel à l'écran, présentation de l'offre Pro | Seules les campagnes et les one-shots se voient |
| Images | Sprint 2 |
| Types, propriétés, tags, liens, modèles | Un document a un titre et du texte |
| Corbeille, archivage, gestion des dossiers | Rien ne se supprime à l'écran ; l'effacement du compte passe par l'API |

Une règle d'une de ces lignes reste « à coder » dans la page de sa feature.
