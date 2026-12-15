# Backlog de la première tranche

**Une tranche complète, avec un compte** : un MJ se connecte, crée et ouvre une campagne, y écrit un document, le
retrouve par son titre et le modifie. Elle traverse tout : écran, API, règles, base et tests. Choix du porteur du projet,
15 décembre 2026.

Ce parcours est aussi celui que mesure la démarche d'écoconception (UF1, dans
[les mesures](../docs/reference/dossier-projet/ecoconception/mesures.md#stratégie)). On le mesure **avant** de
l'optimiser : après, la comparaison n'est plus possible.

Le reste du MVP n'est pas découpé ici : il suit [la matrice de priorités](vision/matrice-de-priorites.md). Quand le dépôt
public existera, chaque ticket deviendra une issue et cette page disparaîtra.

## L'ordre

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

## Les tickets

### T1 — Mesurer une page automatiquement

- **Résultat** : une commande ouvre une page et note requêtes, octets et éléments, en cinq passes.
- **Contenu** : le script Playwright et son fichier de relevé ; un contrôle en CI du budget de premier chargement
  (NFR-ECO-01).
- **Terminé quand** : le relevé de l'App et de la Landing d'aujourd'hui est refait en cinq passes, avec son commit. Le
  contrôle échoue sur la Landing, trop lourde : ce dépassement connu est noté et suivi jusqu'à T8.

### T2 — Se connecter et se déconnecter

- **Résultat** : une personne qui a un compte entre dans l'app et en sort.
- **Scénarios** : [US-10-02](../docs/features/accounts/acceptation.md), sauf l'arrivée par un lien d'espace.
- **Contenu** : [l'écran de connexion](../docs/features/accounts/ecrans.md#connexion) et le cadre commun des écrans. Le
  serveur existe déjà.
- **Terminé quand** : la connexion, son refus et la déconnexion sont testés dans un navigateur, et tout se fait au
  clavier (NFR-ACC-01).

### T3 — Créer et ouvrir une campagne

- **Résultat** : le tableau de bord liste mes espaces, et j'en crée un.
- **Scénarios** : [US-02-00 et US-02-01](../docs/features/spaces/acceptation.md), hors mode local ; US-02-03 pour la
  limite de trois espaces.
- **Contenu** : la feature spaces, le port `ISpaceAccess`, la réponse `404`, l'effacement avec le compte ; les écrans
  [Tableau de bord](../docs/features/spaces/ecrans.md#tableau-de-bord) et
  [Création](../docs/features/spaces/ecrans.md#création-dun-espace).
- **Terminé quand** : une autre personne reçoit pour ma campagne la même réponse que pour un espace qui n'existe pas, et
  deux créations simultanées ne dépassent pas la limite.

### T4 — Ranger des documents

- **Résultat** : une campagne naît avec ses dossiers, et j'y crée un document avec un simple titre.
- **Scénarios** : [US-04-01](../docs/features/library/acceptation.md), pour créer et lire.
- **Contenu** : la feature library, avec dossiers de départ et documents sans type ; la
  [navigation par dossiers](../docs/features/library/ecrans.md#navigation-par-dossiers).
- **Terminé quand** : les accès directs par identifiant
  [prévus](../docs/architecture/acces-aux-espaces.md#les-cas-daccès-direct-par-identifiant) sont testés pour un
  non-membre, et le test d'architecture sur `ISpaceAccess` a été vu échouer.

### T5 — Écrire dans un document

- **Résultat** : j'écris dans un document, et l'écran me dit que c'est enregistré.
- **Scénarios** : US-04-01, pour modifier ; R-LIB-11 à R-LIB-13 pour la sûreté du contenu.
- **À trancher au début** : la liste des nœuds permis et la taille maximale d'un document, ouvertes dans
  [library](../docs/features/library/domaine.md#à-décider). Proposition pour la tranche : paragraphe, titre, liste, gras
  et italique.
- **Terminé quand** : un contenu inconnu est refusé par le serveur, aucun script ne peut s'exécuter, et deux onglets qui
  modifient le même document ne s'écrasent pas en silence.

### T6 — Retrouver un document

- **Résultat** : je tape une partie du titre, et le document apparaît.
- **Scénarios** : [US-14-01](../docs/features/search/acceptation.md), pour le MJ.
- **Contenu** : la feature search et [son écran](../docs/features/search/ecrans.md#recherche-en-préparation), sans filtre
  par type.
- **Terminé quand** : « foret » trouve « Forêt », et un document d'un autre espace n'apparaît jamais.

### T7 — Jouer le parcours entier, et le mesurer

- **Résultat** : un test de bout en bout joue toute la tranche, et un premier relevé est enregistré.
- **Contenu** : le jeu de données fictif, le test, cinq passes par profil (ordinateur ; matériel lent et réseau à
  512 kbit/s).
- **Terminé quand** : le relevé « UF1, avant optimisation » est dans
  [les mesures](../docs/reference/dossier-projet/ecoconception/mesures.md#relevés-suivants), avec son commit. **Rien n'est
  optimisé avant.**

### T8 — Optimiser, et mesurer de nouveau

- **Résultat** : les pratiques applicables à la tranche sont en place, et leur effet est connu, même s'il est faible.
- **Contenu** : P1, compresser ; P4, un budget par écran ; P5, un essai sur un ordinateur ancien. P2, P3 et P6 attendent
  les images et l'hébergement
  ([référentiel](../docs/reference/dossier-projet/ecoconception/referentiel.md#les-six-pratiques)).
- **Terminé quand** : chaque pratique a un test vu échouer une fois, et le relevé « après » est comparé au premier, dans
  les mêmes conditions. Les blocages rencontrés sont notés.

## Hors de la tranche

| Laissé pour plus tard | Conséquence pendant la tranche |
|---|---|
| Inscription à l'écran, Google, nom affiché | Le compte d'essai se crée par l'API |
| Mode local et migration | L'app demande de se connecter |
| Invitations, partage, sessions, temps réel | Le MJ est seul dans sa campagne |
| Types, propriétés, tags, liens, images, modèles | Un document a un titre et du texte |
| Corbeille, archivage, gestion des dossiers | Rien ne se supprime à l'écran, sauf par l'effacement du compte |

Une règle d'une de ces lignes reste « à coder » dans la page de sa feature.

## Un écart à traiter pour la certification

P2, P3 et P6 ne peuvent pas être appliquées par cette tranche. Si la certification exige que **toutes** les pratiques
retenues soient appliquées, il faudra soit coder les images et choisir un hébergement avant l'examen, soit remplacer ces
trois pratiques par d'autres qui servent la tranche. À trancher après la réponse de l'organisme, au plus tard à la fin
de T7.

## Avant de commencer T1

- Vérifier si la version 10.2.0 du template est publiée : en 10.1.0, la commande `verify` échoue à l'étape du client web.
- Lancer une fois `verify` et `coverage`, avec Docker, pour partir d'un état connu.
