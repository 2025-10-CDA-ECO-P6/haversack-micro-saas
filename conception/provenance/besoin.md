# Provenance : besoin

Le sens des mots de la colonne « Traitement » est dans [la provenance](../provenance.md#lire-la-table).

Sections communes, routées une fois pour toutes ; les tables qui suivent ne détaillent que les exceptions.

| Type de page | Sections | Nouvelle page |
|---|---|---|
| UC | Acteurs, contexte, scénarios, exceptions, postconditions | `besoin.md` de la feature |
| UC | Données manipulées | `domaine.md` |
| UC | Règles métier | `regles.md`, fondues avec les RB |
| UC | Critères d'acceptation | `acceptation.md` |
| UC | Questions d'interview | `conception/decouverte/guide-d-entretien.md`, en annexe |
| US | Récit, notes de conception, schémas, dépendances | `besoin.md`, identifiant US conservé |
| US | Règles RB | `regles.md` de la feature qui modifie la donnée |
| US | Critères et Gherkin | `acceptation.md` |
| US | Stories repoussées | `besoin.md` § Après le MVP |
| Parcours UJ | Schémas, frictions, opportunités ; texte réduit | `besoin.md` § Parcours |
| NFR | Énoncé, raison, portée, critères | `docs/reference/exigences.md` |
| Fiche d'écran | Intention, zones, actions, états | `ecrans.md` de la feature |

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Ordre de lecture, § Ce que chaque artefact est | `conception/README.md` | réduit |
| ″ | § Ce que ce dossier ne fait pas | — | archivé |
| ″ | § Voir aussi | voir `conception/README.md` | doublon |
| `vision/README.md` | tout | `conception/vision/README.md` | déplacé |
| `vision/vision.md` | tout | `conception/vision/vision.md` | éclaté |
| ″ | § 1 Problème utilisateur, § 2.1, § 2.2, § 2.4 | `conception/vision/vision.md` | déplacé |
| ″ | § 2.3 Ce que le MVP doit démontrer | `conception/vision/vision.md` | déplacé |
| ″ | § 3 Modèle de monétisation | `conception/vision/vision.md` | fondu |
| ″ | § 4 Acteurs (MJ, Joueur, Joueur invité) | `conception/vision/vision.md` | déplacé |
| ″ | § 5 Positionnement concurrentiel | `conception/vision/vision.md` | déplacé |
| ″ | § 5bis Traces d'arbitrage (granularité, possession, one-shot, espace personnel) | `conception/vision/vision.md` | déplacé |
| ″ | § 6 Architecture documentaire — vision d'évolution | `conception/vision/vision.md` | déplacé |
| `vision/perimetre/matrice-de-priorites.md` | tout | `conception/vision/matrice-de-priorites.md` | éclaté |
| ″ | § Vue d'ensemble, Must/Should/Could/Won't, § UC-15, § Variante one-shot express, § Dépendances | `conception/vision/matrice-de-priorites.md` | déplacé |
| ″ | § Espace personnel — conteneur par défaut (et § Quota FREE) | `conception/vision/matrice-de-priorites.md` ; `docs/features/spaces/regles.md` | réduit |
| ″ | § Export d'espace | `conception/vision/matrice-de-priorites.md` ; `docs/features/local-mode/besoin.md` | réduit |
| ″ | § Instrumentation de validation du MVP | `conception/vision/matrice-de-priorites.md` ; `docs/features/local-mode/besoin.md` | réduit |
| `vision/perimetre/exclusions.md` | tout | `conception/vision/exclusions.md` | éclaté |
| ″ | § Fonctionnalités déprioritisées (sauf gel), § Vision long terme (UC-F01 à UC-F06) | `conception/vision/exclusions.md` | déplacé |
| ″ | § Gel de campagnes au downgrade de tier | `conception/vision/exclusions.md` | réduit |
| ″ | § UC-F08 Rôle GM (co-MJ) | `conception/vision/exclusions.md` | déplacé |
| `decouverte/guide-d-entretien.md` | tout | `conception/decouverte/guide-d-entretien.md` | déplacé |
| `decouverte/personas/README.md` | tout | `conception/decouverte/personas/README.md` | déplacé |
| `decouverte/personas/persona-01-thomas.md` | tout | `conception/decouverte/personas/persona-01-thomas.md` | déplacé |
| `decouverte/personas/persona-02-emilie.md` | tout | `conception/decouverte/personas/persona-02-emilie.md` | déplacé |
| `decouverte/personas/persona-03-lucas.md` | tout | `conception/decouverte/personas/persona-03-lucas.md` | déplacé |
| `decouverte/personas/persona-04-nadia.md` | tout | `conception/decouverte/personas/persona-04-nadia.md` | déplacé |
| `decouverte/personas/persona-05-antoine.md` | tout | `conception/decouverte/personas/persona-05-antoine.md` | déplacé |
| `decouverte/personas/persona-06-remi.md` | tout | `conception/decouverte/personas/persona-06-remi.md` | déplacé |
| `decouverte/personas/persona-07-sonia.md` | tout | `conception/decouverte/personas/persona-07-sonia.md` | déplacé |
| `parcours-utilisateur/README.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Comment lire un user journey | `conception/parcours/README.md` | fondu |
| ″ | § Personas de référence | voir `conception/decouverte/personas/README.md` | doublon |
| ″ | § Tableau de correspondance | voir `docs/reference/dossier-projet/cas-d-utilisation.md` | doublon |
| ″ | § Synthèse des points de friction, § Synthèse des opportunités UX majeures | `conception/ux/` | déplacé |
| ″ | § Liens | — | supprimé |
| `parcours-utilisateur/UJ-UC-01-mode-local-sans-compte.md` | tout | `docs/features/local-mode/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-02-creer-espace-jeu.md` | tout | `docs/features/spaces/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-03-structurer-scenario.md` | tout | `docs/features/library/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-04-gerer-documents-espace.md` | tout | `docs/features/library/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-05-organiser-contenu-dossiers.md` | tout | `docs/features/library/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-06-vue-session.md` | tout | `docs/features/sessions/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-07-creation-volee-session.md` | tout | `docs/features/sessions/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-08-partager-information.md` | tout | `docs/features/sessions/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-09-acces-session-joueur.md` | tout | `docs/features/sessions/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-10-compte-cloud.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Périmètre à § Opportunités UX | `docs/features/accounts/besoin.md` | fondu |
| ″ | § Après la migration — Continuité vers le partage | `conception/parcours/README.md` | fondu |
| `parcours-utilisateur/UJ-UC-11-gerer-membres-espace-partage.md` | tout | `docs/features/spaces/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-12-consulter-espace-joueur.md` | tout | `docs/features/sessions/besoin.md` | fondu |
| `parcours-utilisateur/UJ-UC-13-scenario-reutilisable.md` | tout | `docs/features/library/besoin.md` § Après le MVP | fondu |
| `parcours-utilisateur/UJ-UC-14-recherche.md` | tout | `docs/features/search/besoin.md` | fondu |
| `parcours-utilisateur/bout-en-bout/README.md` | tout | `conception/parcours/README.md` | fondu |
| `parcours-utilisateur/bout-en-bout/parcours-01-thomas.md` | tout | `conception/parcours/parcours-01-thomas.md` | déplacé |
| `parcours-utilisateur/bout-en-bout/parcours-02-emilie.md` | tout | `conception/parcours/parcours-02-emilie.md` | déplacé |
| `parcours-utilisateur/bout-en-bout/parcours-03-lucas.md` | tout | `conception/parcours/parcours-03-lucas.md` | déplacé |
| `parcours-utilisateur/bout-en-bout/parcours-04-nadia.md` | tout | `conception/parcours/parcours-04-nadia.md` | déplacé |
| `parcours-utilisateur/bout-en-bout/parcours-05-antoine.md` | tout | `conception/parcours/parcours-05-antoine.md` | déplacé |
| `parcours-utilisateur/bout-en-bout/parcours-06-remi.md` | tout | `conception/parcours/parcours-06-remi.md` | déplacé |
| `parcours-utilisateur/bout-en-bout/parcours-07-sonia.md` | tout | `conception/parcours/parcours-07-sonia.md` | déplacé |
| `cas-d-utilisation/README.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Deux piliers produit | `conception/vision/vision.md` § 2.2 | doublon |
| ″ | § Must Have, § Should Have, § Post-MVP, § Vision long terme | `docs/reference/dossier-projet/cas-d-utilisation.md` | fondu |
| `cas-d-utilisation/diagrammes.md` | tout | `docs/reference/dossier-projet/cas-d-utilisation.md` | déplacé |
| `cas-d-utilisation/UC-01-mode-local-sans-compte.md` | tout | `docs/features/local-mode/` | éclaté |
| ″ | § Modèle d'accès et de monétisation (Mode local / Compte gratuit / Compte Pro) | `conception/vision/vision.md` § 3 | fondu |
| ″ | § Espace personnel en mode local | `docs/features/local-mode/besoin.md` | fondu |
| ″ | § A4a Export | `docs/features/local-mode/besoin.md` | fondu |
| ″ | § A4b Réimport (post-MVP) | `docs/features/local-mode/besoin.md` § Après le MVP | réduit |
| ″ | § Décisions liées | — | supprimé |
| `cas-d-utilisation/UC-02-creer-espace-jeu.md` | tout | `docs/features/spaces/` | éclaté |
| ″ | § Contexte › Ontologie des types d'espace | `docs/features/spaces/domaine.md` | déplacé |
| ″ | § Scénario alternatif A1 — one-shot express | `docs/features/spaces/besoin.md` § Après le MVP | réduit |
| ″ | § Règles métier — dossiers système créés à la création, renommables, supprimables ; « Non classés » non supprimable | `docs/features/library/regles.md` | fondu |
| ″ | § Règles métier — propriétaire unique, archivage réversible, désarchivage soumis au quota (RB-02-22, RB-02-23), pas d'archivage avec session LIVE | `docs/features/spaces/regles.md` | fondu |
| `cas-d-utilisation/UC-03-structurer-scenario.md` | tout | `docs/features/library/` | déplacé |
| `cas-d-utilisation/UC-04-gerer-documents-espace.md` | tout | `docs/features/library/` | éclaté |
| ″ | § Clarification du modèle documentaire (libre, typé, blocs, tags, templates, notes, fiches) | `docs/features/library/domaine.md` | déplacé |
| ″ | § A5 Document utilisé pendant une session, § A6 Document créé à la volée | `docs/features/library/besoin.md` | réduit |
| ″ | § E2 Accès joueur non autorisé | `docs/features/library/besoin.md` | fondu |
| ″ | § Postconditions (l. 203, « Non classés » règle unique) | `docs/features/library/regles.md` | fondu |
| `cas-d-utilisation/UC-05-organiser-dossiers.md` | tout | `docs/features/library/` | éclaté |
| ″ | § Contexte › Deux niveaux de structure, › Types de document fournis par défaut | `docs/features/library/domaine.md` | déplacé |
| ″ | § Contexte › Vision long terme — Relations et règles | voir `conception/vision/exclusions.md` § UC-F06 | doublon |
| ″ | § A6 Dossiers créés à la création d'un espace | `docs/features/library/besoin.md` | fondu |
| `cas-d-utilisation/UC-06-vue-session.md` | tout | `docs/features/sessions/` | éclaté |
| ″ | § Scénario nominal — Vue joueur pendant la session LIVE | `docs/features/sessions/besoin.md` | fondu |
| ″ | § A3 Recherche d'un élément non prévu | `docs/features/search/besoin.md` | doublon |
| ″ | § A4 Partage en direct | `docs/features/sessions/besoin.md` | réduit |
| ″ | § E2 Accès non autorisé à la vue MJ | `docs/features/sessions/besoin.md` | fondu |
| ″ | § Données manipulées (Session, configuration de la vue, note de session, épinglés, documents par dossier) | `docs/features/sessions/domaine.md` | déplacé |
| ″ | § Règles métier — visibilité (MJ voit tout sauf PLAYER_PRIVATE d'autrui, joueur voit PUBLIC) | `docs/features/library/regles.md` | fondu |
| ″ | § Relations avec d'autres use cases | `docs/features/sessions/besoin.md` | fondu |
| `cas-d-utilisation/UC-07-creation-volee-session.md` | tout | `docs/features/sessions/` | déplacé |
| `cas-d-utilisation/UC-08-partager-information.md` | tout | `docs/features/sessions/` | éclaté |
| ″ | § Données manipulées › Information partagée | `docs/features/library/domaine.md` | fondu |
| ″ | § Règles métier — changement de visibilité | `docs/features/library/regles.md` | fondu |
| ″ | § Règles métier — auto-épinglage en LIVE | `docs/features/sessions/regles.md` | fondu |
| ″ | § Règles métier › Arbitrage — Granularité du partage | voir `conception/vision/vision.md` § 5bis | doublon |
| `cas-d-utilisation/UC-09-acces-session-joueur.md` | tout | `docs/features/sessions/` ; `docs/features/spaces/` | éclaté |
| ″ | § Acteurs, § Objectif, § Contexte, § Déclencheur | `docs/features/sessions/besoin.md` | fondu |
| ″ | § Préconditions (et sa note sur la portée SPACE d'`Invitation` et de `GuestAccess`) | `docs/features/sessions/besoin.md` | fondu |
| ″ | § Scénario nominal A — Accès session ponctuel, § A1 Joueur déjà connecté | `docs/features/sessions/besoin.md` | fondu |
| ″ | § Scénario nominal B — Accès espace partagé permanent | `docs/features/sessions/besoin.md` | fondu |
| ″ | § A2 Compte depuis l'accès invité | `docs/features/sessions/besoin.md` | fondu |
| ″ | § A3 Lien inutilisable, § E1 Lien invalide | `docs/features/sessions/besoin.md` | fondu |
| ″ | § E2 Limite de joueurs du compte gratuit | `docs/features/sessions/besoin.md` | fondu |
| ″ | § Postconditions | `docs/features/sessions/besoin.md` | fondu |
| ″ | § Règles métier | `docs/features/spaces/regles.md` | fondu |
| ″ | § Critères d'acceptation | `docs/features/sessions/acceptation.md` | fondu |
| `cas-d-utilisation/UC-10-compte-cloud.md` | tout | `docs/features/accounts/` ; `docs/features/local-mode/` ; `docs/features/spaces/` ; `docs/features/library/` | éclaté |
| ″ | bandeau MoSCoW, § Sommaire | voir `conception/vision/matrice-de-priorites.md` | doublon |
| ″ | § Acteurs, § Objectif, § Contexte, § Besoin, § Déclencheur, § Préconditions | `docs/features/accounts/besoin.md` | fondu |
| ″ | § Nominal — Inscription depuis le mode local, étapes 1 à 4 | `docs/features/accounts.md` § Registration and email confirmation | template |
| ″ | § Nominal — Inscription depuis le mode local, étapes 5 à 7 (gate, migration) | `docs/features/accounts/besoin.md` | fondu |
| ″ | § Nominal — Inscription sans données locales | `docs/features/accounts/besoin.md` | réduit |
| ″ | § Nominal — Connexion | `docs/features/authentication.md` § Signing in | template |
| ″ | § Nominal — Connexion via un fournisseur externe | `docs/features/authentication.md` § Signing in with Google | template |
| ″ | § A1 Réinitialisation du mot de passe | `docs/features/accounts.md` § Password reset and email change | template |
| ″ | § A2 Mise à jour du profil | `docs/features/accounts/besoin.md` | réduit |
| ″ | § A3 Joueur créant un compte depuis une invitation | `docs/features/accounts/besoin.md` | fondu |
| ″ | tout | voir les lignes suivantes | éclaté |
| ″ | § A4 — récit (étapes 1, 3, 5 ; affichage des conséquences) | `docs/features/accounts/besoin.md` | fondu |
| ″ | § A4 — espaces CAMPAIGN/ONE_SHOT vivants (veto, conservation sous identité anonymisée), purge du PERSONAL, memberships anonymisés, Note MVP | `docs/features/spaces/regles.md` | fondu |
| ″ | § A4 — suppression physique des documents PLAYER_PRIVATE de l'utilisateur | `docs/features/library/regles.md` | fondu |
| ″ | § A4 — `status = DELETED`, nom remplacé par `[Compte supprimé]` | — | template |
| ″ | § E1 Email déjà utilisé, § E2 Identifiants invalides, § E3 Lien expiré | `docs/features/accounts.md` ; `docs/features/authentication.md` | template |
| ″ | § E4 Suppression bloquée | `docs/features/accounts/besoin.md` | fondu |
| ″ | § E5 Échec de la migration | `docs/features/accounts/besoin.md` | fondu |
| ″ | § Postconditions › Inscription / Connexion | `docs/features/accounts/besoin.md` | réduit |
| ″ | § Postconditions › Suppression de compte | `docs/features/accounts/besoin.md` | fondu |
| ″ | § Données manipulées › Compte utilisateur | — | template |
| ″ | § Règles métier — email unique, hash, compte suspendu, validation de l'adresse, mot de passe complémentaire | `docs/features/accounts.md` ; `docs/features/authentication.md` | template |
| ″ | § Règles métier — pas de rôle global, rôle par espace | `docs/features/spaces/regles.md` | fondu |
| ″ | § Règles métier — migration des données locales | `docs/features/local-mode/regles.md` | fondu |
| ″ | § Règles métier — RGPD, droit à l'effacement | `docs/features/spaces/regles.md` ; `docs/features/library/regles.md` | éclaté |
| ″ | § Critères d'acceptation | `docs/features/accounts/acceptation.md` | fondu |
| `cas-d-utilisation/UC-11-gerer-membres-espace-partage.md` | tout | `docs/features/spaces/` | déplacé |
| `cas-d-utilisation/UC-12-consulter-espace-joueur.md` | tout | `docs/features/sessions/` | éclaté |
| ″ | § Règles métier (renvoi vers RB-12-01 à RB-12-10) | — | supprimé |
| ″ | § Critères — fiche GM_ONLY visible, documents PUBLIC filtrés | `docs/features/sessions/acceptation.md` | fondu |
| ″ | § Critères — périmètres SESSION / SPACE | `docs/features/sessions/acceptation.md` | fondu |
| ″ | § Critères — personnage actif | `docs/features/sessions/acceptation.md` | fondu |
| ″ | § Frontière avec UC-06, § Relations | `docs/features/sessions/besoin.md` | fondu |
| ″ | § Décisions (issues des questions ouvertes) | voir US-UC-12 § Décisions | doublon |
| `cas-d-utilisation/UC-13-scenario-reutilisable.md` | tout | `docs/features/library/besoin.md` § Après le MVP | éclaté |
| ″ | § A3 Espace one-shot léger | `docs/features/library/besoin.md` | fondu |
| ″ | § Données manipulées (source, instance, entrée d'historique) | `docs/features/library/domaine.md` § Après le MVP | déplacé |
| ″ | § Décision d'architecture — Statut source vs instance | `docs/features/library/domaine.md` | réduit |
| `cas-d-utilisation/UC-14-recherche.md` | tout | `docs/features/search/` | déplacé |
| `cas-d-utilisation/UC-15-gel-espaces-downgrade-tier.md` | tout | `docs/features/spaces/besoin.md` § Après le MVP | éclaté |
| ″ | § Acteurs à § Postconditions (SOUS-SPÉCIFIÉ) | `docs/features/spaces/besoin.md` § Après le MVP | déplacé |
| ″ | § Règles métier RB-15-01 à RB-15-06 | `docs/features/spaces/besoin.md` § Après le MVP | déplacé |
| ″ | § Critères, § Questions (SOUS-SPÉCIFIÉ), § Renvois | — | supprimé |
| `stories/README.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Personas de référence | voir `conception/decouverte/personas/README.md` | doublon |
| ″ | § Correspondance UC — Epics et Journeys | voir `docs/reference/dossier-projet/cas-d-utilisation.md` § Index | doublon |
| ″ | § Vue MoSCoW globale | voir `conception/vision/matrice-de-priorites.md` | doublon |
| ″ | § Dépendances entre use cases | `docs/reference/dossier-projet/cas-d-utilisation.md` | déplacé |
| ″ | § Décisions transversales | `docs/features/<feature>/regles.md` | réduit |
| ″ | § Statut des scénarios Gherkin | — | archivé |
| ″ | § Ordre de livraison recommandé, § Documents source | — | archivé |
| `stories/US-UC-01-mode-local-sans-compte.md` | tout | `docs/features/local-mode/` | déplacé |
| ″ | § Stories repoussées (US-01-03, US-01-08) | `docs/features/local-mode/besoin.md` § Après le MVP | réduit |
| `stories/US-UC-02-creer-espace-jeu.md` | tout | `docs/features/spaces/` | éclaté |
| ″ | US-00 Espace personnel par défaut | `docs/features/spaces/besoin.md` ; `docs/features/spaces/acceptation.md` ; `docs/features/spaces/regles.md` ; `docs/features/library/regles.md` | éclaté |
| ″ | US-02-01 Créer une campagne | `docs/features/spaces/besoin.md` ; `docs/features/spaces/acceptation.md` ; `docs/features/spaces/regles.md` ; `docs/features/library/regles.md` | éclaté |
| ″ | US-02-02 One-shot express | `docs/features/spaces/besoin.md` ; `docs/features/spaces/regles.md` | éclaté |
| ″ | US-02-03 Limite d'espaces | `docs/features/spaces/besoin.md` ; `docs/features/spaces/acceptation.md` ; `docs/features/spaces/regles.md` | éclaté |
| ″ | US-02-04 One-shot depuis un scénario de bibliothèque | `docs/features/spaces/besoin.md` § Après le MVP | déplacé |
| ″ | § Questions ouvertes — CLOSES | — | supprimé |
| `stories/US-UC-03-structurer-scenario.md` | tout | `docs/features/library/` | déplacé |
| `stories/US-UC-04-gerer-documents-espace.md` | tout | `docs/features/library/` | déplacé |
| ″ | § Stories exclues (dont US-04-06 Backlinks) | `docs/features/library/besoin.md` § Après le MVP | réduit |
| `stories/US-UC-05-organiser-contenu-dossiers.md` | tout | `docs/features/library/` | déplacé |
| `stories/US-UC-06-vue-session.md` | tout | `docs/features/sessions/` | éclaté |
| ″ | US-06-01 à 06, 09, 10 | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/sessions/regles.md` | éclaté |
| ″ | US-06-07 Vue joueur pendant une session LIVE | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/sessions/regles.md` ; `docs/features/library/regles.md` | éclaté |
| ″ | § Stories exclues (US-06-08, RB-06-26 à 28) | `docs/features/sessions/besoin.md` § Après le MVP | réduit |
| `stories/US-UC-07-creation-volee-session.md` | tout | `docs/features/sessions/` | déplacé |
| `stories/US-UC-08-partager-information.md` | tout | `docs/features/sessions/` ; `docs/features/library/` | éclaté |
| ″ | US-08-01, US-08-02 | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/library/regles.md` | éclaté |
| ″ | US-08-03 | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/sessions/regles.md` | éclaté |
| `stories/US-UC-09-acces-session-joueur.md` | tout | `docs/features/sessions/` ; `docs/features/spaces/` | éclaté |
| ″ | US-09-01 Lien ponctuel sans compte | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/sessions/regles.md` ; `docs/features/spaces/regles.md` | éclaté |
| ″ | US-09-02 Lien révoqué ou expiré | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/spaces/regles.md` | éclaté |
| ″ | US-09-03 Lien permanent avec compte | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/spaces/regles.md` | éclaté |
| ″ | US-09-04 Compte depuis un accès invité | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/spaces/regles.md` | éclaté |
| `stories/US-UC-10-compte-cloud.md` | tout | `docs/features/accounts/` | éclaté |
| ″ | § Liens ADR, § Bounded contexts | — | supprimé |
| ″ | US-10-01 S'inscrire | `docs/features/accounts/besoin.md` ; `docs/features/accounts.md` ; `docs/features/local-mode/regles.md` | éclaté |
| ″ | US-10-02 Se connecter | `docs/features/accounts/besoin.md` ; `docs/features/authentication.md` | template |
| ″ | US-10-03 Fournisseur d'identité externe | `docs/features/accounts/besoin.md` ; `docs/features/authentication.md` ; `docs/features/local-mode/regles.md` | template |
| ″ | US-10-04 Réinitialiser le mot de passe | `docs/features/accounts/besoin.md` ; `docs/features/accounts.md` | template |
| ″ | US-10-05 Mettre à jour son profil | `docs/features/accounts/besoin.md` ; `docs/features/accounts/acceptation.md` ; `docs/features/accounts/regles.md` | réduit |
| ″ | US-10-06 Supprimer son compte | `docs/features/accounts/besoin.md` ; `docs/features/accounts/acceptation.md` ; `docs/features/accounts/regles.md` ; `docs/features/spaces/regles.md` ; `docs/features/library/regles.md` | éclaté |
| ″ | § Stories exclues (transfert de propriété…) | `docs/features/accounts/besoin.md` | réduit |
| `stories/US-UC-11-gerer-membres-espace-partage.md` | tout | `docs/features/spaces/` | déplacé |
| `stories/US-UC-12-consulter-espace-joueur.md` | tout | `docs/features/sessions/` | éclaté |
| ″ | § Relation avec UC-09 et UC-11 | `docs/features/sessions/besoin.md` | fondu |
| ″ | US-12-01 | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/library/regles.md` ; `docs/features/spaces/regles.md` | éclaté |
| ″ | US-12-02 | `docs/features/sessions/besoin.md` ; `docs/features/sessions/acceptation.md` ; `docs/features/sessions/regles.md` | éclaté |
| ″ | § Décisions (Q#1 à Q#5) | `docs/features/sessions/regles.md` ; `docs/features/spaces/regles.md` | fondu |
| `stories/US-UC-13-scenario-reutilisable.md` | tout | `docs/features/library/besoin.md` | réduit : un tableau « Recette à écrire » remplace les 12 scénarios |
| `stories/US-UC-14-recherche.md` | tout | `docs/features/search/` | déplacé |
| `nfr/README.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-ACC-01-utilisabilite-sans-dispositif-de-pointage.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-ACC-02-compatibilite-lecteurs-ecran.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-ACC-03-lisibilite-faible-eclairage.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-ACC-04-tailles-texte-lecture-rapide-session.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-CONF-01-separation-notes-privees-vue-joueurs.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-CONF-02-isolation-donnees-mode-local.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-CONF-03-suppression-effective-donnees-personnelles.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-CONF-04-transparence-risques-mode-local-partage.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-I18N-01-interface-en-francais.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-I18N-02-evolutivite-multilingue-sans-refonte.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-I18N-03-liberte-langue-contenu-mj.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-OFF-01-utilisation-integrale-sans-connexion.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-OFF-02-durabilite-donnees-locales.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-OFF-03-aucune-perte-silencieuse-donnees-locales.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-OFF-04-fonctionnement-partiel-perte-reseau-cloud.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-OFF-05-continuite-edition-preparation-cloud.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-PERF-01-fluidite-navigation-session.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-PERF-02-reactivite-premiere-interaction.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-PERF-03-continuite-sans-interruption-session.md` | tout | `docs/reference/exigences.md` | fondu |
| `nfr/NFR-PERF-04-resultats-recherche-immediats.md` | tout | `docs/reference/exigences.md` | fondu |
