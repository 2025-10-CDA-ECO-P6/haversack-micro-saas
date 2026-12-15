# Provenance de la documentation

Où est parti chaque contenu de l'ancien corpus. Source : tag `archive/corpus-2026-10-09`, commit
`c5f1e25`. Les anciens chemins n'existent plus dans ce dépôt.

## Écarts constatés à l'écriture

Les tableaux donnent le plan. Là où l'écriture s'en est écartée, cette liste fait foi.

| Sujet | Ce qui a changé |
|---|---|
| Schémas | Les flux et les parcours repris ont été adaptés aux décisions de décembre 2026. « Vue d'ensemble » et « Flux fonctionnel » d'un même UC ne font qu'un schéma |
| RB-06-23, RB-06-24, RB-08-08b, RB-08-08c, RB-12-04, RB-12-05 | Dans `sessions/regles.md` |
| RB-06-08, RB-06-09 | Dans `library/regles.md` |
| Règles RB-09 du MVP | Dans `spaces/regles.md`. Leurs scénarios sont dans sessions |
| RB-10-03 | Dans `spaces/regles.md`, qui possède les rôles |
| RB-10-10, RB-10-12, RB-10-17, RB-10-18, CR-UC10-07, 10, 18, 20, 25, 27 | Corrigés selon le template ou les décisions de décembre 2026 |
| UC-10 étapes 5 à 7 et E5, CR-UC10-01 et CR-UC10-11 pour la migration | Dans `local-mode/` ; accounts n'en garde qu'un résumé |
| `migration_batch_id` | Remplacé par la clé d'idempotence du template et un registre par espace |
| Compte supprimé et documents « non partagés » | Critère abandonné : seuls les `PLAYER_PRIVATE` sont supprimés, les autres perdent leur auteur |
| Événements du domaine | Seuls restent ceux qu'une feature écoute ou que sa page justifie |
| AR-05 | Dans `docs/reference/interface.md` |
| Noms de tables et de colonnes | En `PascalCase`, comme celles du template |
| Ports et événements entre features | Carte dans `docs/reference/dossier-projet/dossier-d-architecture.md` |
| Dossier projet | L'accueil est `README.md`, car `docs-index` écrit `index.md`. L'écoconception a une page courte, qui dit qu'aucune démarche n'est engagée |
| `tools/VerifCorpus/` | Non porté : `DocumentationCitationTests` contrôle déjà les liens, les ancres et les chemins |
| `tools/VerifCouvertureRecette/`, `tools/Tests/` | Remplacés par `AcceptanceCoverageTests` : chaque règle RB a un scénario. L'ancien outil lisait un plan de travail qui n'existe plus |
| `docs-site/` | Réécrit en anglais, sans `titres-sections.txt` : les titres viennent des pages |

## Lire la table

| Traitement | Sens |
|---|---|
| déplacé | Le contenu passe dans la nouvelle page, avec ses liens et ses termes mis à jour |
| fondu | Le contenu rejoint une page qui réunit plusieurs sources |
| réduit | Seul l'essentiel passe |
| éclaté | Le contenu se répartit entre les pages citées |
| redessiné | Le schéma est refait d'après le fonctionnement réel |
| template | Une page ou un mécanisme du template le remplace |
| doublon | Déjà dit ailleurs : rien à reprendre |
| ADR | Matière d'une décision à écrire en phase 4 |
| archivé, supprimé | Reste dans le tag seulement |

`<feature>` veut dire « la page de chaque feature concernée ». « issue » veut dire que le point ouvert
devient une issue.

## Principes de rangement

- **Besoin et acceptation par cas d'utilisation.** UC-01 : `local-mode`. UC-02, 11, 15 : `spaces`.
  UC-03, 04, 05, 13 : `library`. UC-06, 07, 08, 09, 12 : `sessions`. UC-10 : `accounts`.
  UC-14 : `search`.
- **Chaque règle dans la feature qui modifie la donnée.** Le partage d'un document (UC-08) a ses règles
  dans `library`, l'accès invité (UC-09) dans `spaces`.
- **Hors MVP** : une section de `besoin.md`, jamais une règle dans `regles.md`.
- **Ce que le template rend faux est corrigé**, pas recopié.

## Écarts avec l'arborescence validée

| Sujet | Arborescence validée | Ici | Raison |
|---|---|---|---|
| Comptes | `accounts.md` complétée | Dossier `docs/features/accounts/` en plus | La page du template reste en anglais et peut suivre ses mises à jour |
| Maquettes | À côté de chaque feature | `conception/ux/maquettes/`, sous-dossiers inchangés | Un script partagé ; tous leurs liens marchent sans réécriture, sauf un |
| UC-13 | `spaces` | `library` | Il copie des documents ; hors MVP |
| Données | Non précisé | `donnees.md` : MCD, dictionnaire, MPD ; MLD dans chaque feature | Le jury cherche ces objets ; le développeur lit le MLD de sa feature |
| Textes publics | Non précisé | `docs/reference/dossier-projet/rgpd/public/` | Brouillons, tant qu'un juriste ne les a pas validés |

## Schémas

Le corpus contient 126 schémas : 78 repris, 28 redessinés, 16 fondus dans un schéma voisin qui garde leur
contenu propre, 4 abandonnés. Un schéma vit dans une seule page ; `conception-detaillee.md` les liste tous
avec un lien, pour le jury.

### À créer

| Schéma | Page | Pourquoi |
|---|---|---|
| MCD global | `docs/reference/dossier-projet/donnees.md` | Fond les quatre MCD partiels |
| Dictionnaire de données | `docs/reference/dossier-projet/donnees.md` | Tableau, une ligne par donnée |
| MLD de spaces, library, sessions (3) | `docs/features/<feature>/domaine.md` | Tirés des tables décrites en texte dans les `logical-data.md` |
| États d’une session | `docs/features/sessions/domaine.md` | Remplace la séquence 10.1 ; compté dans les redessinés |
| États d’un espace, d’une invitation, d’un accès invité, d’un membre (4) | `docs/features/spaces/domaine.md` | Aucun diagramme d’états dans le corpus |
| États d’un document : visibilité et corbeille | `docs/features/library/domaine.md` | Suit la corbeille de documents |
| Décision d’accès : membre ou invité, visible ou non, 404 ou 403 | `docs/architecture/acces-aux-espaces.md` | Règle la plus risquée du produit |
| Carte des features : ports et événements | `docs/reference/dossier-projet/conception-detaillee.md` | Qui appelle qui, qui réagit à quoi |
| Séquence de recherche | `docs/features/search/besoin.md` | UC-14 n’a aucune séquence |
| Modèle du stockage local (IndexedDB) | `docs/features/local-mode/domaine.md` | Décrit en texte dans l’ADR-017 |
| Flux de données et frontières de confiance | `docs/reference/dossier-projet/securite.md` | Support de l’analyse STRIDE |
| MPD | `docs/reference/dossier-projet/donnees.md` | Après les premières migrations : il se tire de la vraie base |

### Existants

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
| `docs/domaine/session-conduct/flows.md` (101) | Flux 6 — Créer une note de session | repris | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (124) | Flux 7 — Création à la volée en session (UC-07) | redessiné : avec le cas de la note de session | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (145) | Flux 8 — Clôturer une session | repris | `docs/features/sessions/domaine.md` |
| `docs/domaine/session-conduct/flows.md` (162) | Flux 9 — Accès joueur à la session (sans compte) | redessiné : accès par jeton invité | `docs/features/sessions/domaine.md` |
| `docs/domaine/identity-access/flows.md` (5) | Flux 1 — Inscription depuis le mode local | fondu : la part migration ; l’inscription est redessinée à part | `docs/features/local-mode/domaine.md` |
| `docs/domaine/identity-access/flows.md` (33) | Flux 2 — Connexion | fondu : dans connexion et rotation | `docs/features/accounts/domaine.md` |
| `docs/domaine/identity-access/flows.md` (58) | Flux 3 — Réinitialisation du mot de passe | redessiné : mécanisme du template | `docs/features/accounts/domaine.md` |
| `docs/domaine/identity-access/flows.md` (78) | Flux 4 — Suppression de compte (RGPD) | redessiné : blocage, e-mail, suppression immédiate, réactions des features | `docs/features/accounts/domaine.md` |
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

## Identifiants abandonnés

Les autres identifiants UC, US, RB, CR, NFR et AR gardent leur nom. Cette liste se complète à chaque
lot, et un contrôle vérifie que chaque identifiant du corpus est soit dans la doc, soit ici.

| Identifiant | Raison |
|---|---|
| RB-01-03, RB-02-11 | Déjà retirés dans le corpus |
| RB-10-01, 02, 05, 06, 07, 08, 11, 13, 15 | Inscription, connexion, réinitialisation et mot de passe : tenus par le template |
| CR-UC10-19 | Suppression refusée si l'adresse n'est pas confirmée : un compte n'existe plus sans adresse prouvée |
| RB-10-18d | Partie de RB-10-18, qui porte désormais toute la règle |
| CR-UC01-04, CR-UC02-11 | Leur règle est retirée |
| CR-UC10-03, 19 | Contraires au template : réponse uniforme à l'inscription, compte créé après vérification de l'adresse |
| TB, EP, LOT, PO, F-xx, C-xx, B1.x et autres codes de suivi | Méthode et constats du corpus, jamais définis dans la doc |

## Fichiers et sections

### Besoin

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
| `stories/US-UC-13-scenario-reutilisable.md` | tout | `docs/features/library/besoin.md` | déplacé |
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

