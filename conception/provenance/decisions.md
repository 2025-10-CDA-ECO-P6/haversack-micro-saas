# Provenance : décisions

Le sens des mots de la colonne « Traitement » est dans [la provenance](../provenance.md#lire-la-table).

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
| ″ | § Décision (intro) | `docs/features/spaces/regles.md` | réduit |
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
