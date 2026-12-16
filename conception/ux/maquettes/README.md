# Maquettes

Les 25 écrans du MVP en basse fidélité. Ouvrir [le hub](hub.html) dans un navigateur pour passer d'un
écran à l'autre. Une maquette charge React et ses polices depuis Internet : il faut être en ligne.

| Écran | Fiche d'origine | Cas d'utilisation | Feature |
|---|---|---|---|
| [Vue session MJ](sv-session/vue-session-mj/vue-session-mj.dc.html) | [fiche](sv-session/vue-session-mj/vue-session-mj.md) | UC-06, 07, 08, 14 | sessions |
| [Création rapide](sv-session/panneau-creation-rapide/panneau-creation-rapide.dc.html) | [fiche](sv-session/panneau-creation-rapide/panneau-creation-rapide.md) | UC-07 | sessions |
| [Accueil](sv1-transversaux/accueil/accueil.dc.html) | [fiche](sv1-transversaux/accueil/accueil.md) | UC-01, 10 | local-mode |
| [Inscription](sv1-transversaux/inscription/inscription.dc.html) | [fiche](sv1-transversaux/inscription/inscription.md) | UC-10 | accounts |
| [Saisie du code](sv1-transversaux/saisie-code/saisie-code.dc.html) | — (dessiné en décembre) | UC-10 | accounts |
| [Connexion](sv1-transversaux/connexion/connexion.dc.html) | [fiche](sv1-transversaux/connexion/connexion.md) | UC-10 | accounts |
| [Nouveau mot de passe](sv1-transversaux/nouveau-mot-de-passe/nouveau-mot-de-passe.dc.html) | — (dessiné en décembre) | UC-10 | accounts |
| [Profil](sv1-transversaux/profil/profil.dc.html) | [fiche](sv1-transversaux/profil/profil.md) | UC-10 | accounts |
| [Suppression de compte](sv1-transversaux/suppression-compte-rgpd/suppression-compte-rgpd.dc.html) | [fiche](sv1-transversaux/suppression-compte-rgpd/suppression-compte-rgpd.md) | UC-10 | accounts |
| [Migration vers le compte](sv1-transversaux/gate-migration/gate-migration.dc.html) | [fiche](sv1-transversaux/gate-migration/gate-migration.md) | UC-10, 01 | local-mode |
| [Tableau de bord](sv2-entree-espace/tableau-de-bord/tableau-de-bord.dc.html) | [fiche](sv2-entree-espace/tableau-de-bord/tableau-de-bord.md) | UC-02 | spaces |
| [Création d'un espace](sv2-entree-espace/creation-espace/creation-espace.dc.html) | [fiche](sv2-entree-espace/creation-espace/creation-espace.md) | UC-02 | spaces |
| [Vue campagne](sv3-preparation/vue-campagne/vue-campagne.dc.html) | [fiche](sv3-preparation/vue-campagne/vue-campagne.md) | UC-02 à 06, 08, 11 | spaces |
| [Paramètres de campagne](sv3-preparation/parametres-campagne/parametres-campagne.dc.html) | [fiche](sv3-preparation/parametres-campagne/parametres-campagne.md) | UC-02, 06, 11 | spaces |
| [Membres d'un espace](sv3-preparation/membres/membres.dc.html) | — (dessiné en décembre) | UC-11 | spaces |
| [Navigation par dossiers](sv3-preparation/navigation-dossiers/navigation-dossiers.dc.html) | [fiche](sv3-preparation/navigation-dossiers/navigation-dossiers.md) | UC-05 | library |
| [Corbeille](sv3-preparation/corbeille/corbeille.dc.html) | — (dessiné en décembre) | UC-02, 04 | spaces, library |
| [Éditeur de document](sv3-preparation/editeur-document/editeur-document.dc.html) | [fiche](sv3-preparation/editeur-document/editeur-document.md) | UC-04, 07 | library |
| [Éditeur de scénario](sv3-preparation/editeur-scenario/editeur-scenario.dc.html) | [fiche](sv3-preparation/editeur-scenario/editeur-scenario.md) | UC-03 | library |
| [Espace personnel](sv4-espace-personnel/vue-espace-personnel/vue-espace-personnel.dc.html) | [fiche](sv4-espace-personnel/vue-espace-personnel/vue-espace-personnel.md) | UC-01, 04 | spaces |
| [Recherche en préparation](sv3-preparation/recherche-preparation/recherche-preparation.dc.html) | [fiche](sv3-preparation/recherche-preparation/recherche-preparation.md) | UC-14 | search |
| [Accès par lien](sv5-joueur/acces-lien-saisie-nom/acces-lien-saisie-nom.dc.html) | [fiche](sv5-joueur/acces-lien-saisie-nom/acces-lien-saisie-nom.md) | UC-09 | sessions |
| [Vue joueur](sv5-joueur/vue-joueur-base/vue-joueur-base.dc.html) | [fiche](sv5-joueur/vue-joueur-base/vue-joueur-base.md) | UC-12, 06 | sessions |
| [Recherche du joueur](sv5-joueur/recherche-joueur/recherche-joueur.dc.html) | — (dessiné en décembre) | UC-14 | search |
| [Erreur d'accès](sv5-joueur/erreur-acces/erreur-acces.dc.html) | [fiche](sv5-joueur/erreur-acces/erreur-acces.md) | UC-09 | sessions |

## Les fiches d'origine

Chaque fiche a été écrite avant sa maquette : intention, zones, actions, états. Elles sont gardées telles quelles, avec
un bandeau qui renvoie à la page actuelle ; elles ne se mettent pas à jour. Les documents qui les ont guidées sont dans
`conception/ux/origine/` :

| Document | Ce qu'il apporte |
|---|---|
| [Zonage](../origine/zonage.md) | L'inventaire des écrans, leur enchaînement et les arbitrages AR dans leur version longue |
| [Conventions](../origine/conventions.md) | La notation des fiches et le nom des régions d'écran |
| [Gabarit](../origine/gabarit-ecran.md) | La forme de chaque fiche, avec un exemple complet |
| [Raisonnement UX](../origine/raisonnement-ux.md) | Le texte complet, avant sa réduction |

## Ce que les maquettes montrent et qui a changé

La plupart datent d'avant le nouveau socle. Quand une maquette et la page `ecrans.md` de sa feature
divergent, la page fait foi. Connu à ce jour :

- **Inscription** : la réponse est la même pour une adresse déjà connue, alors que la maquette affiche
  « Cette adresse est déjà associée à un compte ».
- **Fournisseur externe** : la maquette le laisse ouvert. C'est Google au MVP, Discord ensuite.
- **Suppression de compte** : la maquette bloque tant qu'un espace a des membres. L'écran demande de régler
  ces espaces d'abord, mais le serveur ne bloque pas. Elle dit aussi que les espaces partagés survivent
  sous une identité anonyme : ils sont supprimés avec le compte.
- **Accès par lien** : la maquette montre du contenu partagé avant la saisie du nom. Rien ne s'affiche avant.
- **Nom d'affichage** : la maquette le demande dans le formulaire d'inscription. Il est demandé après le code reçu
  par e-mail.
- **Recherche** : les accents ne comptent plus, comme le montre la recherche du joueur : « foret » trouve
  « Forêt ». La maquette de préparation trouve encore « Dame Corâline » en cherchant « corâr » : ce titre ne
  contient pas ce texte, même sans accents, donc il n'apparaît pas.
- **Compteur d'espaces** : la maquette affiche « 2 / 3 » en mode local, qui n'a pas de limite.

## Modifier une maquette

`support.js` est un fichier généré, partagé par toutes : ne pas le modifier. Ne pas exporter l'outil de
design par-dessus ce dossier : ses exports décalent les noms. Vérifier chaque export par son contenu, puis
le renommer et faire pointer son script vers `../../support.js`.