### Domaine

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Architecture générale (monolithe modulaire, 4 contextes + Core) | `docs/architecture/modules-and-boundaries.md` | template |
| ″ | § Bounded contexts (table) | `docs/features/index.md` ; `docs/features/<feature>.md` | doublon |
| ″ | § Règles de gouvernance du Core | `docs/architecture/modules-and-boundaries.md` § Two Common/ folders | template |
| ″ | § Sens de dépendance besoin ↔ décision — pureté du domaine | — | archivé |
| ″ | § Diagrammes | — | supprimé |
| `evenements.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § lignes `Space*`, `Member*`, `Invitation*`, `GuestAccess*`, `CharacterAssociated` | `docs/features/spaces/domaine.md` § Événements | doublon |
| ″ | § lignes `Document*`, `Folder*` | `docs/features/library/domaine.md` § Événements | doublon |
| ″ | § lignes `Session*`, `DocumentPinned`, `DocumentUnpinned` | `docs/features/sessions/domaine.md` § Événements | doublon |
| ″ | § lignes I&A (`UserRegistered`, `UserDeleted`, `UserAnonymized`, `EmailVerified`, `EmailChangeRequested`, `FederatedIdentityLinked`, `InitialPasswordSet`, `DisplayNameUpdated`, `AccountSuspended`, `AccountTierChanged`) | `docs/features/accounts.md` | template |
| `core/kernel.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Rôle | `docs/architecture/modules-and-boundaries.md` § Two Common/ folders | template |
| ″ | § Abstractions DDD (`AggregateRoot`, `Entity`, `ValueObject`, `DomainEvent`) | `docs/architecture/domain-and-results.md` § Aggregates | template |
| ″ | § IDs typés | `docs/features/<feature>/domaine.md` | réduit |
| ″ | § Value objects primitifs — `Email` | `docs/features/accounts.md` | template |
| ″ | § Value objects primitifs — `Slug` | `docs/features/spaces/domaine.md` ; `docs/features/library/domaine.md` | fondu |
| ″ | § Value objects primitifs — `Tag` | `docs/architecture/domain-and-results.md` | template |
| ″ | § Primitives de traçabilité — `AuditInfo` | `docs/architecture/persistence-model.md` | template |
| ″ | § Primitives de traçabilité — `SoftDelete` + encadré « Exception RGPD à SoftDelete » | — | supprimé |
| ″ | § Enums partagés — `Visibility` | `docs/features/library/domaine.md` | déplacé |
| ″ | § Ce qui n'est PAS dans le noyau | — | supprimé |
| ″ | § Règles de gouvernance | voir `docs/architecture/modules-and-boundaries.md` § Règles de gouvernance du Core | doublon |
| ″ | § Diagramme | — | supprimé |
| `core/classes.md` | tout | — | template |
| `identity-access/context.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Ce que ce contexte fait / ne fait PAS | `docs/features/accounts.md` ; `docs/features/authentication.md` | template |
| ″ | § Agrégats — `User` (email, emailVerified, status, méthodes Register, VerifyEmail, ChangeEmail, LinkFederatedIdentity, SetInitialPassword, Delete, Anonymize, Suspend) | `docs/features/accounts.md` ; `docs/features/authentication.md` | template |
| ″ | § Agrégats — `User.displayName`, `UpdateDisplayName` | `docs/features/accounts/domaine.md` | réduit |
| ″ | § Agrégats — `User.tier`, `ChangeTier` ; § Enums `AccountTier` | `docs/features/spaces/besoin.md` ; `conception/vision/vision.md` | réduit |
| ″ | § Enums `AccountStatus` | `docs/features/accounts.md` | template |
| ″ | § Enums — note mode local (pas de `User`, limites 50-100 Mo, conteneur PERSONAL sans `ownerId`) | `docs/features/local-mode/domaine.md` | déplacé |
| ″ | § Invariants 1, 2, 4, 5, 6, 7 | `docs/features/accounts.md` ; `docs/features/authentication.md` | template |
| ″ | § Invariant 3 (blocage de `User.Delete()` par type d'espace) | `docs/features/spaces/regles.md` | déplacé |
| ″ | § Règles métier 1, 2, 3, 6 | `docs/features/authentication.md` | template |
| ″ | § Règle métier 4 (F-08, effacement des `PLAYER_PRIVATE`) | `docs/features/library/regles.md` | fondu |
| ″ | § Règle métier 5 (contenu → espace → `ownerId`) | `docs/features/spaces/regles.md` | fondu |
| ″ | § Événements domaine | `docs/features/accounts.md` | template |
| ″ | § Intégration (publie `UserId`, usages, ne consomme rien) | `docs/features/spaces/domaine.md` ; `docs/features/library/domaine.md` § Ports consommés | réduit |
| ″ | § Note sur la conversion GuestAccess → User | `docs/features/spaces/domaine.md` § Conversion d'un invité | fondu |
| ″ | § Note sur la délégation d'identité (shadow entity) | `docs/features/accounts.md` | template |
| ″ | § Diagrammes | — | supprimé |
| `identity-access/classes.md` | tout | — | template |
| `identity-access/conceptual-data.md` | tout | `docs/reference/dossier-projet/donnees.md` | fondu |
| `identity-access/logical-data.md` | § Table `users`, § Table du référentiel d'identité, § Cohérence | — | template |
| ″ | § Note — FK inter-modules (entrantes) | — | supprimé |
| `identity-access/flows.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Flux 1 — Inscription depuis le mode local | `docs/features/local-mode/domaine.md` ; `docs/features/accounts/domaine.md` | éclaté |
| ″ | § Flux 2 — Connexion | `docs/features/accounts/domaine.md` | redessiné |
| ″ | § Flux 3 — Réinitialisation du mot de passe | `docs/features/accounts/domaine.md` | redessiné |
| ″ | § Flux 4 — Suppression de compte (RGPD) | `docs/features/accounts/domaine.md` | redessiné |
| ″ | § Flux 5 — Changement de tier | `docs/features/spaces/besoin.md` | fondu |
| ″ | § Flux 6 — Conversion GuestAccess → User | `docs/features/spaces/domaine.md` | doublon |
| `space-management/context.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § en-tête, § Ce que ce contexte fait / ne fait PAS | `docs/features/spaces.md` | réduit |
| ″ | § Agrégats — `Space` | `docs/features/spaces/domaine.md` | déplacé |
| ″ | § Agrégats — `SpaceMembership` (+ note personnage actif, rôles) | `docs/features/spaces/domaine.md` | déplacé |
| ″ | § Agrégats — `Invitation` (+ notes EXPIRED dérivé) | `docs/features/spaces/domaine.md` | déplacé |
| ″ | § Agrégats — `GuestAccess` (+ note identité de l'invité) | `docs/features/spaces/domaine.md` | déplacé |
| ″ | § Scénario réutilisable — subsumé (ADR-018) | `docs/features/library/domaine.md` § Réutilisabilité | fondu |
| ″ | § Value Objects (`InvitationToken`, `GuestAccessToken`) | `docs/features/spaces/domaine.md` | déplacé |
| ″ | § Enums | `docs/features/spaces/domaine.md` | déplacé |
| ″ | § One-shot — spécificités | `docs/features/spaces/besoin.md` | déplacé |
| ″ | § Invariants métier 1-16 | `docs/features/spaces/regles.md` | fondu |
| ″ | § Note — implémentation de l'invariant 14 | `docs/features/spaces/domaine.md` | réduit |
| ″ | § Règles métier 1-12 | `docs/features/spaces/regles.md` | fondu |
| ″ | § Événements domaine | `docs/features/spaces/domaine.md` § Événements | déplacé |
| ″ | § Intégration (reçoit / publie / utilisation) | `docs/features/spaces/domaine.md` § Ports offerts et consommés | réduit |
| ″ | § Diagrammes | — | supprimé |
| `space-management/classes.md` | tout | `docs/features/spaces/domaine.md` § Diagramme de classes | déplacé |
| `space-management/conceptual-data.md` | tout | `docs/reference/dossier-projet/donnees.md` § MCD | fondu |
| `space-management/logical-data.md` | § Table `spaces` | `docs/features/spaces/domaine.md` § Données | réduit |
| ″ | § Table `space_memberships` | `docs/features/spaces/domaine.md` § Données | réduit |
| ″ | § Table `membership_characters` | `docs/features/spaces/domaine.md` § Données | réduit |
| ″ | § Table `invitations` | `docs/features/spaces/domaine.md` § Données | réduit |
| ″ | § Table `guest_accesses` + note FK inter-modules + note pas de table `scenario_library_entries` | `docs/features/spaces/domaine.md` § Données | réduit |
| `space-management/flows.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Flux 1 — Créer un espace | `docs/features/spaces/domaine.md` § Flux | déplacé |
| ″ | § Flux 2 — Inviter un joueur (via lien) | `docs/features/spaces/domaine.md` § Flux | déplacé |
| ″ | § Flux 3 — Rejoindre via invitation, utilisateur connecté | `docs/features/spaces/domaine.md` § Flux | déplacé |
| ″ | § Flux 4 — Rejoindre en tant qu'invité | `docs/features/spaces/domaine.md` § Flux | déplacé |
| ″ | § Flux 5 — Gel des espaces excédentaires | `docs/features/spaces/besoin.md` | fondu |
| ″ | § Flux 6 — Conversion GuestAccess → SpaceMembership | `docs/features/spaces/domaine.md` § Flux | déplacé |
| ″ | § Flux 7 — Associer un personnage à un membre | `docs/features/spaces/domaine.md` § Flux | déplacé |
| `content-library/context.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § en-tête, § Ce que ce contexte fait / ne fait PAS | `docs/features/library.md` | réduit |
| ″ | § Principe fondamental — Tout est Document | `docs/features/library.md` | déplacé |
| ″ | § Agrégats — `Document` | `docs/features/library/domaine.md` | déplacé |
| ″ | § Agrégats — `DocumentBlock` (+ format de `content` tranché) | `docs/features/library/domaine.md` | déplacé |
| ″ | § Agrégats — `Folder` (+ dossiers créés à `SpaceCreated`) | `docs/features/library/domaine.md` | déplacé |
| ″ | § Agrégats — `DocumentType` (+ propriétés `live_note`, `scenario`) | `docs/features/library/domaine.md` | déplacé |
| ″ | § Value Objects — `DocumentLink` | `docs/features/library/domaine.md` | déplacé |
| ″ | § Cas d'usage illustrés (4 scénarios) | `docs/features/library/besoin.md` | déplacé |
| ″ | § Invariants métier 1-11 | `docs/features/library/regles.md` | fondu |
| ″ | § Règles métier 1-12 | `docs/features/library/regles.md` | fondu |
| ″ | § Événements domaine | `docs/features/library/domaine.md` § Événements | déplacé |
| ″ | § Intégration (reçoit / publie / utilisation) | `docs/features/library/domaine.md` § Ports offerts et consommés | réduit |
| ″ | § Note sur la bibliothèque personnelle (UC-13) | `docs/features/library/domaine.md` § Réutilisabilité | fondu |
| ″ | § Diagrammes | — | supprimé |
| `content-library/classes.md` | tout | `docs/features/library/domaine.md` § Diagramme de classes | déplacé |
| `content-library/conceptual-data.md` | tout | `docs/reference/dossier-projet/donnees.md` § MCD | fondu |
| `content-library/logical-data.md` | § Tables `folders`, `document_types`, `documents`, `document_blocks`, `document_links`, `document_tags` | `docs/features/library/domaine.md` § Données | réduit |
| ″ | § Note — FK inter-modules | — | supprimé |
| `content-library/flows.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Flux 1 — Dossiers système à la création d'espace | `docs/features/library/domaine.md` § Flux | déplacé |
| ″ | § Flux 2 — Créer un document simple | `docs/features/library/domaine.md` § Flux | déplacé |
| ″ | § Flux 3 — Créer un scénario avec scènes | `docs/features/library/domaine.md` § Flux | déplacé |
| ″ | § Flux 4 — Référencer un PNJ depuis une scène | `docs/features/library/domaine.md` § Flux | déplacé |
| ″ | § Flux 5 — Instancier un scénario réutilisable (UC-13) | `docs/features/library/domaine.md` § Flux | déplacé |
| ″ | § Flux 6 — Partager un document avec les joueurs | `docs/features/library/domaine.md` § Flux | déplacé |
| ″ | § Flux 7 — Création à la volée en session (UC-07) | `docs/features/sessions/domaine.md` § Flux | doublon |
| ″ | § Flux 8 — Consulter les backlinks | `docs/features/library/domaine.md` § Flux | déplacé |
| `session-conduct/context.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § en-tête, § Ce que ce contexte fait / ne fait PAS | `docs/features/sessions.md` | réduit |
| ″ | § Machine d'états de Session | `docs/features/sessions/domaine.md` | déplacé |
| ″ | § Agrégats — `Session` | `docs/features/sessions/domaine.md` | déplacé |
| ″ | § Agrégats — `SessionViewConfig` | `docs/features/sessions/domaine.md` | déplacé |
| ″ | § Value Objects — `SessionViewFolder` | `docs/features/sessions/domaine.md` | déplacé |
| ″ | § Vue session — philosophie | `docs/features/sessions/besoin.md` | déplacé |
| ″ | § Invariants métier 1-8 | `docs/features/sessions/regles.md` | fondu |
| ″ | § Règles métier 1-7 | `docs/features/sessions/regles.md` | fondu |
| ″ | § Règle métier 8 (F-08) | `docs/features/library/regles.md` | doublon |
| ″ | § Événements domaine | `docs/features/sessions/domaine.md` § Événements | déplacé |
| ″ | § Intégration (reçoit / publie / utilisation) + convention actée `SpaceArchived` | `docs/features/sessions/domaine.md` § Ports offerts et consommés | réduit |
| ″ | § Notes de session — Documents de type LIVE_NOTE | `docs/features/sessions/domaine.md` | déplacé |
| ″ | § Diagrammes | — | supprimé |
| `session-conduct/classes.md` | tout | `docs/features/sessions/domaine.md` § Diagramme de classes | déplacé |
| `session-conduct/conceptual-data.md` | tout | `docs/reference/dossier-projet/donnees.md` § MCD | fondu |
| `session-conduct/logical-data.md` | § Tables `sessions`, `session_pinned_documents`, `session_live_notes`, `session_view_configs`, `session_view_folders` | `docs/features/sessions/domaine.md` § Données | réduit |
| ″ | § Note — FK inter-modules | — | supprimé |
| `session-conduct/flows.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Flux 1 — Initialisation de SessionViewConfig | `docs/features/sessions/domaine.md` § Flux | déplacé |
| ″ | § Flux 2 — Configurer les panneaux | `docs/features/sessions/domaine.md` § Flux | déplacé |
| ″ | § Flux 3 — Démarrer une session | `docs/features/sessions/domaine.md` § Flux | déplacé |
| ″ | § Flux 4 — Épingler un document | `docs/features/sessions/domaine.md` § Flux | déplacé |
| ″ | § Flux 5 — Partager depuis la vue session | `docs/features/sessions/domaine.md` § Flux | déplacé |
| ″ | § Flux 6 — Créer une note de session | `docs/features/sessions/domaine.md` § Flux | déplacé |
| ″ | § Flux 7 — Création à la volée (UC-07) | `docs/features/sessions/domaine.md` § Flux | déplacé |
| ″ | § Flux 8 — Clôturer une session | `docs/features/sessions/domaine.md` § Flux | déplacé |
| ″ | § Flux 9 — Accès joueur à la session (sans compte) | `docs/features/sessions/domaine.md` § Flux | déplacé |

