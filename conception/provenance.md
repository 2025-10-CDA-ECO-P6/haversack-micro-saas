# Provenance de la documentation

Où est parti chaque contenu de l'ancien corpus. Source : tag `archive/corpus-2026-10-09`, commit
`c5f1e25`, dans l'ancien dépôt `2025-10-CDA-ECO-P6/PM-micro-saas`. Les anciens chemins et ce tag n'existent pas
dans ce dépôt-ci.

## Écarts constatés à l'écriture

Les tableaux donnent le plan. Là où l'écriture s'en est écartée, cette liste fait foi.

| Sujet | Ce qui a changé |
|---|---|
| Schémas | Les flux et les parcours repris ont été adaptés aux décisions de décembre 2026. « Vue d'ensemble » et « Flux fonctionnel » d'un même UC ne font qu'un schéma, sauf quand chacun montre autre chose : UC-05, UC-06 et UC-07 en gardent deux, comme certains cas de `spaces` et de `local-mode` |
| RB-06-23, RB-06-24, RB-08-08b, RB-08-08c, RB-12-04, RB-12-05 | Dans `sessions/regles.md` |
| RB-06-08, RB-06-09 | Dans `library/regles.md` |
| Règles RB-09 du MVP | Dans `spaces/regles.md`. Leurs scénarios sont dans sessions |
| RB-10-03 | Dans `spaces/regles.md`, qui possède les rôles |
| RB-10-10, RB-10-12, RB-10-17, RB-10-18, CR-UC10-07, 10, 18, 20, 25, 27 | Corrigés selon le template ou les décisions de décembre 2026 |
| UC-10 étapes 5 à 7 et E5, CR-UC10-01 et CR-UC10-11 pour la migration | Dans `local-mode/` ; accounts n'en garde qu'un résumé |
| `migration_batch_id` | Remplacé par la clé d'idempotence du template et un registre par espace |
| Compte supprimé et documents « non partagés » | Critère abandonné : seuls les `PLAYER_PRIVATE` sont supprimés, les autres perdent leur auteur |
| RB-09-03 | L'historique est réservé au membre ; un joueur connecté qui n'est pas membre ne le voit pas |
| RB-11-06 | Le doublon se constate quand le joueur ouvre le lien, et non quand le MJ invite : un lien n'a pas de destinataire |
| RB-11-20, UC-11 A4 | Le lien d'invité ne porte plus de personnage (R-SPA-43) |
| AR-10, invité de portée `SPACE` | Écarté : un lien d'espace demande un compte, comme le disait RB-09-11 |
| RB-13-08 | `CLOSED` est l'état de la session ; le one-shot, lui, reste actif |
| CR-UC08-11 | Une note de session partagée n'est pas épinglée. L'ancien scénario contredisait RB-06-17 |
| `FolderDeleted` | Les documents d'un dossier supprimé sont déplacés, donc restent épinglés (R-SES-11) |
| E-mail de bienvenue | Abandonné : aucun besoin ne le demande |
| Choix de décembre 2026 | Listés, avec qui a décidé, dans [les décisions](decisions-produit.md) |
| Événements du domaine | Seuls restent ceux qu'une feature écoute ou que sa page justifie |
| AR-05 | Dans `docs/reference/interface.md` |
| Noms de tables et de colonnes | En `PascalCase`, comme celles du template |
| Ports et événements entre features | Carte dans `docs/reference/dossier-projet/dossier-d-architecture.md` |
| Dossier projet | L'accueil est `README.md`, car `docs-index` écrit `index.md`. L'écoconception a une page courte, qui dit qu'aucune démarche n'est engagée |
| `tools/VerifCorpus/` | Non porté : `DocumentationCitationTests` contrôle déjà les liens, les ancres et les chemins |
| `tools/VerifCouvertureRecette/`, `tools/Tests/` | Remplacés par `AcceptanceCoverageTests` : chaque règle RB a un scénario. L'ancien outil lisait un plan de travail qui n'existe plus |
| `docs-site/` | Réécrit en anglais, sans `titres-sections.txt` : les titres viennent des pages |

## Relecture du 16 décembre 2026

