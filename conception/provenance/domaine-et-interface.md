# Provenance : domaine et interface

Le sens des mots de la colonne « Traitement » est dans [la provenance](../provenance.md#lire-la-table).

## Domaine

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

## Interface

Les 20 fiches d'écran, le zonage, les conventions, le gabarit et le raisonnement UX ont été copiés en entier le
15 décembre 2026 (commit `31262e5`), puis retirés le 16, une fois relus et leurs apports repris dans les pages
ci-dessous. Le tableau dit où est passé ce qui vaut aujourd'hui.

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