### Interface

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Ordre d'autorité | — | archivé |
| ″ | § Contenu du dossier, § Séquence de lecture | `docs/reference/interface.md` | réduit |
| ″ | § Assets d'identité (hors périmètre) | `docs/reference/interface.md` | réduit |
| ″ | § Ce que ce dossier ne fait pas | — | supprimé |
| `zonage.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § en-tête + § 1 Préambule (périmètre, statut, discipline) | — | archivé |
| ″ | § 1 Principe directeur — fluidité de navigation | `docs/reference/interface.md` | déplacé |
| ″ | § 2 Colonne vertébrale et déterminants | `docs/reference/interface.md` § Ossature | réduit |
| ″ | § 3 Modèle de navigation (graphe mermaid) | `docs/reference/interface.md` § Navigation | déplacé |
| ″ | § 4 Inventaire des écrans | `docs/features/<feature>/ecrans.md` | éclaté |
| ″ | § 5 Couverture des cas d'utilisation | — | supprimé |
| ″ | § 6 AR-01 à AR-04, AR-07, AR-09, AR-11, AR-19 (ossature, surfaces, séparation MJ/joueur, forme cible, transition de la vue session, navigation contenu, densité) | `docs/reference/interface.md` § Arbitrages | déplacé |
| ″ | § 6 AR-05 (vocabulaire « campagne », « espace personnel ») | `docs/reference/glossaire.md` | fondu |
| ″ | § 6 AR-06, AR-12 (partage temps réel côté joueur ; partager ≠ épingler) | `docs/features/sessions/ecrans.md` | déplacé |
| ″ | § 6 AR-08 (UC-13 et espace personnel) | `docs/features/library/ecrans.md` | déplacé |
| ″ | § 6 AR-10 (périmètre UC-11/UC-12, placement du lien d'invitation) | `docs/features/spaces/ecrans.md` | déplacé |
| ″ | § 6 AR-13 (sans-compte → compte : invite contextuelle) | `docs/features/local-mode/ecrans.md` | déplacé |
| ″ | § 6 AR-14, AR-15, AR-17, AR-21, AR-22 (espace personnel, capture-first, quota FREE en surface, libellé « Pro », espaces archivés) | `docs/features/spaces/ecrans.md` | déplacé |
| ″ | § 6 AR-16, AR-20 (dossiers de l'espace personnel ; dossiers système modifiables, « Non classés ») | `docs/features/library/ecrans.md` | déplacé |
| ″ | § 6 AR-18 (configuration de la vue session) | `docs/features/sessions/ecrans.md` | déplacé |
| ″ | § 7 Châssis applicatif — indicateurs de statut de session et de partage | `docs/features/sessions/ecrans.md` | déplacé |
| ″ | § 7 Châssis mode local | `docs/features/local-mode/ecrans.md` | déplacé |
| ″ | § 7 Accessibilité transversale | `docs/reference/exigences.md` ; `docs/reference/interface.md` | fondu |
| ″ | § 7 Notification d'état de synchronisation, Règle de retour contextuel, Accès compte (profil) | `docs/reference/interface.md` § Châssis | déplacé |
| ″ | § 7 Recherche — composant de châssis omniprésent | `docs/features/search/ecrans.md` | déplacé |
| ″ | § 8 Exclusions nommées | `conception/vision/exclusions.md` | doublon |
| ″ | § 9 Trous de corpus et points d'interview | `docs/features/<feature>/ecrans.md` ; `conception/decouverte/guide-d-entretien.md` | éclaté |
| ″ | § 10 Points ouverts (arêtes du graphe, libellés) | issue | archivé |
| `conventions.md` | tout | `docs/reference/interface.md` § Conventions | éclaté |
| ″ | § Discipline et test d'autoportance | `conception/ux/gabarit-ecran.md` | déplacé |
| ″ | § Les deux registres — Règle de séparation, Registre 2 (régions d'interface) | `docs/reference/interface.md` § Conventions | déplacé |
| ″ | § Registre 1 — Termes de domaine | `docs/reference/glossaire.md` | fondu |
| ″ | § Légende de notation, familles 1-10 | `conception/ux/gabarit-ecran.md` | déplacé |
| `gabarit-ecran.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § en-tête, Discipline rappelée, Structure du gabarit (en-tête, noyau, sections conditionnelles, traçabilité) | `conception/ux/gabarit-ecran.md` | réduit |
| ″ | § Exemple — Vue session MJ | voir `docs/features/sessions/ecrans.md` | doublon |
| `raisonnement-ux.md` | tout | `conception/ux/raisonnement-ux.md` | déplacé |
| ″ | § 7 Décisions actées (1-4) | `conception/ux/raisonnement-ux.md` ; `conception/vision/matrice-de-priorites.md` | réduit |
| ″ | § 9 Alignement wireframes ↔ corpus (2026-06-25), § 8 Résolutions | — | archivé |
| `ecrans/README.md` | tout | voir les lignes suivantes | éclaté |
| `ecrans/hub.html` | tout | `conception/ux/maquettes/hub.html` | déplacé |
| `ecrans/support.js` | tout | `conception/ux/maquettes/support.js` | déplacé |
| `ecrans/sv1-transversaux/accueil/accueil.md` | tout | `docs/features/local-mode/ecrans.md` § Accueil | réduit |
| `ecrans/sv1-transversaux/accueil/accueil.dc.html` | tout | `conception/ux/maquettes/sv1-transversaux/accueil/accueil.dc.html` | déplacé |
| `ecrans/sv1-transversaux/connexion/connexion.md` | tout | `docs/features/accounts/ecrans.md` § Connexion | réduit |
| `ecrans/sv1-transversaux/connexion/connexion.dc.html` | tout | `conception/ux/maquettes/sv1-transversaux/connexion/connexion.dc.html` | déplacé |
| `ecrans/sv1-transversaux/inscription/inscription.md` | tout | `docs/features/accounts/ecrans.md` § Inscription | réduit |
| `ecrans/sv1-transversaux/inscription/inscription.dc.html` | tout | `conception/ux/maquettes/sv1-transversaux/inscription/inscription.dc.html` | déplacé |
| `ecrans/sv1-transversaux/profil/profil.md` | tout | `docs/features/accounts/ecrans.md` § Profil | réduit |
| `ecrans/sv1-transversaux/profil/profil.dc.html` | tout | `conception/ux/maquettes/sv1-transversaux/profil/profil.dc.html` | déplacé |
| `ecrans/sv1-transversaux/suppression-compte-rgpd/suppression-compte-rgpd.md` | tout | `docs/features/accounts/ecrans.md` § Suppression de compte | réduit |
| `ecrans/sv1-transversaux/suppression-compte-rgpd/suppression-compte-rgpd.dc.html` | tout | `conception/ux/maquettes/sv1-transversaux/suppression-compte-rgpd/suppression-compte-rgpd.dc.html` | déplacé |
| `ecrans/sv1-transversaux/gate-migration/gate-migration.md` | tout | `docs/features/local-mode/ecrans.md` § Gate de migration | réduit |
| `ecrans/sv1-transversaux/gate-migration/gate-migration.dc.html` | tout | `conception/ux/maquettes/sv1-transversaux/gate-migration/gate-migration.dc.html` | déplacé |
| `ecrans/sv2-entree-espace/tableau-de-bord/tableau-de-bord.md` | tout | `docs/features/spaces/ecrans.md` § Tableau de bord | réduit |
| `ecrans/sv2-entree-espace/tableau-de-bord/tableau-de-bord.dc.html` | tout | `conception/ux/maquettes/sv2-entree-espace/tableau-de-bord/tableau-de-bord.dc.html` | déplacé |
| `ecrans/sv2-entree-espace/creation-espace/creation-espace.md` | tout | `docs/features/spaces/ecrans.md` § Création d'un espace | réduit |
| `ecrans/sv2-entree-espace/creation-espace/creation-espace.dc.html` | tout | `conception/ux/maquettes/sv2-entree-espace/creation-espace/creation-espace.dc.html` | déplacé |
| `ecrans/sv3-preparation/vue-campagne/vue-campagne.md` | tout | `docs/features/spaces/ecrans.md` § Vue campagne | réduit |
| `ecrans/sv3-preparation/vue-campagne/vue-campagne.dc.html` | tout | `conception/ux/maquettes/sv3-preparation/vue-campagne/vue-campagne.dc.html` | déplacé |
| `ecrans/sv3-preparation/parametres-campagne/parametres-campagne.md` | tout | `docs/features/spaces/ecrans.md` § Paramètres de campagne | réduit |
| `ecrans/sv3-preparation/parametres-campagne/parametres-campagne.dc.html` | tout | `conception/ux/maquettes/sv3-preparation/parametres-campagne/parametres-campagne.dc.html` | déplacé |
| `ecrans/sv3-preparation/navigation-dossiers/navigation-dossiers.md` | tout | `docs/features/library/ecrans.md` § Navigation par dossiers | réduit |
| `ecrans/sv3-preparation/navigation-dossiers/navigation-dossiers.dc.html` | tout | `conception/ux/maquettes/sv3-preparation/navigation-dossiers/navigation-dossiers.dc.html` | déplacé |
| `ecrans/sv3-preparation/editeur-document/editeur-document.md` | tout | `docs/features/library/ecrans.md` § Éditeur de document | réduit |
| `ecrans/sv3-preparation/editeur-document/editeur-document.dc.html` | tout | `conception/ux/maquettes/sv3-preparation/editeur-document/editeur-document.dc.html` | déplacé |
| `ecrans/sv3-preparation/editeur-scenario/editeur-scenario.md` | tout | `docs/features/library/ecrans.md` § Éditeur de scénario | réduit |
| `ecrans/sv3-preparation/editeur-scenario/editeur-scenario.dc.html` | tout | `conception/ux/maquettes/sv3-preparation/editeur-scenario/editeur-scenario.dc.html` | déplacé |
| `ecrans/sv3-preparation/recherche-preparation/recherche-preparation.md` | tout | `docs/features/search/ecrans.md` § Recherche | réduit |
| `ecrans/sv3-preparation/recherche-preparation/recherche-preparation.dc.html` | tout | `conception/ux/maquettes/sv3-preparation/recherche-preparation/recherche-preparation.dc.html` | déplacé |
| `ecrans/sv4-espace-personnel/vue-espace-personnel/vue-espace-personnel.md` | tout | `docs/features/spaces/ecrans.md` § Espace personnel | réduit |
| `ecrans/sv4-espace-personnel/vue-espace-personnel/vue-espace-personnel.dc.html` | tout | `conception/ux/maquettes/sv4-espace-personnel/vue-espace-personnel/vue-espace-personnel.dc.html` | déplacé |
| `ecrans/sv-session/vue-session-mj/vue-session-mj.md` | tout | `docs/features/sessions/ecrans.md` § Vue session MJ | réduit |
| `ecrans/sv-session/vue-session-mj/vue-session-mj.dc.html` | tout | `conception/ux/maquettes/sv-session/vue-session-mj/vue-session-mj.dc.html` | déplacé |
| `ecrans/sv-session/panneau-creation-rapide/panneau-creation-rapide.md` | tout | `docs/features/sessions/ecrans.md` § Création rapide | réduit |
| `ecrans/sv-session/panneau-creation-rapide/panneau-creation-rapide.dc.html` | tout | `conception/ux/maquettes/sv-session/panneau-creation-rapide/panneau-creation-rapide.dc.html` | déplacé |
| `ecrans/sv5-joueur/acces-lien-saisie-nom/acces-lien-saisie-nom.md` | tout | `docs/features/sessions/ecrans.md` § Accès par lien | réduit |
| `ecrans/sv5-joueur/acces-lien-saisie-nom/acces-lien-saisie-nom.dc.html` | tout | `conception/ux/maquettes/sv5-joueur/acces-lien-saisie-nom/acces-lien-saisie-nom.dc.html` | déplacé |
| `ecrans/sv5-joueur/vue-joueur-base/vue-joueur-base.md` | tout | `docs/features/sessions/ecrans.md` § Vue joueur | réduit |
| `ecrans/sv5-joueur/vue-joueur-base/vue-joueur-base.dc.html` | tout | `conception/ux/maquettes/sv5-joueur/vue-joueur-base/vue-joueur-base.dc.html` | déplacé |
| `ecrans/sv5-joueur/erreur-acces/erreur-acces.md` | tout | `docs/features/sessions/ecrans.md` § Erreur d'accès | réduit |
| `ecrans/sv5-joueur/erreur-acces/erreur-acces.dc.html` | tout | `conception/ux/maquettes/sv5-joueur/erreur-acces/erreur-acces.dc.html` | déplacé |