Les 218 fichiers de l'ancien corpus ont été comparés un par un à ce dépôt. Ces informations manquaient et ont été reprises.
Les questions ouvertes fermées le même jour sont dans [les décisions](decisions-produit.md#relecture-du-16-décembre).

| Ancien fichier | Ce qui a été repris | Nouvelle page |
|---|---|---|
| `projet/plan-de-travail.md` | La mesure d'usage, sans ticket ni règle hors de la vue session | `conception/backlog.md`, R-LIB-46, R-SES-36 |
| `projet/plan-de-travail.md` | Le réseau coupé pendant l'écriture | `docs/features/library/acceptation.md` |
| `projet/roadmap-de-build.md` | La décision marché, avant le sprint des joueurs | `conception/backlog.md` |
| `projet/methode-de-ticket.md` | Qui fait foi entre le backlog et une issue | `conception/backlog.md` |
| `projet/conventions-dod.md` | Chercher l'ancienne phrase partout avant de changer une règle | `docs/guides/concevoir-une-feature.md` |
| `architecture/structure-projets.md` | Deux blocs n'ont pas la même position | R-LIB-47 |
| `besoin/cas-d-utilisation/UC-06-vue-session.md` | Les notes d'une session archivée sont figées | R-SES-35 |
| `besoin/stories/US-UC-09…` | La cause d'un lien refusé va dans les journaux | R-SPA-47 |
| `cadrage-reinit.md` | Pourquoi ne pas copier les membres dans chaque feature | `docs/decisions/1004-l-acces-passe-par-l-espace.md` |
| `decisions/ADR-015…` | Sept jours de session au plus, longueur seule du mot de passe, avec leurs raisons | `docs/reference/dossier-projet/securite.md` |
| `decisions/ADR-013…` | Les arguments pour l'intérêt légitime du nom d'invité | `docs/reference/dossier-projet/rgpd/cadrage-validation-pre-lancement-eu.md` |
| `reference/cahier-specifications-techniques.md` | Une adresse de relais crée un second compte | `docs/features/accounts/besoin.md` |
| `assurance/strategie-de-test.md` | Le sens d'une anomalie majeure, et trois comptes de test | `docs/reference/dossier-projet/strategie-de-test.md` |
| `assurance/conformite/` | Le moment où le MJ accepte l'accord, et la raison d'un report | `docs/reference/dossier-projet/rgpd/` |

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
| archivé, supprimé | Reste dans le tag seulement |

`<feature>` veut dire « la page de chaque feature concernée ». « issue » veut dire que le point ouvert
deviendra une issue, à la création du backlog ; d'ici là, il est dans la section « À décider » de sa page, quand il
en a une.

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

## Identifiants abandonnés

Les autres identifiants UC, US, RB, CR, NFR et AR gardent leur nom. Cette liste se complète à chaque
lot. Un contrôle fait à la migration a vérifié que chaque identifiant du corpus est soit dans la doc, soit ici.

| Identifiant | Raison |
|---|---|
| RB-01-03, RB-02-11 | Déjà retirés dans le corpus |
| RB-10-01, RB-10-05 | Renversées : voir R-ACC-01 et R-ACC-02. Le compte naît après la vérification de l'adresse, et une adresse déjà connue reçoit la même réponse |
| RB-10-02, 06, 07, 08, 11, 13, 15 | Inscription, connexion, réinitialisation et mot de passe : tenus par le template |
| CR-UC10-19 | Suppression refusée si l'adresse n'est pas confirmée : un compte n'existe plus sans adresse prouvée |
| RB-10-18d | Partie de RB-10-18, qui porte désormais toute la règle |
| CR-UC01-04, CR-UC02-11 | Leur règle est retirée |
| CR-UC10-03 | Contraires au template : réponse uniforme à l'inscription, compte créé après vérification de l'adresse |
| TB, EP, LOT, PO, F-xx, C-xx, B1.x et autres codes de suivi | Méthode et constats du corpus, jamais définis dans la doc |

## Les tables

Où est passé chaque fichier et chaque section. Un `grep -r` sur `conception/provenance*` cherche partout à la fois.

| Table | Ancien contenu |
|---|---|
| [Schémas](provenance/schemas.md) | Les schémas repris, fondus, redessinés ou créés |
| [Besoin](provenance/besoin.md) | Cas d'utilisation, stories, parcours, vision |
| [Domaine et interface](provenance/domaine-et-interface.md) | Modèle du domaine, écrans, maquettes |
| [Décisions](provenance/decisions.md) | Anciens ADR, section par section |
| [Le reste](provenance/autres.md) | Architecture, assurance, livrables, projet, outils |
