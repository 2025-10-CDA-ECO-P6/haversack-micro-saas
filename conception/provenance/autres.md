# Provenance : architecture, livrables et le reste

Le sens des mots de la colonne « Traitement » est dans [la provenance](../provenance.md#lire-la-table).

## Architecture

| Ancien fichier | Section | Nouvelle page | Traitement |
|---|---|---|---|
| `README.md` | tout | `docs/architecture/README.md` | template |
| `fondations.md` | tout | voir les lignes suivantes | éclaté |
| ″ | § Pourquoi DDD, § Ce que DDD n'est pas | `docs/reference/dossier-projet/dossier-d-architecture.md` § Choix et justification | réduit |
| ″ | § Entité, § Value Object, § Agrégat, § Domain Event, § Repository | `docs/architecture/domain-and-results.md` ; `docs/architecture/ports-and-adapters.md` | template |
| ″ | § Les Id typés | `docs/features/library/domaine.md` | réduit |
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
| ″ | § 1 Converters d'Id typés | `docs/features/library/domaine.md` | réduit |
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
| ″ | § Algorithme de hachage | `docs/reference/dossier-projet/securite.md` | réduit |
| ″ | § `schemaVersion` minimale et rétention `migration_batch_id` | `docs/features/local-mode/regles.md` ; `docs/reference/configuration.md` | déplacé |
| ″ | § Timeout du claim `purge_claimed_at` | — | template |
| ″ | § Registre, § Traçabilité | — | archivé |
| `specs/document-properties-schemas.md` | tout | `docs/features/library/domaine.md` | déplacé |

## Assurance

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

## Livrables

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
| ″ | § 14 › Valeurs de référence chiffrées | `conception/vision/vision.md` ; `docs/reference/exigences.md` ; `docs/reference/configuration.md` | éclaté |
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

## Projet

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

## Racine de docs/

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
| ″ | § Renvois, § Index | `AGENTS.md` | template |
| `docs/corpus.md` | tout | — | archivé |
| `docs/glossaire.md` | tout | `docs/reference/glossaire.md` | déplacé |
| `docs/journal-du-corpus.md` | tout | — | archivé |
| `docs/tracabilite.md` | tout | — | archivé |

## Hors de docs/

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
| `tools/VerifCorpus/` | (10 fichiers) | `DocumentationCitationTests` | template |
| `tools/VerifCouvertureRecette/` | (14 fichiers) | `AcceptanceCoverageTests` | template |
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