### Décisions (ancien ADR § → page)

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Registre ADR (intro) | `docs/decisions/README.md` | template |
| ″ | § Note sur la numérotation | — | archivé |
| ″ | § Index | `docs/decisions/index.md` | template |
| ″ | § Légende des statuts | `docs/decisions/README.md` § Numbering and status | template |
| ″ | § Légende des natures | — | archivé |
| `ADR-001-execution-domaine-mode-local.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Contexte | — | archivé |
| ″ | § Décision | `docs/features/local-mode/regles.md` | fondu |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences — mode local plus pauvre, documenté dans UC-01 | `docs/features/local-mode/besoin.md` | fondu |
| ″ | § Conséquences — modèle local = projection du schéma serveur | `docs/features/local-mode/domaine.md` | doublon |
| ″ | § Conséquences — gate anti-appropriation, format de sérialisation | voir ADR-016 § 1 et § 4 | doublon |
| ″ | § Conséquences — sync lot/delta à décider, analytics limitées | voir ADR-017 § 2 ; analytics : ADR-006 § Compléments | doublon |
| ″ | § Compléments 2026-06-09 — ordre de build C#-first | — | archivé |
| ″ | § Compléments 2026-06-09 — invariant « validation locale ⊆ validation serveur » | `docs/features/local-mode/regles.md` | fondu |
| ″ | § Compléments 2026-06-09 — préalables bloquants (format, parcours d'échec) | voir ADR-016 | doublon |
| ″ | § Compléments 2026-06-09 — G-08 `navigator.storage.persist()` | `docs/features/local-mode/regles.md` | doublon |
| ″ | § Compléments 2026-09-03 — C#-first = autorité du contrat | `docs/features/local-mode/regles.md` | fondu |
| ″ | § Compléments 2026-09-03 — invariant requalifié, « une validation client plus stricte que le serveur est un défaut » | `docs/features/local-mode/regles.md` | fondu |
| `ADR-002-tout-est-document-gouvernance.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Contexte | — | archivé |
| ″ | § Décision — un seul `DocumentId`, alias sans type distinct | `docs/features/library/domaine.md` | fondu |
| ″ | § Décision — `DocumentProperties` validé contre `propertiesSchema` | `docs/features/library/regles.md` ; `docs/features/library/domaine.md` | fondu |
| ″ | § Décision — schémas figés seedés pour les types système | `docs/features/library/regles.md` | fondu |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences — nettoyage des diagrammes (J0) | — | archivé |
| ″ | § Conséquences — EAV gouverné | `docs/features/library/regles.md` | doublon |
| ″ | § Conséquences — recherche titre seul, `properties` non indexé | `docs/features/search/regles.md` | fondu |
| ″ | § Conséquences — schéma déclaré facilite des relations typées futures | — | archivé |
| ″ | § Compléments — changement de signature (`SpaceMembership.characterIds`, `GuestAccess.characterId`, RB-11-18) | `docs/features/spaces/domaine.md` | fondu |
| ″ | § Compléments — validation runtime « personnage = document `player_character` » | `docs/features/spaces/regles.md` | fondu |
| ″ | § Compléments — `characterId`/`guestAccessId` des `LIVE_NOTE` promus en colonnes | `docs/features/library/domaine.md` | fondu |
| ″ | § Compléments — `DocumentBlock.content` libre | `docs/features/library/domaine.md` | fondu |
| ″ | § Compléments — validation permissive pour les types custom | `docs/features/library/regles.md` | fondu |
| `ADR-003-stack-front.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Contexte | — | archivé |
| ″ | § Décision — Angular pour l'app et la landing | `docs/features/web-frontend.md` ; `docs/architecture/README.md` § The stack | template |
| ″ | § Décision — Blazor WASM et Next.js écartés | — | archivé |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences | voir § Décision et d'ADR-001 | doublon |
| ″ | § Compléments — landing SSG/prerender, pas SSR | — | archivé |
| ″ | § Compléments — budget de performance I-04 appliqué à la landing | `docs/reference/exigences.md` | fondu |
| `ADR-004-transport-temps-reel.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Contexte | — | archivé |
| ″ | § Décision — SignalR, fallbacks, module Notifications | `docs/architecture/temps-reel.md` | fondu |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences — coût, sticky sessions | `docs/architecture/temps-reel.md` ; `docs/guides/deployment.md` § Several instances | fondu |
| ″ | § Conséquences — authentification du canal invité, révocation en cours de session | `docs/architecture/temps-reel.md` ; `docs/features/spaces/regles.md` | fondu |
| ″ | § Conséquences — sessions longues à surveiller | `docs/architecture/temps-reel.md` | fondu |
| ″ | § Conséquences — module isolé dès J0 | `docs/architecture/modules-and-boundaries.md` | template |
| ″ | § Compléments — SSE forcé, fermeture en fin de LIVE, keep-alive allongé | `docs/architecture/temps-reel.md` ; `docs/reference/configuration.md` | fondu |
| ″ | § Compléments — jeton invité hors query-string, filtrage par visibilité, déconnexion sur `GuestAccessRevoked`/`Expired` | `docs/architecture/temps-reel.md` ; `docs/features/sessions/acceptation.md` | fondu |
| `ADR-005-modele-monetisation.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Contexte | `conception/vision/vision.md` | doublon |
| ″ | § Décision | `conception/vision/vision.md` ; `conception/vision/matrice-de-priorites.md` | doublon |
| ″ | § Alternatives considérées | `conception/vision/vision.md` | fondu |
| ″ | § Conséquences | — | archivé |
| ″ | § Compléments — levier Pro révisé, A-09, conversion 5a/5b | `conception/vision/vision.md` | doublon |
| `ADR-006-perimetre-mvp.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Contexte | — | archivé |
| ″ | § Décision — MVP unique, UC-10 promu Must | `conception/vision/matrice-de-priorites.md` | doublon |
| ″ | § Alternatives considérées | `conception/vision/vision.md` | fondu |
| ″ | § Conséquences — jalons J1/J2/J3 enchaînés | — | archivé |
| ″ | § Conséquences — UC-13 hors first release ; hypothèse « expérience joueur consultative » | `conception/vision/vision.md` ; `conception/vision/matrice-de-priorites.md` | fondu |
| ″ | § Compléments — instrumentation par pilier | `conception/vision/vision.md` | fondu |
| ″ | § Compléments — capture email non bloquante, analytics anonyme | `conception/vision/matrice-de-priorites.md` | fondu |
| ″ | § Compléments — CR-1 préalable bloquant | — | archivé |
| ″ | § Compléments — décision marché go/no-go | issue | archivé |
| ″ | § Compléments — UC-05 « riche » rétrogradé Should | `conception/vision/matrice-de-priorites.md` | doublon |
| `ADR-007-rgpd-autorisation-api.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Annotation 2026-09-01 (campagne → espace) | — | archivé |
| ″ | § Contexte | — | archivé |
| ″ | § Décision 1 — effacement par anonymisation, `UserId` conservé | `docs/features/accounts.md` § Deleting an account | template |
| ″ | § Décision 2 — âge minimal 16 ans, attestation à l'inscription | `docs/features/accounts/regles.md` ; `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | fondu |
| ″ | § Décision 3 — invariant d'autorisation (membre actif ou invité actif) | `docs/architecture/acces-aux-espaces.md` | doublon |
| ″ | § Alternatives — lancement restreint, 13 ans avec consentement parental | — | archivé |
| ″ | § Conséquences | voir ADR-009, 012, 013, 014, 015 | doublon |
| ″ | § Compléments — pseudonymisation, intérêt légitime | `docs/features/accounts.md` § Deleting an account | template |
| ″ | § Compléments — e-mail `deleted-{id}@haversack.invalid`, réécriture `asp_net_users` | — | template |
| ″ | § Compléments — invariant étendu au canal SignalR | `docs/architecture/temps-reel.md` | doublon |
| ″ | § Compléments — dépendance colonnes `characterId`/`guestAccessId` | `docs/features/library/domaine.md` | doublon |
| ″ | § Compléments — bloquants reclassés F-02/F-10/F-11/F-04 | voir ADR-013, ADR-015 | doublon |
| ″ | § Compléments — F-08 | `docs/features/library/regles.md` | doublon |
| `ADR-008-structure-solution.md` | tout | `docs/architecture/layers-and-projects.md` ; `docs/architecture/modules-and-boundaries.md` ; `docs/reference/project-layout.md` | template |
| ″ | § Contexte, § Alternatives | — | archivé |
| ″ | § Décision — contextes = frontières logiques, projets d'infra/présentation séparés | `docs/architecture/modules-and-boundaries.md` | template |
| ″ | § Conséquences — `structure-projets.md`, nommage du noyau partagé | `docs/reference/project-layout.md` | template |
| ″ | § Conséquences — frontière par discipline de revue | `docs/architecture/modules-and-boundaries.md` | template |
| ″ | § Conséquences — note de mapping EF Core | `docs/decisions/0001-the-domain-is-not-mapped-by-ef.md` ; `docs/architecture/persistence-model.md` | template |
| ″ | § Compléments — test d'architecture en CI | `docs/guides/testing.md` ; `tests/Architecture` | template |
| ″ | § Compléments — périmètre TypeScript dans la structure | `docs/features/web-frontend.md` § More apps and packages | template |
| ″ | § Compléments — ordre C#-first des livrables | — | archivé |
| `ADR-009-fk-campaign-owner.md` | tout | `docs/architecture/persistence-model.md` | template |
| ″ | § Annotation, § Contexte, § Décision, § Alternatives, § Conséquences | — | archivé |
| ″ | § Compléments — FK composite `membership_characters` invalide (C-13) | `docs/features/spaces/domaine.md` | fondu |
| ″ | § Compléments — annoter les MLD | — | archivé |
| `ADR-010-suppression-espace.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Annotation — `PERSONAL` non supprimable, purgé avec le compte | `docs/features/spaces/regles.md` | fondu |
| ″ | § Contexte | — | archivé |
| ″ | § Contexte — encadré « Périmètre de suppression par l'utilisateur » | `docs/features/spaces/regles.md` | doublon |
| ″ | § Décision (intro) | — | ADR |
| ″ | § 1. Soft-delete — corbeille | `docs/features/spaces/regles.md` ; `docs/features/spaces/domaine.md` | réduit |
| ″ | § 2. Purge physique à 30 jours | `docs/features/spaces/regles.md` ; `docs/features/background-jobs.md` ; `docs/reference/configuration.md` | réduit |
| ″ | § 3. Saga `SpaceDeleted` | `docs/features/spaces/domaine.md` | réduit |
| ″ | § Alternatives — hard-delete, archivage seul, soft-delete sans purge | — | archivé |
| ″ | § Conséquences — Modèle de domaine | `docs/features/spaces/domaine.md` | fondu |
| ″ | § Conséquences — Schéma et MLD | — | template |
| ″ | § Conséquences — Saga et événements | `docs/features/spaces/domaine.md` | fondu |
| ″ | § Conséquences — Interaction avec d'autres décisions | — | supprimé |
| ″ | § Conséquences — Observation d'un utilisateur | `docs/features/spaces/besoin.md` | fondu |
| ″ | § Conséquences — Notification de suppression (aucun e-mail au MVP) | `docs/features/spaces/regles.md` | fondu |
| ″ | § Points à trancher en J2 — interface de restauration | `docs/features/spaces/ecrans.md` ; issue | fondu |
| ″ | § Points à trancher en J2 — détail de la cascade, mécanisme du job | voir ADR-011 | doublon |
| `ADR-011-cascade-integrite-referentielle.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Annotations, § Sommaire | — | archivé |
| ″ | § Contexte | — | archivé |
| ″ | § 1. Saga applicative, toutes les FK en `ON DELETE RESTRICT` | `docs/features/spaces/domaine.md` | réduit |
| ″ | § 2. Règle générale de déliaison | `docs/features/library/domaine.md` | réduit |
| ″ | § 3. Cycle 1 `documents` ⇄ `guest_accesses` | — | template |
| ″ | § 3. Cycle 2 `documents` ⇄ `folders` | `docs/features/library/domaine.md` | fondu |
| ″ | § 4. `source_document_id` cross-espace | `docs/features/library/regles.md` | fondu |
| ″ | § 5. FK ajoutées ou précisées au recensement | — | archivé |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences — Domaine | `docs/features/spaces/domaine.md` | fondu |
| ″ | § Conséquences — Schéma et MLD : matrice des 38 FK | — | archivé |
| ″ | § Conséquences — invariant de visibilité du soft-delete | `docs/architecture/acces-aux-espaces.md` | réduit |
| ″ | § Saga `SpaceDeleted` — déclencheur, claim, expiration du claim | `docs/features/background-jobs.md` § Leases | template |
| ″ | § Saga `SpaceDeleted` — idempotence, transaction unique par espace | `docs/features/spaces/regles.md` | réduit |
| ″ | § Saga `SpaceDeleted` — passe 1 et passe 2 (SQL) | `docs/features/spaces/domaine.md` | réduit |
| ″ | § Saga `UserAnonymized` — ordre impératif, réécriture e-mail | `docs/features/accounts.md` § Deleting an account | template |
| ″ | § Saga `UserAnonymized` — `guest_accesses` non anonymisés sur espace vivant | `docs/features/spaces/regles.md` | fondu |
| ″ | § Saga `UserAnonymized` — étape 5 (option Art. 17), logs de corrélation | voir ADR-012 § 3 et § 5 | doublon |
| ″ | § Saga `UserAnonymized` — MJ propriétaire sur espace vivant | `docs/features/spaces/regles.md` | réduit |
| ″ | § Saga `UserAnonymized` — exception `PERSONAL` (purge immédiate) | `docs/features/spaces/regles.md` | fondu |
| ″ | § Saga `UserAnonymized` — jeu matérialisé et relocation | — | archivé |
| ″ | § Matrice de préséance des deux sagas | `docs/features/spaces/regles.md` | réduit |
| ″ | § Saga-événements | `docs/decisions/0002-events-after-commit-without-an-outbox.md` | template |
| ″ | § Contenu LIVE_NOTE et médias externalisés (B1.9) | `docs/features/files.md` ; `docs/features/library/regles.md` | réduit |
| ″ | § Interaction avec les autres ADR | — | supprimé |
| ″ | § Points à trancher — B1.4, B1.6 | voir ADR-012, ADR-013 | doublon |
| ″ | § Points à trancher — B1.9 chaîne média | `docs/features/files.md` | template |
| ″ | § Points à trancher — Art. 20 portabilité | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` ; issue | fondu |
| ″ | § Points à trancher — seuil d'expiration du claim | `docs/features/background-jobs.md` § Leases | template |
| ″ | § Compléments post-revue (vide) | — | supprimé |
| `ADR-012-rgpd-effacement-compte.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Annotation, § Périmètre de cet ADR, § Sommaire | — | archivé |
| ″ | § Contexte | — | archivé |
| ″ | § 1. Procédure d'anonymisation | `docs/features/accounts.md` § Deleting an account | template |
| ″ | § 2. Tableau des données du compte — sort à l'effacement | `docs/features/spaces/regles.md` ; `docs/features/library/regles.md` ; `docs/features/sessions/regles.md` | éclaté |
| ″ | § 3. Périmètre de l'option Art. 17 (intro) | `docs/features/library/regles.md` | fondu |
| ″ | § 3(a) Supprimables — `PLAYER_PRIVATE` et notes des personnages | `docs/features/library/regles.md` | fondu |
| ″ | § 3(b) Supprimables — document non partagé (C1/C2/C3, clause `GM_ONLY`) | `docs/features/library/regles.md` | fondu |
| ″ | § 3(c) Conservés sous intérêt légitime | `docs/features/library/regles.md` ; `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | éclaté |
| ″ | § 4. Règle F-08 — anti-résidu `PLAYER_PRIVATE` | `docs/features/library/regles.md` ; `docs/features/library/acceptation.md` | fondu |
| ″ | § 5. Logs de corrélation UUID↔e-mail | `docs/features/accounts/regles.md` ; `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | réduit |
| ″ | § 5. Backups — rétention 30 jours | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` ; `docs/guides/deployment.md` | fondu |
| ″ | § 6. Délai de traitement Art. 12§3 | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | réduit |
| ″ | § 7. Matérialisation de la sélection à `deletion_requested_at` | — | archivé |
| ″ | § 8. Notification Art. 12§3 | `docs/features/accounts/regles.md` ; `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | réduit |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences — étape 5, purge `PERSONAL` | voir § 2 et § 3 | doublon |
| ″ | § Conséquences — révocation des jetons | `docs/features/accounts.md` § Deleting an account | template |
| ″ | § Conséquences — interface de demande horodatée | `docs/features/accounts.md` | template |
| ″ | § Conséquences — mentions de la politique de confidentialité | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | fondu |
| ″ | § Conséquences — invités non traités, UC-11 | `docs/features/spaces/regles.md` | réduit |
| ″ | § Points à trancher | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` ; issue | réduit |
| ″ | § Conformité conçue, non certifiée | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | fondu |
| `ADR-013-rgpd-donnees-invites.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Annotation, § Périmètre de cet ADR | `docs/features/spaces/regles.md` | réduit |
| ″ | § Contexte | — | archivé |
| ″ | § 1. Base légale — `display_name` | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | fondu |
| ″ | § 1. Logs et métadonnées techniques — 30 jours | `docs/features/spaces/regles.md` ; `docs/reference/configuration.md` | fondu |
| ″ | § 2. Information Art. 13 au point de saisie | `docs/features/spaces/regles.md` ; `docs/features/spaces/ecrans.md` ; `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | éclaté |
| ″ | § 3. Rétention autonome — purge à 90 jours après `expires_at` | `docs/features/spaces/regles.md` ; `docs/features/background-jobs.md` ; `docs/reference/configuration.md` | fondu |
| ″ | § 4. Mineurs — attestation 16+ au formulaire invité | `docs/features/spaces/regles.md` ; `docs/features/spaces/ecrans.md` | fondu |
| ″ | § 5. Contenu créé par le MJ — posture sous-traitant, DPA | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | fondu |
| ″ | § 6. UC-11 — MJ propriétaire anonymisant son compte | `docs/features/spaces/regles.md` | réduit |
| ″ | § 7. Renvois croisés | — | supprimé |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences | `docs/features/spaces/regles.md` ; `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | doublon |
| ″ | § Points à trancher | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` ; issue | fondu |
| ″ | § Conformité conçue, non certifiée | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | fondu |
| `ADR-014-modele-autorisation-api.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Annotation — `PERSONAL` mono-membre | `docs/features/spaces/regles.md` | fondu |
| ″ | § Périmètre de cet ADR | — | archivé |
| ″ | § Contexte | — | archivé |
| ″ | § Frontière fondamentale — deux couches (appartenance / visibilité) | `docs/architecture/acces-aux-espaces.md` | fondu |
| ″ | § Frontière fondamentale — règles `CanBeReadBy` (`PUBLIC`, `GM_ONLY` + exception RB-12-01, `PLAYER_PRIVATE`) | `docs/features/library/regles.md` | fondu |
| ″ | § Frontière fondamentale — note espace `PERSONAL` | `docs/features/spaces/regles.md` | doublon |
| ″ | § 1. Modèle du principal (membre, invité, scope) | `docs/architecture/acces-aux-espaces.md` | fondu |
| ″ | § 1. Statut `CONVERTED` | `docs/features/spaces/regles.md` | fondu |
| ″ | § 2. Contexte de lecture unifié — P1 à P4 | `docs/architecture/acces-aux-espaces.md` | réduit |
| ″ | § 2. Cas restauration d'espace en corbeille | `docs/features/spaces/regles.md` | fondu |
| ″ | § 3. `IResourceAccessPolicy`, pipeline behavior MediatR | `docs/architecture/acces-aux-espaces.md` | réduit |
| ″ | § 3. Test d'archi CI (handlers scopés / non scopés) | `docs/architecture/acces-aux-espaces.md` ; `tests/Architecture` | fondu |
| ″ | § 4. Matrice ressource → règle d'appartenance | `docs/architecture/acces-aux-espaces.md` | fondu |
| ″ | § 4. Point dur — documents résolus via session | `docs/features/sessions/regles.md` | fondu |
| ″ | § 5. Droits de lecture et d'écriture des invités | `docs/features/spaces/regles.md` ; `docs/features/library/regles.md` | éclaté |
| ″ | § 5. Conversion invité → User (F-07) | `docs/features/spaces/regles.md` | doublon |
| ″ | § 6. Canal SignalR — service partagé | `docs/architecture/temps-reel.md` | fondu |
| ″ | § 7. Visibilité MJ et `PLAYER_PRIVATE` | `docs/features/library/regles.md` | doublon |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences — Critères d'acceptation, cas IDOR | `docs/features/library/acceptation.md` ; `docs/features/spaces/acceptation.md` ; `docs/features/sessions/acceptation.md` | éclaté |
| ″ | § Conséquences — Impact sur la couche Application | `docs/architecture/acces-aux-espaces.md` | fondu |
| ″ | § Conséquences — Test d'archi (B3.2) | `docs/architecture/acces-aux-espaces.md` | doublon |
| ″ | § Conséquences — Fuite d'existence par backlink | `docs/features/library/regles.md` ; `docs/features/library/acceptation.md` | fondu |
| ″ | § Conséquences — Conformité RGPD | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | fondu |
| ″ | § Points à trancher — B1.10 (403 / 404) | `docs/decisions/0004-ownership-is-in-the-query.md` ; `docs/architecture/http-api.md` | template |
| ″ | § Points à trancher — B5.1 query filters | — | template |
| ″ | § Points à trancher — B1.7, B3.2, B5.2, B8.2 | `docs/architecture/temps-reel.md` ; `docs/features/<feature>/acceptation.md` ; issue | réduit |
| ″ | § Compléments 2026-10-07 — signature `CanBeReadBy(reader, documentType)` | `docs/features/library/domaine.md` | fondu |
| `ADR-015-securite-authentification-mvp.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Périmètre, § Sommaire | — | archivé |
| ″ | § Contexte (F-02, F-06, F-10, F-11) | — | archivé |
| ″ | § 1.1 `PasswordOptions` (12 caractères, complexité désactivée) | `docs/reference/configuration.md` § | réduit |
| ″ | § 1.2 Hachage Argon2id (repli bcrypt) | — | archivé |
| ″ | § 1.3 Breach-check HaveIBeenPwned | issue | archivé |
| ″ | § 1.4 Mot de passe complémentaire sur compte fédéré (CWE-620) | `docs/features/accounts/regles.md` | réduit |
| ″ | § 2.1 Parcours e-mail/mot de passe (validation non bloquante au login) | `docs/features/accounts.md` § Registration and email confirmation | template |
| ″ | § 2.2 Fournisseurs Google et Discord, règle de confiance par fournisseur | `docs/features/authentication.md` § Signing in with Google ; `docs/reference/configuration.md` § | réduit |
| ″ | § 2.2 Dette — fournisseur à e-mail de relais (Apple Hide My Email) | issue | archivé |
| ″ | § 2.3 Liaison OAuth à un compte préexistant | `docs/features/authentication.md` § Signing in with Google | template |
| ″ | § 2.3 Résolution reclaim-in-place | `docs/features/authentication.md` ; `docs/features/accounts.md` § Registration | template |
| ″ | § 3.1 Durées (15 min ; refresh 7 jours absolus) | `docs/reference/configuration.md` § | réduit |
| ″ | § 3.2 Signature RS256/ES256, `alg: none` interdit | `docs/features/authentication.md` § Access and refresh tokens ; `docs/guides/rotating-the-signing-key.md` | template |
| ″ | § 3.3 Rotation avec détection de réutilisation | `docs/features/authentication.md` § Access and refresh tokens | template |
| ″ | § 3.4 Denylist JTI et scale-out | `docs/features/authentication.md` § Sessions | template |
| ″ | § 3.5 Purge des JTI expirés | `docs/features/background-jobs.md` § The jobs ; `docs/reference/configuration.md` § | template |
| ″ | § 3.6 Raccordement `AccountSuspended`, `UserAnonymized` | `docs/features/accounts.md` § Administration | template |
| ″ | § 4.1 Rate limiting — endpoints d'auth | `docs/reference/configuration.md` § | template |
| ″ | § 4.1 Rate limiting — `POST /auth/validate-token` (GuestAccess, F-06) | `docs/features/spaces/regles.md` ; `docs/reference/configuration.md` | fondu |
| ″ | § 4.2 Dimension hybride par IP et par compte | `docs/reference/configuration.md` § | template |
| ″ | § 4.3 Reset de mot de passe (TTL ≤ 15 min, usage unique) | `docs/reference/configuration.md` § | réduit |
| ″ | § 5. Contrat applicatif observable (`ITokenValidator`, `ITokenDenylist`, `IEmailVerificationPolicy`, `ITokenSigner`) | `docs/features/authentication.md` § The hosts that hold the signing key | template |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences — Impact sur la couche Application | — | template |
| ″ | § Conséquences — Croisement ADR-012, US-UC-10 | — | supprimé |
| ″ | § Conséquences — Dettes nommées | issue | réduit |
| ″ | § Conséquences — Résidu CWE-204 (message « adresse déjà associée ») | `docs/features/accounts.md` § Registration and email confirmation | template |
| ″ | § Conséquences — Conformité conçue, non certifiée | `docs/reference/dossier-projet/securite.md` | réduit |
| ″ | § Points à trancher | issue | réduit |
| ″ | § Croisements, § Compléments post-revue (vide) | — | supprimé |
| ″ | § Annexe — blocs 1 à 8 | — | archivé |
| `ADR-016-serialisation-locale-migration.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Annotations, § Sommaire, § Périmètre | — | archivé |
| ″ | § Contexte (dont la reformulation de F-01) | — | archivé |
| ″ | § 1.1 Enveloppe du payload | `docs/features/local-mode/domaine.md` | déplacé |
| ″ | § 1.2 Périmètre sérialisé, exclusions | `docs/features/local-mode/domaine.md` | déplacé |
| ″ | § 1.3 Champs gouvernés et champs libres | `docs/features/local-mode/regles.md` | fondu |
| ″ | § 1.4 Format comme contrat versionné stable | `docs/features/local-mode/regles.md` ; `docs/features/local-mode/domaine.md` | fondu |
| ″ | § 2.1 Assignation, non preuve | `docs/features/local-mode/regles.md` | fondu |
| ″ | § 2.2 Champs jamais honorés depuis le payload | `docs/features/local-mode/regles.md` | fondu |
| ″ | § 2.3 Revalidation par les VO du domaine | `docs/features/local-mode/regles.md` | fondu |
| ″ | § 2.4 Sanitisation HTML du contenu | `docs/features/library/regles.md` | réduit |
| ″ | § 3.1 Stratégie transactionnelle par espace | `docs/features/local-mode/regles.md` | fondu |
| ″ | § 3.2 Ordre d'import topologique | `docs/features/local-mode/domaine.md` | déplacé |
| ″ | § 3.3 Idempotence `migration_batch_id` | `docs/features/local-mode/regles.md` ; `docs/architecture/http-api.md` § Idempotency-Key | réduit |
| ″ | § 4. Gate de confirmation anti-appropriation | `docs/features/local-mode/regles.md` ; `docs/features/local-mode/ecrans.md` | fondu |
| ″ | § 4. Réalignement de RB-10-04 | — | supprimé |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences — invariant, discipline non outillée | `docs/features/local-mode/regles.md` | doublon |
| ″ | § Conséquences — maillon non vérifiable en build | `docs/features/local-mode/acceptation.md` | fondu |
| ″ | § Conséquences — dettes nommées | issue | réduit |
| ″ | § Conséquences — conformité conçue | `docs/reference/dossier-projet/securite.md` | fondu |
| ″ | § Points à trancher | `docs/features/local-mode/regles.md` ; issue | réduit |
| ″ | § Croisements | — | supprimé |
| ″ | § Compléments — § 2.4 sans objet, bibliothèque de sanitisation | `docs/features/library/domaine.md` | fondu |
| `ADR-017-modele-indexeddb-local.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Bandeaux, § Sommaire, § Périmètre | — | archivé |
| ″ | § Contexte | — | archivé |
| ″ | § 1.1 Object stores | `docs/features/local-mode/domaine.md` | déplacé |
| ″ | § 1.2 Structure aggregate-rooted | `docs/features/local-mode/domaine.md` | déplacé |
| ″ | § 1.3 Index locaux | `docs/features/local-mode/domaine.md` | déplacé |
| ″ | § 1.4 Versionnement du store | `docs/features/local-mode/regles.md` | fondu |
| ″ | § 1.5 Validations locales TypeScript | `docs/features/local-mode/regles.md` | fondu |
| ″ | § 1.6 RB-01-03 — pas de plafond en mode local | `docs/features/local-mode/regles.md` ; `docs/features/spaces/regles.md` | éclaté |
| ″ | § 2. Posture migration-only | `docs/features/local-mode/regles.md` | fondu |
| ″ | § 3.1–3.2 `persist()` et bandeau de durabilité | `docs/features/local-mode/regles.md` ; `docs/features/local-mode/ecrans.md` | éclaté |
| ″ | § 3.3 Maillon non vérifiable en build | `docs/features/local-mode/acceptation.md` | fondu |
| ″ | § 4.1 Sanitisation côté client | `docs/features/local-mode/regles.md` | réduit |
| ″ | § 4.2 CSP stricte | `docs/features/web-frontend.md` § Images and headers ; `docs/features/local-mode/regles.md` | réduit |
| ″ | § 4.3 Import JSON local (UC-01 A4) | `docs/features/local-mode/regles.md` | fondu |
| ″ | § 4.4 Pas de chiffrement au repos, bandeau de confidentialité | `docs/features/local-mode/regles.md` ; `docs/features/local-mode/ecrans.md` | fondu |
| ″ | § 4.5 Absence de jetons en mode local | `docs/features/local-mode/regles.md` | fondu |
| ″ | § Alternatives considérées | — | archivé |
| ″ | § Conséquences — couture de projection | `docs/features/local-mode/domaine.md` | fondu |
| ″ | § Conséquences — maillons non vérifiables | `docs/features/local-mode/acceptation.md` | doublon |
| ″ | § Conséquences — dettes nommées | issue | réduit |
| ″ | § Conséquences — conformité conçue | `docs/reference/dossier-projet/securite.md` | fondu |
| ″ | § Points à trancher (P6, P7) | issue | archivé |
| ″ | § Croisements | — | supprimé |
| ″ | § Compléments — § 4.1/4.2, § 1.6, § 1.1 | `docs/features/local-mode/regles.md` | fondu |
| `ADR-018-espace-personnel-generalisation-space.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Bandeaux, § Sommaire, § Périmètre | — | archivé |
| ″ | § Contexte — besoin passé sous couvert | `docs/features/spaces/besoin.md` | fondu |
| ″ | § Contexte — état du corpus | — | archivé |
| ″ | § Décision — Voie 3, `SpaceType`, espace `PERSONAL` créé avec le compte | `docs/features/spaces/domaine.md` ; `docs/reference/glossaire.md` | fondu |
| ″ | § Décision — renommage ubiquitaire | — | archivé |
| ″ | § Alternatives — Voie 1, Voie 2 | — | archivé |
| ″ | § Conséquences — invariants Content Library 1, 2, 4 | `docs/features/library/regles.md` | fondu |
| ″ | § Conséquences — règle I&A 5 « le contenu appartient à l'espace » | `docs/features/spaces/regles.md` | fondu |
| ″ | § Conséquences — `Visibility` dans Core | `docs/features/library/domaine.md` | fondu |
| ″ | § Conséquences — dossiers espace-scopés | `docs/features/library/regles.md` | fondu |
| ″ | § Conséquences — quotas de stockage | `docs/features/spaces/regles.md` ; `docs/features/files.md` § Quotas | fondu |
| ″ | § Conséquences — cascade RGPD (ADR-011) | `docs/features/spaces/regles.md` | réduit |
| ″ | § Conséquences — effacement de compte (ADR-012) | `docs/features/spaces/regles.md` | doublon |
| ″ | § Conséquences — mode local | `docs/features/local-mode/domaine.md` | fondu |
| ″ | § Conséquences — bibliothèque personnelle, UC-13, UC-F07 | `docs/features/library/besoin.md` ; `docs/features/library/domaine.md` | éclaté |
| ″ | § Recommandations MoSCoW | `conception/vision/matrice-de-priorites.md` | doublon |
| ″ | § Chaîne d'artefacts à construire ensuite | — | archivé |
| ″ | § Points à trancher — `Visibility` sur `PERSONAL`, instanciation entre propriétaires | `docs/features/library/regles.md` ; issue | fondu |
| ″ | § Points à trancher — activation en mode local, qualification Art. 17 | — | doublon |
| ″ | § Incohérences signalées | — | archivé |
| ″ | § Conformité conçue, non certifiée (dont Consolidation) | `docs/reference/dossier-projet/rgpd/conservation-et-effacement.md` | fondu |
| ″ | § Compléments — renommage engagé | — | archivé |
| ″ | § Compléments — quota FREE hors `PERSONAL`, seul « Non classés » dans `PERSONAL`, purge `PERSONAL` | `docs/features/spaces/regles.md` ; `docs/features/library/regles.md` | éclaté |
| ″ | § Compléments — capture-first décidé | `conception/vision/matrice-de-priorites.md` | doublon |
| `ADR-019-conventions-de-tenue-du-corpus.md` | (toutes sections : § Contexte, § 1 à § 12, § Alternatives, § Conséquences) | — | archivé |
| `ADR-020-le-corpus-est-reorganise-selon-l-arborescence-un-dossier-par.md` | (toutes sections) | — | archivé |
| `ADR-021-le-chantier-de-conformite-integre-le-backlog-d-alignement.md` | (toutes sections) | — | archivé |
| `ADR-022-le-chantier-de-conformite-s-execute-sous-six-conditions.md` | (toutes sections) | — | archivé |
| `ADR-023-le-chantier-conformite-corpus-s-execute-sur-une-branche-dedi.md` | (toutes sections) | — | archivé |

