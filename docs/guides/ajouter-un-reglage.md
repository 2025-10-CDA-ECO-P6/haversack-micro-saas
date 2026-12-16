---
type: guide
title: Ajouter un réglage
description: Comment ajouter un réglage que choisit un déploiement, lié depuis sa propre section et vérifié avant que le host ne serve quoi que ce soit.
---

# Ajouter un réglage

## Quand

Une feature a besoin d'une valeur que choisit un déploiement : une limite, un intervalle, un interrupteur. À la fin,
la valeur est liée depuis sa propre section, vérifiée avant que le host ne serve quoi que ce soit, lue là où vit la
règle, et listée dans [la référence de la configuration](../reference/configuration.md).

Une règle qui vaut quel que soit le déploiement n'est pas un réglage : elle reste un invariant du modèle, avec son
test du domaine. Un réglage qui borne une requête est lu par le validateur de la commande, donc une requête qui le
dépasse répond `400` ; un réglage qui façonne le travail est lu par le use case.

## La commande

```bash
dotnet cleanarch add setting <Features> <Section> --keys "<Key>:<type>(<min>..<max>)=<default>, <Key>:<type>"
```

`<Features>` est une feature qu'un host enregistre, et `<Section>` le nom de la nouvelle section, sans `Options`.
`--keys` liste une entrée par clé, avec un type pris dans un ensemble fermé, pour qu'aucune clé ne soit écrite sans
sa règle :

| Type | S'écrit | Le validateur refuse |
|---|---|---|
| `int`, `long` | `MaxItems:int(1..100)=10` | une valeur hors des bornes ; la valeur par défaut est entre elles |
| `duration` | `Interval:duration(00:00:01..01:00:00)=00:05:00` | un `TimeSpan` en secondes entières hors des bornes |
| `bool` | `Strict:bool=true` | rien : un booléen n'a pas de valeur invalide, donc une section porte au moins une autre clé |
| `string` | `Label:string(1..20)=main`, ou `Owner:string(3..40)` | une longueur hors de l'intervalle ; sans valeur par défaut, la clé est obligatoire et son minimum est 1 |
| `secret` | `ApiKey:secret` | une valeur vide ou faite d'espaces : la clé est obligatoire et n'a pas de valeur par défaut |

Un nombre, une durée ou un booléen porte sa valeur par défaut, que la classe contient : un nombre absent ne se
distingue pas de `0`. Seule une clé obligatoire arrête le host quand sa valeur manque, et c'est la seule que
contienne `appsettings.json`, vide ; une clé qui a une valeur par défaut reste hors du fichier, comme l'exige
`AppsettingsDefaultsTests`.

