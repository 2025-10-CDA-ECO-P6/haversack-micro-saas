---
type: feature
title: "Comptes : règles"
description: Les règles propres à Haversack sur le compte, le nom d'affichage et la suppression, et celles que le template tient déjà.
---

# Comptes : règles

« Tenue par le template » veut dire que le code et ses tests existent. « À coder » veut dire que rien
n'existe.

## Inscription et connexion

| Règle | Énoncé | Source | État |
|---|---|---|---|
| R-ACC-01 | Aucun compte n'existe avant la preuve de l'adresse : par le code à huit chiffres, ou par Google. | UC-10 | tenue par le template ([inscription](../accounts.md#registration-and-email-confirmation)) |
| R-ACC-02 | Inscription, connexion et réinitialisation ne disent jamais si une adresse a un compte. | UC-10 E1, E2 | tenue par le template ([même page](../accounts.md#registration-and-email-confirmation)) |
| R-ACC-03 | L'écran d'inscription demande d'attester avoir 16 ans ou plus. Sans cela, rien n'est envoyé. | RGPD, article 8 | à coder |
| R-ACC-04 | Google est le seul fournisseur proposé. Son ajout est un réglage, sans code serveur. | UC-10 | à régler ([`ExternalIdentity`](../../reference/configuration.md#externalidentity)) |
| R-ACC-05 | Un nouveau compte arrive là où UC-10 le dit, sans écran de bienvenue ([arrivées](besoin.md#où-lon-arrive)). | UC-10 | à coder |

RB-10-04 et RB-10-09, sur la confirmation avant migration, sont dans la feature local-mode.

## Mot de passe

| Règle | Énoncé | Source | État |
|---|---|---|---|
| RB-10-10 | Un compte créé avec Google n'a pas de mot de passe. Il s'en donne un premier par le lien de réinitialisation, reçu à son adresse prouvée. Google continue de fonctionner. | UC-10, US-10-03 | tenue par le template ([réinitialisation](../accounts.md#password-reset-and-email-change)) |
| RB-10-12 | Un lien de réinitialisation vaut 15 minutes. Dès qu'un mot de passe est changé, tous les liens déjà envoyés cessent de valoir. | US-10-04 | durée à régler, le reste tenu par le template |

Pour RB-10-12, le template donne une heure par défaut : régler `PasswordReset:TokenLifespan` sur
`00:15:00` ([réglage](../../reference/configuration.md#passwordreset)). Demander un nouveau lien n'annule pas
le précédent, qui expire seul. Un essai refusé, par exemple pour un mot de passe trop faible, n'use pas
le lien.

Le reste est dans le template : [politique de mot de passe et verrouillage](../../reference/configuration.md#identity),
[preuve d'identité](../authentication.md#re-authentication), [sessions](../authentication.md#sessions).

## Nom d'affichage

La future feature profiles possède ce nom. Le compte du template ne le connaît pas.

| Règle | Énoncé | Source | État |
|---|---|---|---|
| RB-10-14 | Son titulaire, et lui seul, change son nom quand il veut. | US-10-05 | à coder |
| RB-10-16 | Un compte a un seul nom, le même dans tous ses espaces. Un changement se voit partout dès la lecture suivante. | US-10-05 | à coder |
| R-ACC-06 | Le nom n'est pas vide et fait 100 caractères au plus, espaces de bord retirés. Deux comptes peuvent porter le même. | [Glossaire](../../reference/glossaire.md) | à coder |
| R-ACC-07 | Le nom est demandé après la création du compte. Avec Google, il est prérempli et se corrige. | UC-10 | à coder |
| R-ACC-08 | Aucune feature ne recopie le nom d'un compte : elle le demande à profiles au moment d'afficher. | RB-10-16 | à coder |
| R-ACC-09 | Le nom d'autrui ne se voit que dans un espace partagé avec lui. Aucune route ne donne le profil d'un autre compte. | [Accès aux espaces](../../architecture/acces-aux-espaces.md) | à coder |

À décider : ce que voient les autres si la personne ferme l'application avant d'avoir choisi son nom. La
proposition est de le redemander à la connexion suivante, avant tout autre écran.

## Suppression du compte

| Règle | Énoncé | Source | État |
|---|---|---|---|
| RB-10-17 | Avant la suppression, l'écran liste les espaces de la personne qui ont d'autres membres et demande de les régler. Le serveur ne bloque pas. | UC-10 E4 | à coder |
| RB-10-18 | La suppression est immédiate et définitive. Le compte et ses sessions disparaissent, puis chaque feature supprime ou rend anonymes ses données. | UC-10 A4 | compte et sessions : tenue par le template ([suppression](../accounts.md#deleting-an-account)) ; features : à coder |
| R-ACC-10 | La personne prouve son identité juste avant : mot de passe, code si elle a armé un second facteur, ou connexion de moins de cinq minutes avec Google. | UC-10 A4 | tenue par le template ([preuve d'identité](../authentication.md#re-authentication)) |
| R-ACC-11 | Un e-mail de confirmation part vers son adresse avant la suppression. Après, l'adresse n'existe plus. | RGPD, article 12 | à coder |
| R-ACC-12 | Dans les espaces des autres, le nom d'un compte supprimé devient « Compte supprimé ». | UC-10 A4 | à coder |
| R-ACC-13 | Chaque feature applique son effacement deux fois : à l'annonce de la suppression, puis par un balayage régulier qui rattrape une annonce perdue. | [ADR 0002](../../decisions/0002-events-after-commit-without-an-outbox.md) | mécanisme tenu par le template, une politique par feature à coder |
| R-ACC-14 | Aucun journal n'associe un compte à son adresse. | RGPD, article 17 | tenue par le template pour [le journal de sécurité](../accounts.md#the-security-log) ; une règle à suivre pour tout nouveau journal |

Ce que chaque feature efface est dans [le domaine](domaine.md#ce-que-chaque-feature-fait). Les durées de
conservation seront dans le dossier du projet.

À décider :

- **L'attestation avec Google** : où l'afficher, puisque la connexion Google peut créer un compte sans
  passer par le formulaire.
- **La preuve de l'attestation** : la garder ou non. Le template n'a pas de champ pour elle.
