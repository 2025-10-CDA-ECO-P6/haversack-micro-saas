---
type: reference
title: Spécifications techniques
description: Les technologies, les contraintes techniques et leur état d'avancement, avec la page qui détaille chacune.
---

# Spécifications techniques

## Objet

Cette page dit sur quoi Haversack est construit et ce que la technique doit respecter. Elle résume et renvoie.
Les mots « fait », « prévu » et « à décider » sont définis dans [le dossier](README.md#trois-mots-à-distinguer).

## Technologies

Toutes sont en place. Les raisons de chaque choix sont dans
[la pile technique](../../architecture/README.md#the-stack). Les versions exactes sont dans les fichiers cités.

| Rôle | Technologie | Où la version est fixée |
|---|---|---|
| API | .NET 10, ASP.NET Core | `global.json`, `Directory.Packages.props` |
| Accès aux données | EF Core, Npgsql | `Directory.Packages.props` |
| Base de données | PostgreSQL 19 | `docker-compose.database.yml` |
| Applications web | Angular 22 : `App` dans le navigateur, `Landing` rendue par un serveur | `src/Web/apps/App/package.json`, `src/Web/apps/Landing/package.json` |
| Outils web | Node.js, pnpm | `src/Web/.node-version`, `src/Web/package.json` |
| Fichiers | Stockage compatible S3 | [Files](../../features/files.md#storage) |
| E-mail | SMTP ou Postmark | [Email](../../features/email.md) |
| Suivi | OpenTelemetry | [Observability](../../features/observability.md) |
| Livraison | Images Docker, GitHub Actions | [Build and CI](../../guides/build-and-ci.md) |

Prévu, et absent du code : SignalR pour le [temps réel](../../architecture/temps-reel.md), IndexedDB pour le
[mode local](../../features/local-mode/domaine.md), l'extension PostgreSQL `pg_trgm` pour la
[recherche](../../features/search/domaine.md#ce-que-la-base-doit-offrir).

## Principes propres à Haversack

| Principe | Ce qu'il impose | État |
|---|---|---|
| Tout contenu est un document | Scénario, scène, PNJ, lieu et note partagent le même objet. Le type ajoute au plus des propriétés vérifiées ([modèle](../../features/library/domaine.md#le-modèle-documentaire)) | Prévu |
| Tout contenu appartient à un espace | L'espace décide des droits. L'espace personnel suit la même règle ([types d'espace](../../features/spaces/domaine.md#types-despace)) | Prévu |
| Le mode local est complet | Préparer et mener sans compte ni réseau. Le serveur ne reçoit rien avant la migration ([deux régimes](../../features/local-mode/domaine.md#deux-régimes)) | Prévu |
| Le serveur fait foi | Le navigateur fait des contrôles simples ; le domaine C# revalide tout ce qui arrive | Prévu |
| L'accès se décide à un seul endroit | `ISpaceAccess` sert à l'API comme au canal en direct ([accès](../../architecture/acces-aux-espaces.md)) | Prévu |
| Les features ne partagent pas leurs tables | Elles se parlent par des ports et des événements ([frontières](../../architecture/modules-and-boundaries.md)) | Fait pour le socle, tenu par des tests |

## Contraintes

### Données

| Contrainte | État | Détail |
|---|---|---|
| Un schéma par feature, sans clé étrangère ni jointure entre schémas | Fait | [Modèle de persistance](../../architecture/persistence-model.md#one-database-a-schema-per-feature) |
| Aucune suppression logique générale : supprimer retire les lignes. La corbeille de 30 jours est un état | Fait, puis prévu pour la corbeille | [Suppression](../../architecture/persistence-model.md#deleting-removes-rows) |
| Deux écritures simultanées ne s'écrasent pas | Fait | [Concurrence](../../architecture/persistence-model.md#concurrency) |
| Un événement peut se perdre ; un passage régulier rattrape son effet | Fait pour le mécanisme | [Décision 0002](../../decisions/0002-events-after-commit-without-an-outbox.md) |

Les données elles-mêmes sont dans [le modèle de données](donnees.md).

### API

| Contrainte | État | Détail |
|---|---|---|
| Le contrat OpenAPI est produit par le code, et le client web par le contrat | Fait | [HTTP API](../../architecture/http-api.md) |
| Une ressource que l'appelant ne peut pas voir répond `404` | Fait pour les comptes et les fichiers, prévu pour les espaces | [404 ou 403](../../architecture/acces-aux-espaces.md#404-ou-403) |
| Une création peut être renvoyée sans doublon | Fait | [Idempotency-Key](../../architecture/http-api.md#idempotency-key) |
| L'import d'un espace dépasse la taille de requête permise par défaut | 10 Mio, sur la route d'import seule | [Mode local](../../features/local-mode.md) |
| L'enregistrement d'un document la dépasse aussi | Décidé : 1 Mio au plus, images à part (R-LIB-45) | [Bibliothèque](../../features/library/regles.md) |

### Temps réel

Le canal envoie un signal, jamais un contenu. Il ne sert que pendant une session en cours. Au MVP, l'API tourne
en une seule instance : en ajouter demande un relais commun et l'affinité des connexions
([détail](../../architecture/temps-reel.md#une-ou-plusieurs-instances)).

Le canal s'ouvrira avec un cookie `HttpOnly` qui ne sert qu'à lui, et le serveur contrôlera l'origine de la demande
([détail](../../architecture/temps-reel.md)). Un invité sans compte sera reconnu par un autre cookie `HttpOnly`,
révocable aussitôt ([accès](../../architecture/acces-aux-espaces.md)). Les deux sont prévus.

### Stockage et limites

Les limites de l'offre gratuite sont dans
[la vision](../../../conception/vision/vision.md#3-modèle-de-monétisation). Elles ne valent qu'en ligne. En mode
local, seule la capacité de l'appareil limite.

### Sécurité, données personnelles, qualité

| Sujet | Page |
|---|---|
| Comptes, sessions, menaces, réponses | [Sécurité](securite.md) |
| Données personnelles | [Registre](rgpd/registre-des-traitements.md), [conservation et effacement](rgpd/conservation-et-effacement.md) |
| Performance, hors connexion, accessibilité, langue | [Exigences](../exigences.md) |
| Tests et seuils | [Stratégie de test](strategie-de-test.md) |

## Développer et livrer

| Besoin | Page | État |
|---|---|---|
| Lancer le projet sur sa machine | [First run](../../getting-started/first-run.md) | Fait |
| Ce que chaque modification doit passer | [Build and CI](../../guides/build-and-ci.md) | Fait |
| Mettre en ligne | [Deployment](../../guides/deployment.md), et [le dossier d'architecture](dossier-d-architecture.md#déploiement) | Guide fait, aucun environnement ouvert |

## À décider

| Point | Où il est décrit |
|---|---|
| Comment la feature spaces apprend qu'un compte est né | [Comptes](../../features/accounts/domaine.md#sinscrire-par-e-mail) |
| Comment envoyer une image. La politique du navigateur (`connect-src 'self'`) bloque l'envoi direct vers le stockage : passer par l'API, ou ouvrir la règle | [Bibliothèque](../../features/library/domaine.md#à-décider) |
| Quand effacer un compte Google resté sans nom ni attestation d'âge. Proposition : 7 jours | [Comptes](../../features/accounts/regles.md) |
| Garder un serveur Node.js pour la page d'accueil, ou la produire en fichiers fixes, plus légers à héberger | Le socle la rend par un serveur ([conteneurs](dossier-d-architecture.md#conteneurs)) |
| La durée maximale d'une session de connexion. Proposition : 7 jours | [Sécurité](securite.md#comptes-et-sessions) |
| L'algorithme de hachage des mots de passe, et son nombre de tours | [Sécurité](securite.md#comptes-et-sessions) |
| Les règles de composition du mot de passe. Proposition : la longueur seule | [Sécurité](securite.md#comptes-et-sessions) |
| Les détails du cookie d'invité : contenu, durée, défense contre les autres sites, deux sessions dans un navigateur | [Accès aux espaces](../../architecture/acces-aux-espaces.md#ce-qui-reste-à-décider) |
| Le repli du canal en direct : coût mesuré, seuil, retour au canal | [Temps réel](../../architecture/temps-reel.md#ce-qui-reste-à-décider) |
| Les intervalles du canal : maintien, relecture de la vue, fermeture des connexions sans accès | [Temps réel](../../architecture/temps-reel.md#ce-qui-reste-à-décider) |
| L'emplacement du code du canal : la feature sessions, ou un module à part | [Temps réel](../../architecture/temps-reel.md#ce-qui-reste-à-décider) |
| Le passage de l'API à plusieurs instances : quand, et avec quel relais | [Temps réel](../../architecture/temps-reel.md#ce-qui-reste-à-décider) |
| Où est notée l'offre d'un compte, gratuite ou Pro | Aucune table ne la porte encore ([modèle de données](donnees.md#à-décider)) |
| L'offre d'hébergement | [Note de cadrage](note-de-cadrage.md#à-décider) |