### Architecture

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | `docs/architecture/README.md` | template |
| `fondations.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Pourquoi DDD, § Ce que DDD n'est pas | `docs/reference/dossier-projet/dossier-d-architecture.md` § Choix et justification | réduit |
| ″ | § Entité, § Value Object, § Agrégat, § Domain Event, § Repository | `docs/architecture/domain-and-results.md` ; `docs/architecture/ports-and-adapters.md` | template |
| ″ | § Les Id typés | — | ADR |
| `stack.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Vue d'ensemble, § Backend, § Base de données, § Architecture globale (Pourquoi, Limitations) | `docs/architecture/README.md` § The stack | template |
| ″ | § Landing page (SSR/prerender), § Application web (SPA) | `docs/features/web-frontend.md` | réduit |
| ″ | § Architecture globale › Ce qu'elle permet dans le futur (PWA, Tauri, Capacitor, MAUI) | `docs/reference/dossier-projet/dossier-d-architecture.md` | réduit |
| `structure-projets.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § 1 à § 6 (principe, granularité, SharedKernel, promotion des BC, test d'architecture en CI) | `docs/architecture/layers-and-projects.md` ; `docs/architecture/modules-and-boundaries.md` ; `docs/reference/project-layout.md` ; `tests/Architecture` | template |
| ″ | § 7 › Le mode local, › Accès au store (un service par agrégat), › Projection dérivée du serveur, › Format de sérialisation unique | `docs/features/local-mode/domaine.md` | déplacé |
| ″ | § 7 › Frontend : Angular SPA + SSR/prerender | `docs/features/web-frontend.md` | fondu |
| ″ | § 8 Ordre de construction C#-first | `docs/features/local-mode/domaine.md` | réduit |
| ″ | § Prochaines étapes | — | archivé |
| `transverse.md` | tout | voir `docs/architecture/README.md` | doublon |
| `deploiement/README.md` | tout | `docs/guides/deployment.md` | template |
| `specs/contrat-openapi.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § 1 Non-révélation d'existence | `docs/architecture/acces-aux-espaces.md` | fondu |
| ″ | § 2 Cas 403 déjà tranchés (8 scénarios IDOR) | `docs/architecture/acces-aux-espaces.md` ; `docs/features/spaces/acceptation.md` ; `docs/features/library/acceptation.md` ; `docs/features/sessions/acceptation.md` | éclaté |
| ″ | § 3.1 Espace en corbeille ou en purge | `docs/features/spaces/regles.md` | déplacé |
| ″ | § 3.2 Backlinks, exclusion silencieuse | `docs/features/library/regles.md` | déplacé |
| ″ | § 4 403 contre 404 (B1.10) | `docs/architecture/acces-aux-espaces.md` | template |
| ″ | § 5 429 sur l'authentification | `docs/architecture/request-pipeline.md` § Rate limiting ; `docs/reference/api.md` ; `docs/reference/configuration.md` § | template |
| ″ | § 6 Liaison OAuth rejetée silencieusement | `docs/features/authentication.md` § Signing in with Google… | template |
| ″ | § 7 Annotations de sécurité, § Récapitulatif, § Traçabilité | `docs/architecture/http-api.md` | template |
| `specs/mapping-ef-core.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § 1 Converters d'Id typés | — | ADR |
| ″ | § 2 Owned types | `docs/architecture/persistence-model.md` § Rows are not aggregates | template |
| ″ | § 3 `jsonb` sur `documents.properties`, § 4 Discriminant de bloc | `docs/features/library/domaine.md` § Persistance | déplacé |
| ″ | § 5 Query filters globaux | — | template |
| ″ | § 6 Colonnes promues `character_id` / `guest_access_id` | `docs/features/library/domaine.md` | réduit |
| ″ | § 7 FK `ON DELETE RESTRICT`, § 8 Invariant soft-delete par jointure | `docs/architecture/persistence-model.md` § Deleting removes rows ; `docs/features/spaces/regles.md` | template |
| ″ | § Synthèse des trous nommés, § Traçabilité | — | archivé |
| `specs/repli-temps-reel.md` | tout | `docs/architecture/temps-reel.md` | déplacé |
| `specs/requete-effacement-non-partage.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § 1 Critère « document non partagé », § 2 Instant de référence | `docs/features/library/regles.md` | déplacé |
| ″ | § 3 Requête SQL illustrative, § 4 Séquençage saga, § 5 Trou nommé | — | template |
| `specs/sanitisation-csp.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § 1 Plancher opposable (liste blanche, interdictions absolues) | `docs/features/library/regles.md` ; `docs/features/local-mode/regles.md` | éclaté |
| ″ | § 2 Ordre à l'import JSON, § 3 Sanitisation côté client | `docs/features/local-mode/regles.md` | déplacé |
| ″ | § 4 Posture CSP | `docs/features/web-frontend.md` § Images and headers ; `docs/architecture/request-pipeline.md` § CORS and security headers | template |
| ″ | § 5 À trancher, § 6 Maillons non vérifiables en CI | `docs/reference/dossier-projet/securite.md` § Limites ; issue | réduit |
| `specs/telemetrie.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § 1 à § 3 (piliers × événements × points de capture) | `conception/vision/matrice-de-priorites.md` § Instrumentation de validation du MVP | fondu |
| ″ | § 4 Capture email non bloquante + analytics anonyme | `docs/features/local-mode/besoin.md` | réduit |
| ″ | § 5 Contrainte RGPD | `docs/reference/dossier-projet/rgpd/registre-des-traitements.md` | fondu |
| ″ | § 6, § 7 | issue | archivé |
| `specs/config-securite-migration.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Politique mot de passe, § Cycle de vie des tokens, § Rate limiting, § TTL du token de reset | `docs/reference/configuration.md` § ; `docs/features/authentication.md` ; `docs/features/accounts.md` | template |
| ″ | § Algorithme de hachage | — | ADR |
| ″ | § `schemaVersion` minimale et rétention `migration_batch_id` | `docs/features/local-mode/regles.md` ; `docs/reference/configuration.md` | déplacé |
| ″ | § Timeout du claim `purge_claimed_at` | — | template |
| ″ | § Registre, § Traçabilité | — | archivé |
| `specs/document-properties-schemas.md` | tout | `docs/features/library/domaine.md` | déplacé |

### Assurance

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | voir `docs/reference/dossier-projet/` | doublon |
| `ecoconception/README.md` | tout | — | archivé |
| `securite/README.md` | tout | `docs/reference/dossier-projet/` | doublon |
| `securite/dossier-securite.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Statut, § 1 Périmètre et actifs, § 2 Surface d'attaque, § 3 STRIDE (matrice, S1 à S9) | `docs/reference/dossier-projet/securite.md` | déplacé |
| ″ | § 4.1 Authentification, § 4.2 Liaison OAuth | `SECURITY.md` ; `docs/features/authentication.md` | template |
| ″ | § 4.3 Autorisation et anti-fuite par visibilité | `docs/architecture/acces-aux-espaces.md` | déplacé |
| ″ | § 4.4 Sanitisation et CSP | `docs/features/library/regles.md` ; `docs/features/local-mode/regles.md` ; `docs/features/web-frontend.md` | doublon |
| ″ | § 4.5 Frontière de confiance de la migration, § 4.6 Stockage au repos | `docs/features/local-mode/regles.md` | doublon |
| ″ | § 4.7 Cascade et effacement RGPD | `docs/features/accounts.md` § Deleting an account ; `docs/features/spaces/regles.md` | réduit |
| ″ | § 4.8 Télémétrie, § 4.9 Chaînes structurantes | `docs/reference/dossier-projet/securite.md` | réduit |
| ″ | § 5.1 Dettes nommées, § 5.2 Postures non ratifiées | `docs/reference/dossier-projet/securite.md` ; issue | réduit |
| ″ | § 5.3 Validations juridiques pré-lancement UE | `docs/reference/dossier-projet/rgpd/cadrage-validation-pre-lancement-eu.md` | doublon |
| ″ | § 5.4 Maillons non vérifiables en CI, § 5.5 Lacunes (L1…) | `docs/reference/dossier-projet/securite.md` § Limites | déplacé |
| ″ | § 6 Tensions résolues, § 7 Note de fidélité | — | archivé |
| `securite/registre-des-traitements.md` | tout | `docs/reference/dossier-projet/rgpd/registre-des-traitements.md` | déplacé |
| `securite/analyse-d-impact.md` | tout | `docs/reference/dossier-projet/rgpd/analyse-d-impact.md` | déplacé |
| `conformite/cadres/cadrage-validation-pre-lancement-eu.md` | tout | `docs/reference/dossier-projet/rgpd/cadrage-validation-pre-lancement-eu.md` | déplacé |
| `conformite/cadres/dpa-skeleton.md` | tout | `docs/reference/dossier-projet/rgpd/dpa-skeleton.md` | déplacé |
| `conformite/cadres/procedure-droits-invites.md` | tout | `docs/reference/dossier-projet/rgpd/procedure-droits-invites.md` | déplacé |
| `conformite/cadres/roadmap-juridique.md` | tout | issue | archivé |
| `conformite/public/cgu.md` | tout | `docs/reference/dossier-projet/rgpd/public/cgu.md` | déplacé |
| `conformite/public/mentions-legales.md` | tout | `docs/reference/dossier-projet/rgpd/public/mentions-legales.md` | déplacé |
| `conformite/public/politique-confidentialite.md` | tout | `docs/reference/dossier-projet/rgpd/public/politique-confidentialite.md` | déplacé |
| `conformite/public/politique-cookies.md` | tout | `docs/reference/dossier-projet/rgpd/public/politique-cookies.md` | déplacé |
| `strategie-de-test.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § En-tête, § 1 Objet & cadre d'autorité (ordre d'autorité, posture Gherkin, deux natures de trou) | `docs/reference/dossier-projet/strategie-de-test.md` § Objet | réduit |
| ″ | § 2 Approche | `docs/reference/dossier-projet/strategie-de-test.md` | réduit |
| ″ | § 3.1 à 3.3 Unitaire, Intégration, e2e ; § 4 Types de test | `docs/guides/testing.md` § The test types | template |
| ″ | § 3.4 Test d'architecture (CI) | `tests/Architecture` ; `docs/architecture/README.md` | template |
| ″ | § 3.5 Sécurité (adversarial) | `docs/reference/dossier-projet/strategie-de-test.md` § Sécurité ; `docs/features/<feature>/acceptation.md` | éclaté |
| ″ | § 3.6 Accessibilité, § 3.7 Réactivité perçue | `docs/reference/exigences.md` | déplacé |
| ″ | § 5 Environnements & données | `docs/reference/dossier-projet/strategie-de-test.md` | réduit |
| ″ | § 6 Rôles, § 7 Processus & anomalies | `docs/reference/dossier-projet/strategie-de-test.md` | déplacé |
| ″ | § 8 Critères globaux & DoD de test | `AGENTS.md` § Done means ; `CONTRIBUTING.md` § The gate | template |
| ″ | § 9 Critères de sortie par jalon (Socle, Local-only, Cloud + migration, décision marché, validation juridique, Partage + temps réel) | — | archivé |
| ″ | § 10 › UC-01 | `docs/features/local-mode/acceptation.md` | déplacé |
| ″ | § 10 › UC-02, UC-11, UC-13, UC-15 | `docs/features/spaces/acceptation.md` ; `docs/features/library/acceptation.md` | éclaté |
| ″ | § 10 › UC-03, UC-04, UC-05 | `docs/features/library/acceptation.md` | déplacé |
| ″ | § 10 › UC-06, UC-07, UC-08, UC-09, UC-12 | `docs/features/sessions/acceptation.md` | déplacé |
| ″ | § 10 › UC-10 | `docs/features/accounts/acceptation.md` | réduit |
| ″ | § 10 › UC-14 | `docs/features/search/acceptation.md` | déplacé |
| ″ | § 10 › Cas transverses (UC-01 à 07) et (UC-08 à 15) | `docs/architecture/acces-aux-espaces.md` ; `docs/features/spaces/acceptation.md` ; `docs/features/library/acceptation.md` ; `docs/features/sessions/acceptation.md` | éclaté |
| ″ | § 11 Matrice de traçabilité | `docs/features/<feature>/regles.md` ; `docs/features/<feature>/acceptation.md` | doublon |
| ″ | § 12 Registre des points ouverts (PO-nn) | issue | archivé |
| ″ | § 13 Métriques & intégrité des citations | — | archivé |
| ″ | § Annexes A (glossaire), B (références), C (historique) | `docs/reference/glossaire.md` | doublon |

### Livrables

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | `docs/reference/dossier-projet/index.md` | réduit |
| `ordre-d-autorite.md` | tout | — | archivé |
| `note-business.md` | tout | `conception/vision/note-business.md` | déplacé |
| `cahier-des-charges.md` | tout | `docs/reference/dossier-projet/cahier-des-charges.md` | éclaté |
| ″ | § Historique, § 1 Nature, § 2 Résumé exécutif | `docs/reference/dossier-projet/cahier-des-charges.md` | déplacé |
| ″ | § 3 Présentation et contexte (produit, problème, besoin, concurrence) | `conception/vision/vision.md` | réduit |
| ″ | § 4.1 à 4.3 Objectifs, hypothèses H1 à H5 | `conception/vision/vision.md` | réduit |
| ″ | § 4.4 Modèle de monétisation | `conception/vision/` | doublon |
| ″ | § 5.1 à 5.4 Acteurs | `docs/reference/glossaire.md` ; `conception/decouverte/` | réduit |
| ″ | § 5.5 Personas, § 5.6 Parcours bout-en-bout | `conception/decouverte/` ; `conception/parcours/` | doublon |
| ″ | § 6 Périmètre (synthèse, Must/Should/Could/Won't, hors périmètre, dépendances) | `conception/vision/matrice-de-priorites.md` | réduit |
| ″ | § 7 › UC-01 | `docs/features/local-mode/besoin.md` | doublon |
| ″ | § 7 › UC-02, UC-11, UC-13 | `docs/features/spaces/besoin.md` ; `docs/features/library/besoin.md` | doublon |
| ″ | § 7 › UC-03, UC-04, UC-05 | `docs/features/library/besoin.md` | doublon |
| ″ | § 7 › UC-06, UC-07, UC-08, UC-09, UC-12 | `docs/features/sessions/besoin.md` | doublon |
| ″ | § 7 › UC-10 | `docs/features/accounts/besoin.md` | doublon |
| ″ | § 7 › UC-14 | `docs/features/search/besoin.md` | doublon |
| ″ | § 8 NFR (performance, hors connexion, confidentialité, accessibilité, i18n) | `docs/reference/exigences.md` | doublon |
| ″ | § 9.1 à 9.6 Contraintes (architecture, stack, sécurité, RGPD, stockage, archi détaillée) | `docs/reference/dossier-projet/specifications-techniques.md` ; `docs/architecture/README.md` ; `docs/reference/dossier-projet/rgpd/` | réduit |
| ″ | § 10 Modèle de données et domaine (carte des contextes, Core, 4 BC) | `docs/features/spaces/domaine.md` ; `docs/features/library/domaine.md` ; `docs/features/sessions/domaine.md` ; `docs/features/accounts.md` | doublon |
| ″ | § 11.1 à 11.3 Conception d'interface (colonne vertébrale, inventaire des écrans, arbitrages figés) | `docs/reference/interface.md` ; `docs/features/<feature>/ecrans.md` | doublon |
| ″ | § 11.4 Renvoi wireframes | `conception/ux/maquettes/` | doublon |
| ″ | § 12 Phasage (macro-ordonnancement, légende ADR, incohérence résolue) | — | archivé |
| ″ | § 13 Glossaire | `docs/reference/glossaire.md` | doublon |
| ″ | § 14 Annexes › Points à arbitrer | issue | archivé |
| ″ | § 14 › Matrice de traçabilité, › Index des décisions | `docs/features/<feature>/regles.md` ; `docs/decisions/README.md` | doublon |
| ″ | § 14 › Valeurs de référence chiffrées | `docs/reference/exigences.md` ; `docs/reference/configuration.md` | éclaté |
| ″ | § 15 Traçabilité des sections | — | archivé |
| `cahier-specifications-techniques.md` | tout | `docs/reference/dossier-projet/specifications-techniques.md` | éclaté |
| ″ | § Historique, § 1 Objet et cadre d'autorité | `docs/reference/dossier-projet/specifications-techniques.md` § Objet | réduit |
| ″ | § 2 Principes (mode local, tout est document, Clean Archi) | `docs/features/local-mode/` ; `docs/features/library/domaine.md` ; `docs/architecture/README.md` | réduit |
| ″ | § 3 Stack (front, backend, structure, SignalR, frontière, brique sécurité) | `docs/architecture/README.md` § The stack ; `docs/features/web-frontend.md` ; `docs/architecture/temps-reel.md` | template |
| ″ | § 4 › Frontières non garanties par le compilateur, › Invariant de validation | `docs/architecture/modules-and-boundaries.md` ; `docs/features/local-mode/regles.md` | template |
| ″ | § 4 › Intégrité référentielle FK RESTRICT, saga | `docs/architecture/persistence-model.md` | template |
| ″ | § 4 › Hébergement temps réel ; › Stockage local et migration-only ; › Quotas et paliers | `docs/architecture/temps-reel.md` ; `docs/features/local-mode/regles.md` ; `docs/features/spaces/regles.md` | éclaté |
| ″ | § 5 Données (Document, DocumentProperties, Space, matrice FK, Core, 4 BC) | `docs/features/library/domaine.md` ; `docs/features/spaces/domaine.md` ; `docs/features/sessions/domaine.md` | doublon |
| ″ | § 6 Migration (format, frontière, ordre, échec, gate, IndexedDB, points ouverts) | `docs/features/local-mode/domaine.md` ; `docs/features/<feature>/regles.md` | doublon |
| ″ | § 7 › Mot de passe et hachage, › Jetons, › Rate limiting, › OAuth | `docs/reference/configuration.md` ; `docs/features/authentication.md` ; `docs/architecture/request-pipeline.md` | template |
| ″ | § 7 › Invariant d'autorisation, › Non-révélation d'existence | `docs/architecture/acces-aux-espaces.md` | doublon |
| ″ | § 7 › Sanitisation et CSP, › Risques résiduels | `docs/features/library/regles.md` ; `docs/features/local-mode/regles.md` ; `docs/features/web-frontend.md` ; `docs/reference/dossier-projet/securite.md` | doublon |
| ″ | § 8 Contrats d'API (décision en un point, codes HTTP, interfaces d'auth, contrat des propriétés, payload versionné) | `docs/architecture/http-api.md` ; `docs/reference/api.md` ; `docs/architecture/acces-aux-espaces.md` ; `docs/features/library/domaine.md` ; `docs/features/local-mode/domaine.md` | éclaté |
| ″ | § 9 Conformité (effacement, invités, cascade, instrumentation, export, axes juridiques) | `docs/reference/dossier-projet/rgpd/` ; `docs/features/accounts.md` ; `docs/features/spaces/regles.md` ; `conception/vision/matrice-de-priorites.md` | doublon |
| ″ | § 10 Observabilité (instrumentation par pilier, coût et repli temps réel) | `docs/features/observability.md` ; `docs/architecture/temps-reel.md` ; `conception/vision/matrice-de-priorites.md` | éclaté |
| ″ | § 11 NFR | `docs/reference/exigences.md` | doublon |
| ″ | § 12 Points ouverts | issue | archivé |
| ″ | § 13 Traçabilité | — | archivé |
| `conception-detaillee.md` | tout | `docs/reference/dossier-projet/conception-detaillee.md` | éclaté |
| ″ | § Historique, § 1 à § 3 (nature, résumé, conventions de lecture, jalons) | `docs/reference/dossier-projet/conception-detaillee.md` § Objet | réduit |
| ″ | § 4.1 Clean Architecture et 4 BC | `docs/architecture/README.md` ; `docs/architecture/modules-and-boundaries.md` | template |
| ″ | § 4.2 Tout est Document, § 4.3 Généralisation de `Space`/`PERSONAL`, § 4.4 Core | `docs/features/library/domaine.md` ; `docs/features/spaces/domaine.md` | doublon |
| ″ | § 5.1 Cascade de `Space.Delete()` et purge différée | `docs/features/spaces/domaine.md` | réduit |
| ″ | § 5.2 Effacement de compte (`UserAnonymized`, routage par type d'espace) | `docs/features/accounts/domaine.md` | redessiné |
| ″ | § 5.3 Autorisation P1 + P4, non-divergence REST/SignalR | `docs/architecture/acces-aux-espaces.md` ; `docs/architecture/temps-reel.md` | déplacé |
| ″ | § 5.4 Frontière local ↔ cloud | `docs/features/local-mode/domaine.md` | doublon |
| ″ | § 6.1 Cycle de vie de l'authentification cloud | `docs/features/accounts/domaine.md` | redessiné |
| ″ | § 6.2 Transport temps réel et repli | `docs/architecture/temps-reel.md` | fondu |
| ″ | § 7.1 UC-01 sans authentification | `docs/features/local-mode/besoin.md` | doublon |
| ″ | § 7.2.1 Register/VerifyEmail, opérations sensibles | `docs/features/accounts/domaine.md` | redessiné |
| ″ | § 7.2.2 `ChangeTier` → gel/dégel | `docs/features/spaces/besoin.md` | déplacé |
| ″ | § 7.2.3 `Delete()` → `Anonymize()` | `docs/features/accounts/domaine.md` | redessiné |
| ″ | § 7.2.4 Liaison OAuth et *reclaim-in-place* | `docs/features/accounts/domaine.md` | redessiné |
| ″ | § 7.3 Compte créé à la conversion d'un invité | `docs/features/spaces/domaine.md` | déplacé |
| ″ | § 8.1 à 8.5 Space Management (création, `PERSONAL`, invitations, `GuestAccess`, gel, suppression, principal P1) | `docs/features/spaces/domaine.md` ; `docs/architecture/acces-aux-espaces.md` | déplacé |
| ″ | § 9.1 à 9.5 Content Library (cycle de vie, partage, template → instance, dossiers système, `properties` et P4) | `docs/features/library/domaine.md` ; `docs/features/library/regles.md` | déplacé |
| ″ | § 10.1 à 10.3, § 10.5 Session Conduct (états, à la volée, tableau de bord, scope `GuestAccess SESSION`) | `docs/features/sessions/domaine.md` ; `docs/features/<feature>/regles.md` | déplacé |
| ″ | § 10.4 Diffusion temps réel | `docs/architecture/temps-reel.md` | fondu |
| ″ | § 11 Points ouverts, renvoi juridique, limites | `docs/reference/dossier-projet/rgpd/` ; `docs/reference/dossier-projet/strategie-de-test.md` § Limites ; issue | éclaté |
| ″ | § 12 Traçabilité, § 13 Sources | — | archivé |
| `dossier-architecture.md` | tout | `docs/reference/dossier-projet/dossier-d-architecture.md` | éclaté |
| ″ | § Historique, § 1 Métadonnées, § 2 Légende des statuts | `docs/reference/dossier-projet/dossier-d-architecture.md` | réduit |
| ″ | § 3 Choix et justification | `docs/reference/dossier-projet/dossier-d-architecture.md` | réduit |
| ″ | § 4 Contexte, § 5 Conteneurs | `docs/reference/dossier-projet/dossier-d-architecture.md` | déplacé |
| ″ | § 6 Composants (Core, 4 BC, couche Application) | `docs/reference/dossier-projet/dossier-d-architecture.md` | réduit |
| ″ | § 7 Déploiement | `docs/reference/dossier-projet/dossier-d-architecture.md` § Déploiement ; `docs/guides/deployment.md` | réduit |
| ″ | § 8 Limites cartographiques | `docs/reference/dossier-projet/dossier-d-architecture.md` | déplacé |
| ″ | § 9 Traçabilité | — | archivé |

### Projet

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | — | archivé |
| `note-de-cadrage.md` | tout | `docs/reference/dossier-projet/note-de-cadrage.md` | éclaté |
| ″ | § 1 Raison d'être, § 2 Objectifs, § 3 Périmètre | `docs/reference/dossier-projet/note-de-cadrage.md` | réduit |
| ″ | § 4 Parties prenantes, § 6 Organisation et gouvernance | `docs/reference/dossier-projet/note-de-cadrage.md` | déplacé |
| ″ | § 5 Jalons (J0 à J3, paliers, points de décision, double J1, absence de dates) | `docs/reference/dossier-projet/note-de-cadrage.md` § Jalons | réduit |
| ″ | § 7 Hypothèses de validation, § 8 Critères de succès, § 9 Go/no-go | `conception/vision/vision.md` ; `docs/reference/dossier-projet/note-de-cadrage.md` | réduit |
| ″ | § 10 Éléments à compléter | issue | archivé |
| ″ | § 11 Documents de référence | `docs/reference/dossier-projet/note-de-cadrage.md` | réduit |
| `conventions-dod.md` | tout | — | archivé |
| `decisions-en-attente.md` | tout | issue | archivé |
| `guide-de-lecture.md` | tout | — | archivé |
| `methode-de-ticket.md` | tout | — | archivé |
| `plan-de-livraison.md` | tout | — | archivé |
| `plan-de-travail.md` | tout | — | archivé |
| `registre-des-risques.md` | tout | — | archivé |
| `revues/2026-09-03-revue-produit-plan-de-travail.md` | tout | — | archivé |
| `roadmap-de-build.md` | tout | — | archivé |
| `roadmap-produit.md` | tout | — | archivé |

### Racine de docs/

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `docs/README.md` | § en-tête, § Organisation du répertoire (avertissement « ne jamais ré-exporter ») | `docs/reference/interface.md` § Maquettes | réduit |
| ″ | § Séquence de lecture recommandée | — | supprimé |
| ″ | § Index des fiches par surface | `docs/features/<feature>/ecrans.md` | doublon |
| ″ | § Table de couverture UC → fiche(s) | `docs/features/<feature>/ecrans.md` | doublon |
| ″ | § Éléments différés | voir `conception/vision/exclusions.md` § 8 | doublon |
| ″ | § Renvois | — | supprimé |
| ″ | tout | voir les lignes suivantes | éclaté |
| ″ | § Votre première heure, § Selon votre rôle, § Je cherche… | `conception/README.md` | réduit |
| ″ | § Organisation, § Les dossiers, § Documents d'entrée | `conception/README.md` | réduit |
| ″ | § Les mots de la méthode | — | archivé |
| `docs/conventions.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Ordre d'autorité, § Autorité de forme et de fond, § Sens de dépendance | — | archivé |
| ″ | § Registre des identifiants | `docs/reference/glossaire.md` § Identifiants | réduit |
| ″ | § Registre des marqueurs | `docs/reference/interface.md` | réduit |
| ″ | § Renvois, § Index | `AGENTS.md` ; `tools/verif-corpus.cs` | template |
| `docs/corpus.md` | tout | — | archivé |
| `docs/glossaire.md` | tout | `docs/reference/glossaire.md` | déplacé |
| `docs/journal-du-corpus.md` | tout | — | archivé |
| `docs/tracabilite.md` | tout | — | archivé |