Elle écrit les étapes 1 à 3, 5, 6 et 7 ci-dessous, ou rien : chaque fichier est calculé en mémoire et chaque ancre
vérifiée avant la première écriture, et une ancre absente nomme la modification et arrête avec un code de sortie non
nul. Une section qui existe déjà est refusée, donc lancer la commande deux fois ne duplique jamais rien. `--dry-run`
affiche ce qu'elle écrirait et n'écrit rien. Elle écrit la classe d'options, son validateur et leurs tests à partir
de templates de code, les copies de ce projet là où il en a, comme le disent
[les templates de add setting](changer-le-code-genere.md#les-templates-de-add-setting).

- La classe d'options et son validateur dans `Features/<Features>/Configuration/Options/`, et le test des bornes de
  chaque clé et du refus au démarrage, à côté des autres tests de la feature.
- L'enregistrement dans `AddApplicationModule`, lié depuis la configuration qu'elle prend.
- Pour une clé obligatoire, la section dans le `appsettings.json` de chaque host qui compose la couche application,
  avec cette clé vide.
- Le tableau de la section dans [la référence de la configuration](../reference/configuration.md), avec les bornes en
  notes, sous le groupe qui porte le nom de la feature.
- Le mot de dossier `Configuration/Options` dans `LayoutConventionTests`, quand le projet ne l'a pas.
- Pour une clé obligatoire, sa valeur dans `ValidSettings` de `HostComposition`, pour que les tests d'architecture
  composent toujours chaque host, et sa variable dans `docker-compose.yml` et `.env.example`, vide : Compose refuse
  de démarrer tant qu'elle n'est pas renseignée. Un secret n'a jamais de valeur dans un fichier suivi par git.

Ce qui reste à faire à la main : l'étape 4, la traduction en français des lignes écrites dans la référence de la
configuration, la phrase qui dit dans chaque cellule Notes ce que la clé change, la valeur du secret dans `dotnet
user-secrets` ou dans l'environnement, et une valeur pour tout test qui démarre un host.

Là où le `ApplicationModule` du projet ne contient pas de `AddApplicationModule`, suivre les étapes à la main.

## Les étapes à la main

`<Section>` est le nom de la section, `<Features>` le dossier de la feature.

1. Écrire `<Section>Options` dans
   `src/Application/H.Application/Features/<Features>/Configuration/Options/`, avec
   `public const string SectionName = "<Section>";` et une propriété `{ get; set; }` par clé, dont la valeur par
   défaut est celle qu'obtient un déploiement. `ExternalKeyTests` refuse un nom de section qui n'est pas le nom du
   type sans `Options` ; si `LayoutConventionTests` refuse le dossier, y ajouter `Configuration/Options` au
   vocabulaire de ce projet.
2. Écrire à côté `<Section>OptionsValidator : IValidateOptions<<Section>Options>`, qui échoue avec un message
   nommant la clé, comme le fait `IdempotencyPurgeOptions` :
   `'<Section>:<Key>' must be between 1 and 100000.`
3. Enregistrer les deux dans `AddApplicationModule` de `ApplicationModule`, après ses gardes :

   ```csharp
   services.AddOptions<<Section>Options>()
       .Bind(configuration.GetSection(<Section>Options.SectionName))
       .ValidateOnStart();
   services.TryAddEnumerable(
       ServiceDescriptor.Singleton<IValidateOptions<<Section>Options>, <Section>OptionsValidator>());
   ```

   Chaque host qui compose la couche application lie et valide alors la section.
4. Injecter `IOptions<<Section>Options>` dans le validateur ou le use case qui applique la règle.
5. Ajouter un titre `` ### `<Section>` `` sous son groupe dans
   [la référence de la configuration](../reference/configuration.md), avec un tableau
   `| Key | Type | Default | Notes |` et une ligne par clé : les bornes que tient le validateur, puis ce que la clé
   change. `ConfigurationSurfaceTests` échoue tant que chaque clé liée n'a pas sa ligne, et tant qu'une ligne nomme
   une clé qu'aucune classe d'options ne lie.
6. Écrire une clé obligatoire dans `src/Presentation/H.Api/appsettings.json`, vide, pour qu'un déploiement la
   fournisse ; laisser hors du fichier une clé qui a une valeur par défaut, puisque `AppsettingsDefaultsTests` refuse
   une valeur que la classe d'options donne déjà. Pour la pile Compose, associer `<Section>__<Key>` à une variable
   dans l'`environment` de l'API, dans `docker-compose.yml`, et ajouter cette variable à `.env.example` sous une
   ligne `#` qui dit ce qu'elle gouverne.
   Une valeur par défaut écrite dans `docker-compose.yml` est la valeur que le host lit en Development, depuis son
   `appsettings.Development.json` ou sinon sa classe d'options, pour qu'un host lancé seul, sous Compose ou sous
   l'app host se comporte de la même façon. `ConfigurationSurfaceTests` échoue aussi tant qu'une clé livrée dans un
   fichier `appsettings` ou posée par Compose ou `.env.example` n'a pas de ligne dans la référence.
7. Tester le validateur à ses bornes, chaque refus à côté de la valeur qui passe, et tester que composer la feature
   avec la clé hors des bornes fait lever `OptionsValidationException` à `IStartupValidator.Validate()`.
   [Les tests](tester.md#règles-de-la-maison) donnent les règles.

## Vérifier

`dotnet test --project tests/Architecture/H.Architecture.Tests` passe, ainsi que le test de l'étape 7, qui appelle
`IStartupValidator.Validate()` sans base de données. Une API démarrée ne prouve la même chose que si la base de la
pile Compose tourne : en Development, elle applique les migrations avant de valider les options, donc sans base la
migration l'arrête, quoi que contienne la clé. Quand la base tourne,
`<Section>__<Key>=0 dotnet cleanarch run` s'arrête avant de servir et nomme `<Section>:<Key>`.

## Annuler

Supprimer la classe d'options et son validateur, leurs tests, l'enregistrement et le paramètre `IConfiguration` qu'il
a apporté, la section dans la référence de la configuration, et toute clé dans `appsettings.json`,
`docker-compose.yml`, `.env.example` et `ValidSettings` de `HostComposition`.
