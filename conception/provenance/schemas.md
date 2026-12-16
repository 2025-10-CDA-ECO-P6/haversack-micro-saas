# Provenance : schémas

Le sens des mots de la colonne « Traitement » est dans [la provenance](../provenance.md#lire-la-table).

Le corpus contient 126 schémas : 77 repris, 28 redessinés, 17 fondus dans un schéma voisin qui garde leur
contenu propre, 4 abandonnés. Parmi les repris, « Vue d'ensemble » et « Flux fonctionnel » d'un même cas ne font souvent
qu'un schéma ([écarts](../provenance.md#écarts-constatés-à-lécriture)). Un schéma vit dans une seule page ; `conception-detaillee.md` les liste tous
avec un lien, pour le jury.

## Créés depuis l'ancien corpus

Ces schémas n'y existaient pas. Vérifié page par page le 16 décembre 2026.

| Schéma | Page | Pourquoi | État |
|---|---|---|---|
| MCD global | `docs/reference/dossier-projet/donnees.md` | Fond les quatre MCD partiels | Fait |
| Dictionnaire de données | `docs/reference/dossier-projet/donnees.md` | Tableau, une ligne par donnée | Fait |
| MLD de spaces, library, sessions (3) | `docs/features/<feature>/domaine.md` | Tirés des tables décrites en texte dans les `logical-data.md` | Fait |
| États d’une session | `docs/features/sessions/domaine.md` | Remplace la séquence 10.1 ; compté dans les redessinés | Fait |
| États d’un espace, d’une invitation, d’un accès invité, d’un membre (4) | `docs/features/spaces/domaine.md` | Aucun diagramme d’états dans le corpus | Fait |
| États d’un document : visibilité et corbeille | `docs/features/library/domaine.md` | Suit la corbeille de documents | Fait |
| Décision d’accès : membre ou invité, visible ou non, 404 ou 403 | `docs/architecture/acces-aux-espaces.md` | Règle la plus risquée du produit | Fait |
| Carte des features : ports et événements | `docs/reference/dossier-projet/dossier-d-architecture.md` | Qui appelle qui, qui réagit à quoi | Fait : les ports en tableau, les événements en schéma |
| Séquence de recherche | `docs/features/search/besoin.md` | UC-14 n’a aucune séquence | Fait |
| Modèle du stockage local (IndexedDB) | `docs/features/local-mode/domaine.md` | Décrit en texte dans l’ADR-017 | Fait |
| Flux de données et frontières de confiance | `docs/reference/dossier-projet/securite.md` | Support de l’analyse STRIDE | Fait |
| MPD | `docs/reference/dossier-projet/donnees.md` | Il se tire de la vraie base | **Reste à faire**, après les premières migrations de Haversack |

## Repris de l'ancien corpus

| Source (ligne) | Schéma | Devenir | Page |
|---|---|---|---|
| `docs/besoin/cas-d-utilisation/diagrammes.md` (39) | 1. Vue simplifiée | repris | `docs/reference/dossier-projet/cas-d-utilisation.md` |
| `docs/besoin/cas-d-utilisation/diagrammes.md` (80) | 2. Vue globale | repris | `docs/reference/dossier-projet/cas-d-utilisation.md` |
| `docs/besoin/cas-d-utilisation/diagrammes.md` (147) | 3. Vue centrée MJ | repris | `docs/reference/dossier-projet/cas-d-utilisation.md` |
| `docs/besoin/cas-d-utilisation/diagrammes.md` (201) | 4. Vue centrée joueur | repris | `docs/reference/dossier-projet/cas-d-utilisation.md` |
| `docs/besoin/cas-d-utilisation/diagrammes.md` (233) | 5. Parcours campagne vs one-shot | repris | `docs/reference/dossier-projet/cas-d-utilisation.md` |
| `docs/besoin/stories/README.md` (55) | Dépendances entre use cases | repris | `docs/reference/dossier-projet/cas-d-utilisation.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-01-mode-local-sans-compte.md` (23) | Carte d'expérience | repris | `docs/features/local-mode/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-01-mode-local-sans-compte.md` (55) | Flux fonctionnel | repris | `docs/features/local-mode/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-02-creer-espace-jeu.md` (25) | Carte d'expérience | repris | `docs/features/spaces/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-02-creer-espace-jeu.md` (47) | Flux fonctionnel | repris | `docs/features/spaces/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-03-structurer-scenario.md` (23) | Carte d'expérience | repris | `docs/features/library/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-03-structurer-scenario.md` (57) | Flux fonctionnel | repris | `docs/features/library/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-04-gerer-documents-espace.md` (24) | Carte d'expérience | repris | `docs/features/library/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-04-gerer-documents-espace.md` (64) | Flux fonctionnel | repris | `docs/features/library/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-05-organiser-contenu-dossiers.md` (21) | Carte d'expérience | repris | `docs/features/library/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-05-organiser-contenu-dossiers.md` (53) | Flux fonctionnel | repris | `docs/features/library/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-06-vue-session.md` (33) | Carte d'expérience | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-06-vue-session.md` (74) | Flux fonctionnel | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-07-creation-volee-session.md` (21) | Carte d'expérience | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-07-creation-volee-session.md` (50) | Flux fonctionnel | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-08-partager-information.md` (21) | Carte d'expérience | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-08-partager-information.md` (53) | Flux fonctionnel | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-09-acces-session-joueur.md` (21) | Carte d'expérience | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-09-acces-session-joueur.md` (54) | Flux fonctionnel | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-10-compte-cloud.md` (21) | Carte d'expérience | repris | `docs/features/accounts/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-10-compte-cloud.md` (49) | Flux fonctionnel | redessiné : inscription par code | `docs/features/accounts/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-11-gerer-membres-espace-partage.md` (20) | Carte d'expérience | repris | `docs/features/spaces/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-11-gerer-membres-espace-partage.md` (54) | Flux fonctionnel | repris | `docs/features/spaces/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-12-consulter-espace-joueur.md` (22) | Carte d'expérience | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-12-consulter-espace-joueur.md` (48) | Flux fonctionnel | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-13-scenario-reutilisable.md` (24) | Carte d'expérience | repris | `docs/features/library/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-13-scenario-reutilisable.md` (57) | Flux fonctionnel | repris | `docs/features/library/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-14-recherche.md` (21) | Carte d'expérience | repris | `docs/features/search/besoin.md` |
| `docs/besoin/parcours-utilisateur/UJ-UC-14-recherche.md` (53) | Flux fonctionnel | repris | `docs/features/search/besoin.md` |
| `docs/besoin/stories/US-UC-01-mode-local-sans-compte.md` (55) | Vue d'ensemble | repris | `docs/features/local-mode/besoin.md` |
| `docs/besoin/stories/US-UC-01-mode-local-sans-compte.md` (90) | Dépendances | repris | `docs/features/local-mode/besoin.md` |
| `docs/besoin/stories/US-UC-02-creer-espace-jeu.md` (58) | Vue d'ensemble | repris | `docs/features/spaces/besoin.md` |
| `docs/besoin/stories/US-UC-02-creer-espace-jeu.md` (96) | Dépendances | repris | `docs/features/spaces/besoin.md` |
| `docs/besoin/stories/US-UC-03-structurer-scenario.md` (58) | Vue d'ensemble | repris | `docs/features/library/besoin.md` |
| `docs/besoin/stories/US-UC-03-structurer-scenario.md` (85) | Dépendances | repris | `docs/features/library/besoin.md` |
| `docs/besoin/stories/US-UC-04-gerer-documents-espace.md` (63) | Vue d'ensemble | repris | `docs/features/library/besoin.md` |
| `docs/besoin/stories/US-UC-04-gerer-documents-espace.md` (93) | Dépendances | repris | `docs/features/library/besoin.md` |
| `docs/besoin/stories/US-UC-05-organiser-contenu-dossiers.md` (61) | Vue d'ensemble | repris | `docs/features/library/besoin.md` |
| `docs/besoin/stories/US-UC-05-organiser-contenu-dossiers.md` (101) | Dépendances | repris | `docs/features/library/besoin.md` |
| `docs/besoin/stories/US-UC-06-vue-session.md` (71) | Vue d'ensemble | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-06-vue-session.md` (113) | Dépendances | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-07-creation-volee-session.md` (57) | Vue d'ensemble | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-07-creation-volee-session.md` (97) | Dépendances | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-08-partager-information.md` (57) | Vue d'ensemble | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-08-partager-information.md` (88) | Dépendances | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-09-acces-session-joueur.md` (55) | Vue d'ensemble | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-09-acces-session-joueur.md` (95) | Dépendances | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-10-compte-cloud.md` (75) | Vue d'ensemble | redessiné : inscription par code | `docs/features/accounts/besoin.md` |
| `docs/besoin/stories/US-UC-10-compte-cloud.md` (119) | Dépendances | repris | `docs/features/accounts/besoin.md` |
| `docs/besoin/stories/US-UC-11-gerer-membres-espace-partage.md` (55) | Vue d'ensemble | repris | `docs/features/spaces/besoin.md` |
| `docs/besoin/stories/US-UC-11-gerer-membres-espace-partage.md` (85) | Dépendances | repris | `docs/features/spaces/besoin.md` |
| `docs/besoin/stories/US-UC-12-consulter-espace-joueur.md` (70) | Vue d'ensemble | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-12-consulter-espace-joueur.md` (102) | Dépendances | repris | `docs/features/sessions/besoin.md` |
| `docs/besoin/stories/US-UC-13-scenario-reutilisable.md` (54) | Vue d'ensemble | repris | `docs/features/library/besoin.md` |
| `docs/besoin/stories/US-UC-13-scenario-reutilisable.md` (88) | Dépendances | repris | `docs/features/library/besoin.md` |
| `docs/besoin/stories/US-UC-14-recherche.md` (55) | Vue d'ensemble | repris | `docs/features/search/besoin.md` |
| `docs/besoin/stories/US-UC-14-recherche.md` (88) | Dépendances | repris | `docs/features/search/besoin.md` |
| `docs/domaine/content-library/classes.md` (5) | Diagramme (classDiagram) | redessiné : sans clé étrangère entre features ni drapeau de suppression | `docs/features/library/domaine.md` |
| `docs/domaine/content-library/conceptual-data.md` (5) | Diagramme (erDiagram) | fondu : dans le MCD global | `docs/reference/dossier-projet/donnees.md` |
| `docs/domaine/space-management/classes.md` (9) | Diagramme (classDiagram) | redessiné : sans clé étrangère entre features ni drapeau de suppression | `docs/features/spaces/domaine.md` |
| `docs/domaine/space-management/conceptual-data.md` (5) | Diagramme (erDiagram) | fondu : dans le MCD global | `docs/reference/dossier-projet/donnees.md` |
| `docs/domaine/session-conduct/classes.md` (5) | Diagramme (classDiagram) | redessiné : sans clé étrangère entre features ni drapeau de suppression | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/conceptual-data.md` (5) | Diagramme (erDiagram) | fondu : dans le MCD global | `docs/reference/dossier-projet/donnees.md` |
| `docs/domaine/identity-access/conceptual-data.md` (9) | Diagramme (erDiagram) | fondu : dans le MCD global | `docs/reference/dossier-projet/donnees.md` |
| `docs/domaine/identity-access/classes.md` (5) | Diagramme (classDiagram) | abandonné : le compte est celui du template | — |
| `docs/domaine/core/classes.md` (5) | Diagramme (classDiagram) | abandonné : abstractions du template | — |
| `docs/domaine/content-library/flows.md` (5) | Flux 1 — Création des dossiers système à la création d'espace | repris | `docs/features/library/domaine.md` |
| `docs/domaine/content-library/flows.md` (29) | Flux 2 — Créer un document simple (PNJ, note…) | fondu : dans le cycle de vie du document | `docs/features/library/domaine.md` |
| `docs/domaine/content-library/flows.md` (43) | Flux 3 — Créer un scénario avec scènes | repris | `docs/features/library/domaine.md` |
| `docs/domaine/content-library/flows.md` (66) | Flux 4 — Référencer un PNJ depuis une scène | repris | `docs/features/library/domaine.md` |
| `docs/domaine/content-library/flows.md` (81) | Flux 5 — Instancier un scénario réutilisable (UC-13) | repris : hors MVP | `docs/features/library/domaine.md` |
| `docs/domaine/content-library/flows.md` (99) | Flux 6 — Partager un document avec les joueurs | redessiné : envoi en temps réel après le commit | `docs/features/library/domaine.md` |
| `docs/domaine/content-library/flows.md` (116) | Flux 7 — Création à la volée en session (UC-07) | abandonné : doublon du flux 7 de sessions | — |
| `docs/domaine/content-library/flows.md` (142) | Flux 8 — Consulter les backlinks d'un document | repris : hors MVP | `docs/features/library/domaine.md` |
| `docs/domaine/space-management/flows.md` (5) | Flux 1 — Créer un espace | redessiné : réactions après le commit | `docs/features/spaces/domaine.md` |
| `docs/domaine/space-management/flows.md` (29) | Flux 2 — Inviter un joueur (via lien) | repris | `docs/features/spaces/domaine.md` |
| `docs/domaine/space-management/flows.md` (44) | Flux 3 — Rejoindre via invitation — utilisateur connecté | redessiné : adhésion | `docs/features/spaces/domaine.md` |
| `docs/domaine/space-management/flows.md` (70) | Flux 4 — Rejoindre en tant qu'invité (sans compte) | redessiné : le lien porte une invitation, puis un accès invité est créé | `docs/features/spaces/domaine.md` |
| `docs/domaine/space-management/flows.md` (95) | Flux 5 — Gel des espaces excédentaires (downgrade PRO → FREE) | fondu : dans gel et dégel | `docs/features/spaces/besoin.md` |
| `docs/domaine/space-management/flows.md` (117) | Flux 6 — Conversion GuestAccess → SpaceMembership | redessiné : conversion après inscription par code | `docs/features/spaces/domaine.md` |
| `docs/domaine/space-management/flows.md` (138) | Flux 7 — Associer un personnage à un membre | repris | `docs/features/spaces/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (5) | Flux 1 — Initialisation de SessionViewConfig à la création d'espace | redessiné : ordre garanti après la création des dossiers | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (26) | Flux 2 — Configurer les panneaux de la vue session | repris | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (45) | Flux 3 — Démarrer une session | repris | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (64) | Flux 4 — Épingler un document en session | repris | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (79) | Flux 5 — Partager un document depuis la vue session | repris | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (101) | Flux 6 — Créer une note de session | fondu : dans création à la volée | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (124) | Flux 7 — Création à la volée en session (UC-07) | redessiné : avec le cas de la note de session | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (145) | Flux 8 — Clôturer une session | repris | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (162) | Flux 9 — Accès joueur à la session (sans compte) | redessiné : accès par jeton invité | `docs/features/sessions/domaine.md` |
| `docs/domaine/identity-access/flows.md` (5) | Flux 1 — Inscription depuis le mode local | fondu : la part migration ; l’inscription est redessinée à part | `docs/features/local-mode/domaine.md` |
| `docs/domaine/identity-access/flows.md` (33) | Flux 2 — Connexion | fondu : dans connexion et rotation | `docs/features/accounts/domaine.md` |
| `docs/domaine/identity-access/flows.md` (58) | Flux 3 — Réinitialisation du mot de passe | redessiné : mécanisme du template | `docs/features/accounts/domaine.md` |
| `docs/domaine/identity-access/flows.md` (78) | Flux 4 — Suppression de compte (RGPD) | redessiné : avertissement, e-mail, suppression immédiate, réactions des features | `docs/features/accounts/domaine.md` |
| `docs/domaine/identity-access/flows.md` (110) | Flux 5 — Changement de tier (upgrade ou résiliation) | fondu : dans gel et dégel | `docs/features/spaces/besoin.md` |
| `docs/domaine/identity-access/flows.md` (140) | Flux 6 — Conversion GuestAccess → User | abandonné : doublon du flux 6 de spaces | — |
| `docs/interface/zonage.md` (150) | 3. Modèle de navigation | repris | `docs/reference/interface.md` |
| `docs/reference/cahier-des-charges.md` (814) | Carte des contextes bornés | redessiné : carte des features au lieu des contextes | `docs/reference/dossier-projet/cahier-des-charges.md` |
| `docs/reference/cahier-des-charges.md` (919) | Carte de navigation de synthèse | repris | `docs/reference/dossier-projet/cahier-des-charges.md` |
| `docs/reference/conception-detaillee.md` (167) | 5.1 — Cascade RGPD de Space.Delete() et purge différée (chaîne canonique) | redessiné : corbeille puis purge, par ports | `docs/features/spaces/domaine.md` |
| `docs/reference/conception-detaillee.md` (230) | 5.2 — Effacement de compte : routage de cascade différencié par type d'espace (UserAnonymized) | fondu : dans la suppression de compte | `docs/features/accounts/domaine.md` |
| `docs/reference/conception-detaillee.md` (282) | 5.3 — Modèle d'autorisation composé P1 + P4 : non-divergence REST / SignalR | redessiné : port d’accès, refus en 404 | `docs/architecture/acces-aux-espaces.md` |
| `docs/reference/conception-detaillee.md` (334) | 5.4 — Frontière local ↔ cloud : migration one-shot et contrat de sérialisation | redessiné : clé d’idempotence du template | `docs/features/local-mode/domaine.md` |
| `docs/reference/conception-detaillee.md` (389) | 6.1 — Cycle de vie de l'authentification cloud (rotation, denylist, raccordement domaine) | redessiné : connexion et rotation, mécanisme du template | `docs/features/accounts/domaine.md` |
| `docs/reference/conception-detaillee.md` (431) | 6.2 — Transport temps réel et repli | repris | `docs/architecture/temps-reel.md` |
| `docs/reference/conception-detaillee.md` (485) | 7.2.1 — Register / VerifyEmail et opérations sensibles (invariant 7) | redessiné : inscription par code | `docs/features/accounts/domaine.md` |
| `docs/reference/conception-detaillee.md` (540) | 7.2.4 — Liaison OAuth et reclaim-in-place | redessiné : connexion Google | `docs/features/accounts/domaine.md` |
| `docs/reference/conception-detaillee.md` (592) | 8.1 — UC-02 : création d'espace et espace PERSONAL automatique | fondu : dans créer un espace | `docs/features/spaces/domaine.md` |
| `docs/reference/conception-detaillee.md` (635) | 8.2 — UC-11 / UC-09 : cycle d'invitation, GuestAccess, conversion en membre | redessiné : vue d’ensemble des invitations | `docs/features/spaces/domaine.md` |
| `docs/reference/conception-detaillee.md` (683) | 8.3 — UC-15 : gel et dégel au changement de tier | repris : hors MVP ; le plus complet des trois | `docs/features/spaces/besoin.md` |
| `docs/reference/conception-detaillee.md` (747) | 9.1 — UC-03 / UC-04 : cycle de vie du Document | repris | `docs/features/library/domaine.md` |
| `docs/reference/conception-detaillee.md` (785) | 9.2 — UC-04 / UC-08 : partage permanent d'un document | fondu : dans partager un document | `docs/features/library/domaine.md` |
| `docs/reference/conception-detaillee.md` (822) | 9.3 — UC-13 : réutilisabilité (template → instance) | fondu : dans instancier un scénario | `docs/features/library/domaine.md` |
| `docs/reference/conception-detaillee.md` (853) | 9.4 — UC-05 : dossiers système conditionnels au type d'espace | fondu : dans dossiers système | `docs/features/library/domaine.md` |
| `docs/reference/conception-detaillee.md` (919) | 10.1 — UC-06 : machine d'états de session | redessiné : en vrai diagramme d’états | `docs/features/sessions/domaine.md` |
| `docs/reference/conception-detaillee.md` (956) | 10.2 — UC-07 : création à la volée — routage PinDocument/AttachNote | fondu : dans création à la volée | `docs/features/sessions/domaine.md` |
| `docs/reference/conception-detaillee.md` (999) | 10.3 — UC-06 : tableau de bord configurable | fondu : dans initialiser et configurer la vue | `docs/features/sessions/domaine.md` |
| `docs/reference/dossier-architecture.md` (107) | 4. Contexte du système | redessiné : avec les conteneurs et features réels | `docs/reference/dossier-projet/dossier-d-architecture.md` |
| `docs/reference/dossier-architecture.md` (158) | 5. Conteneurs | redessiné : avec les conteneurs et features réels | `docs/reference/dossier-projet/dossier-d-architecture.md` |
| `docs/reference/dossier-architecture.md` (219) | 6. Composants | redessiné : avec les conteneurs et features réels | `docs/reference/dossier-projet/dossier-d-architecture.md` |
| `docs/reference/dossier-architecture.md` (269) | 7. Déploiement | redessiné : avec les conteneurs et features réels | `docs/reference/dossier-projet/dossier-d-architecture.md` |