### Hors de docs/

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Pitch (problème, réponse), § En bref, § Aperçu (image `.github/apercu/vue-session-mj.png`) | `README.md` § What it is | réduit |
| ″ | § Statut, badges, § Feuille de route | — | archivé |
| ″ | § Démarrer, § Structure du dépôt, § Contribuer | `README.md` | template |
| ″ | § Licence, § Contact | `README.md` § Licence | réduit |
| `CONTRIBUTING.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Les règles (un fait à un endroit, corriger à la source, langue, commits) | `CONTRIBUTING.md` ; `AGENTS.md` | template |
| ″ | § Avant de commiter (commandes des outils, codes de sortie) | `CONTRIBUTING.md` | réduit |
| ″ | § Prévisualiser le site | `docs-site/README.md` | déplacé |
| `docs-site/` | (dossier entier : `Program.cs`, `CorpusPublie.cs`, `TableDesMatieres.cs`, `ControleSite.cs`, `Serveur.cs`, `SiteDocumentation.csproj`, `docfx.json`, `titres-sections.txt`, `README.md`, `modele-fr/public/main.css`, `modele-fr/public/main.js`, `modele-fr/token.json`) | `docs-site/` | déplacé |
| `tools/VerifCorpus/` | (10 fichiers) | `tools/verif-corpus.cs` ; `tools/VerifCorpus/*.cs` | déplacé |
| `tools/VerifCouvertureRecette/` | (14 fichiers) | `tools/verif-couverture-recette.cs` ; `tools/VerifCouvertureRecette/*.cs` | déplacé |
| `tools/Tests/` | (15 fichiers) | `tools/Tests/` ; `tests/` | réduit |
| `tools/FICHIER-UNIQUE.md` | tout | `docs/guides/build-and-ci.md` ; `tools/README.md` | réduit |
| `tools/.editorconfig` | tout | voir `.editorconfig` racine du template | doublon |
| `tools/VerifMarqueursIdentifiants/` | (10 fichiers) | — | archivé |
| `tools/VerifMailleAgregat/` | (17 fichiers) | — | archivé |
| `tools/CreerIssues/` | (28 fichiers) | — | archivé |
| `tools/CreerProjet/` | (8 fichiers) | — | archivé |
| `tools/Harnais/` | (16 fichiers : `ComparateurJournaux/`, `FauxGh/`, `GardeIdentiteGh/`) | — | archivé |
| `.github/apercu/vue-session-mj.png` | tout | `.github/apercu/vue-session-mj.png` | déplacé |
| `.github/workflows/controles-corpus.yml` | tout | `.github/workflows/ci.yml` | template |
| `.github/workflows/docs-site.yml` | tout | `.github/workflows/docs-site.yml` | déplacé |
| `.github/workflows/recalcul-suivi-projet.yml` | tout | — | archivé |
| `LICENSE` | tout | `LICENSE` | déplacé |
| `.gitattributes` | tout | `.gitattributes` | template |
| `.gitignore` | tout | `.gitignore` | template |
| `global.json` | tout | `global.json` | template |
