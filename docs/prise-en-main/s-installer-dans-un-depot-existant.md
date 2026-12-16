---
type: guide
title: S'installer dans un dépôt existant
description: Comment faire de ce projet un dépôt à part, ou le déplacer dans un dépôt qui a déjà un historique.
---

# S'installer dans un dépôt existant

Ce projet peut devenir un dépôt à part, ou entrer dans un dépôt qui a déjà un historique. Le faire
une fois, juste après la génération et le bootstrap.

## À la racine ou dans un sous-dossier

| Forme | Ce qu'il faut faire | Ce que cela coûte |
|---|---|---|
| À la racine | l'arborescence devient le dépôt ; fusionner à la main ce que les deux ont déjà | rien pour l'outillage : chaque commande et chaque barrière suppose que la solution se trouve à la racine du dépôt |
| Dans un sous-dossier, comme `services/api/` | y copier l'arborescence ; le dépôt d'accueil garde ses propres fichiers racine | le `global.json` du dépôt d'accueil apprend le lanceur de tests ; les workflows vont à la racine git |

Choisir la racine, sauf si le dépôt doit contenir plus que ce service. À la racine, les fichiers à fusionner
sont ceux qu'un dépôt d'accueil a sans doute déjà : `README.md`, `.gitignore`, `global.json`,
`Directory.Build.props`, `Directory.Packages.props` et `.editorconfig`.

Trois faits décident de la forme en sous-dossier :

- `dotnet cleanarch` trouve la racine du dépôt en remontant jusqu'à `cleanarch.json` : chaque commande
  marche donc telle quelle depuis le sous-dossier.
- MSBuild s'arrête au `Directory.Build.props` et au `Directory.Packages.props` les plus proches, et
  `.editorconfig` déclare `root = true` : les fichiers racine du dépôt d'accueil n'atteignent pas ces projets, et
  ceux-ci n'atteignent pas ceux du dépôt d'accueil.
- GitHub ne lit les workflows que dans `.github/workflows`, à la racine git.

## Dans un sous-dossier, étape par étape

1. Copier l'arborescence, bootstrap fait et committé, dans le sous-dossier :

   ```bash
   mkdir -p <host-repo>/services/api
   cp -a <this-project>/. <host-repo>/services/api/
   ```

2. Ajouter le lanceur de tests au `global.json` racine du dépôt d'accueil. `dotnet` cherche `global.json` en
   remontant depuis l'endroit où il s'exécute : sans cela, des tests lancés à la racine du dépôt d'accueil échouent
   sur chaque projet de test avec « Testing with VSTest target is no longer supported » :

   ```json
   {
     "test": { "runner": "Microsoft.Testing.Platform" }
   }
   ```

3. Déplacer les workflows à la racine git, en les renommant si le dépôt d'accueil a les siens :

   ```bash
   mv services/api/.github/workflows/ci.yml      .github/workflows/api-ci.yml
   mv services/api/.github/workflows/codeql.yml  .github/workflows/api-codeql.yml
   mv services/api/.github/workflows/release.yml .github/workflows/api-release.yml
   ```

   Déplacer `web.yml` de la même façon.

   Un workflow s'exécute depuis la racine git : préfixer donc du sous-dossier chaque chemin que nomment ses étapes
   (la solution, `.config/dotnet-tools.json`, `coverage.minimum`, `global.json`).

4. Fusionner `.github/dependabot.yml` dans celui du dépôt d'accueil, à la racine git, en préfixant du sous-dossier
   chaque `directory` et chaque entrée de `directories`. Dependabot ne lit que ce fichier-là.

5. Garder Compose dans le sous-dossier. Ses contextes de build sont relatifs au fichier Compose, donc rien
   n'est à réorienter ; copier `.env.example` en `.env` à côté de lui.

## Vérifier

Depuis le sous-dossier :

```bash
dotnet cleanarch verify
docker compose config -q
```

Puis, depuis la racine du dépôt d'accueil, `dotnet test --solution services/api/Haversack.slnx` prouve que le
lanceur a bien atteint le `global.json` du dépôt d'accueil.

`coverage.minimum` contient le plancher mesuré sur les tests de ce projet. Il reste juste le
premier jour ; le remesurer une fois que votre propre code arrive, comme l'expliquent
[les tests](../guides/tester.md#couverture).
