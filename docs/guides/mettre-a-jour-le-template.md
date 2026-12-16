---
type: guide
title: Mettre à jour le template
description: Comment voir ce qu'une version plus récente du paquet qui a généré ce projet change ici, avant d'en prendre quoi que ce soit.
---

# Mettre à jour le template

## Quand

Une version plus récente de `CleanArch.WebApi.Templates`, le paquet qui a généré ce projet, est sortie, et vous
voulez savoir ce qu'elle change ici avant d'en prendre quoi que ce soit. `upgrade-report` répond : la commande
génère ce projet deux fois, depuis la version qu'enregistre `cleanarch.json` et depuis la plus récente, et
compare les deux générations aux fichiers d'ici. Elle n'écrit rien dans le projet ; ce qu'il faut prendre reste
votre décision, fichier par fichier.

## Étapes

Un projet généré avant l'existence de `dotnet cleanarch` n'a pas encore d'outil. L'ajouter à la version plus
récente, qui est la première à le publier : `dotnet new tool-manifest` là où `.config` ne contient aucun
manifeste, puis `dotnet tool install CleanArch.Cli --local --version <newer version>`. Là où le projet n'a pas
de `cleanarch.json`, lancer d'abord `dotnet cleanarch adopt`, qui l'écrit d'après les fichiers du projet ; le
rapport lit ensuite la version qu'il enregistre. Le lanceur de tâches que contient le projet et ses générateurs
sont ce que le rapport liste sous **Removed**, et ce qui remplace chaque tâche est dans
[l'outil du projet](../reference/cli.md).

1. Lire le rapport :

   ```bash
   dotnet cleanarch upgrade-report --keep <folder>                  # la dernière version stable
   dotnet cleanarch upgrade-report --keep <folder> --to <version>   # une version donnée, préversion comprise
   ```

   La commande installe le paquet aux deux versions depuis les sources NuGet que nomme la configuration NuGet de
   ce projet et de la machine, chacune dans un magasin de templates à elle, sous le dossier temporaire du
   système, qu'elle supprime en finissant. Seuls le nom du paquet et ses versions atteignent une source : aucun
   fichier du projet ne quitte la machine. `--source <path>` lit un fichier de paquet, ou un dossier de paquets,
   à la place des sources. `--keep <folder>` garde les deux générations, hors du projet, dans
   `<folder>/<version>` ; `--json <file>` y écrit aussi le rapport en JSON.

   Le rapport reste sur le .NET que construit ce projet, le `targetFramework` qu'enregistre `cleanarch.json` :
   la dernière version stable est la dernière qui le génère encore, et une version `--to` qui ne le génère plus
   est refusée. La majeure d'une version est le .NET le plus récent qu'elle génère ; elle génère une LTS, comme
   `net10.0`, jusqu'à la majeure de la LTS suivante, et une STS, comme `net11.0`, dans sa seule majeure. Passer
   à un autre .NET est une migration plutôt qu'une mise à niveau : aucun rapport ne la couvre. Générer donc un
   projet à la version plus récente dans un dossier à part et comparer à la main, comme le dit
   [la fin de cette page](#ce-que-compare-le-rapport) pour un projet sans `cleanarch.json`.
2. Lire les entrées du journal des changements que cite le rapport, celles qui séparent la version d'ici de la
   plus récente : une version mineure ou corrective se prend fichier par fichier, et une version majeure change
   quelque chose dont l'adoption demande un travail à la main, que dit son entrée. Une majeure peut cesser de
   générer le .NET de ce projet, et le rapport reste alors sur la dernière version qui le fait.
3. Prendre les décisions qu'il liste en premier : une option qu'une version a et que l'autre n'a pas, une valeur
   ou une valeur par défaut qui a changé. Une option renommée se lit comme une retirée et une ajoutée : le
   rapport ne suppose jamais que deux options sont la même. Un réglage que la version du projet livre dans un
   fichier appsettings, que la version plus récente n'a plus et que le fichier d'ici définit encore, est listé
   avec son fichier, et l'entrée du journal des changements dit ce qui le remplace. Une clé que le fichier plus
   récent abandonne alors que la référence de configuration plus récente la documente encore est toujours lue,
   sa valeur par défaut se trouvant désormais dans la classe d'options, et n'est pas listée. Le rapport ne lit
   que ces fichiers : une valeur définie dans l'environnement ou dans un déploiement est à chercher par vous.
4. Copier chaque fichier listé sous **Take** depuis `<folder>/<newer version>/<path>` : la version plus récente
   l'a changé, et pas ce projet.
5. Fusionner à la main chaque fichier listé sous **Merge**, d'après le diff qui clôt le rapport :

   ```bash
   git merge-file <path> <folder>/<project version>/<path> <folder>/<newer version>/<path>
   ```

   le fusionne à trois voies et marque chaque conflit. Une note dit pourquoi un fichier est là alors que ce
   projet ne l'a pas changé lui-même : bootstrap ou un scaffold le modifie, ou bien le raccordement d'une partie
   ajoutée depuis.
6. Ajouter chaque fichier listé sous **Added**, et supprimer chacun de ceux listés sous **Removed**, sauf si la
   note dit que ce projet se l'est approprié.
7. Lire **Changed scaffold descriptors** : la CLI du framework crée désormais cette partie autrement, et celle
   d'ici est déjà créée. Prendre donc à la main ce qu'apporte le nouveau descripteur. Lire aussi **Generated
   features that carry code the generator no longer writes** : cette partie nomme, d'après `.feature-manifest/`,
   les fichiers d'une feature générée qui peuvent perdre du code, et ce qui le remplace.
8. Mettre `template.version` dans `cleanarch.json` à la version plus récente, puis épingler l'outil du projet à
   cette version avec `dotnet tool update CleanArch.Cli --local --version <newer version>`.
9. Lancer avec `--dry-run` chaque générateur dont ce projet a copié les templates de code sous
   `code-templates/` : une copie dont l'outil plus récent a changé le template avertit, par un message qui
   commence par `warning: `, et écrit toujours depuis la copie. Prendre le changement de l'outil en copiant de
   nouveau le template et en y fusionnant le texte de ce projet avec `git merge-file`, depuis la copie intacte
   committée avant sa modification, comme le montre
   [changer le code généré](changer-le-code-genere.md#quand-loutil-change-un-template).
10. Lancer `dotnet cleanarch format`, qui ordonne les directives using comme l'a fait bootstrap, puis
    `dotnet cleanarch verify`.

## Un projet dont les dossiers racine ont une majuscule

Les dossiers racine sont `src`, `tests` et `tools` ; un projet généré depuis une version 1.x les a sous la forme
`Src`, `Tests` et `Tools`. Le rapport associe un fichier placé sous l'un d'eux au même fichier sous son nom en
minuscules : il classe donc chaque fichier comme d'habitude et le nomme tel que ce projet le contient, le diff
de chaque génération étant au chemin propre à cette génération. Déplacer les dossiers dans un commit à part,
chacun en deux temps, car un système de fichiers qui ignore la casse ignore un renommage qui ne change que la
casse :

```bash
git mv Src src-tmp && git mv src-tmp src
git mv Tests tests-tmp && git mv tests-tmp tests
git mv Tools tools-tmp && git mv tools-tmp tools
```

Réécrire ensuite chaque chemin qui les nomme encore, que liste `git grep -nE '(^|[^A-Za-z])(Src|Tests|Tools)/'`,
avec la casse d'avant 2.0.0, dans la solution, les fichiers de projet, les Dockerfiles, `.dockerignore`, les
workflows et les pages, et vérifier le déplacement avec `dotnet build`.

## Une feature générée avant la mise en commun des paginateurs et des trackers

Une feature que `add feature` a écrite avant la mise en commun de la pagination, du vidage du tracker et de la
table d'identité du repository garde ses propres copies, et elles continuent de marcher tant que le projet garde
son `AggregateTracker.cs`. Le rapport les nomme sous **Generated features that carry code the generator no
longer writes**. Il lit `.feature-manifest/`, car les générations qu'il compare ne contiennent aucune feature de
ce projet, et liste chaque fichier enregistré par un manifeste qui contient encore l'ancienne interface de
tracker, `FlushTo`, le `LoadOrTrack` du repository, la table de tri ou les méthodes de page, ou la page
d'identifiants de propriétaires que lisait le balayage des comptes, quand la cible livre ce qui les remplace.
Chaque ligne dit ce qui le remplace, et si le changement est obligatoire une fois un fichier plus récent pris ou
s'il ne fait que raccourcir la feature, comme `add feature` l'écrit désormais. Le rapport n'en réécrit aucun :

- `Rows/Tracking/<Feature>Tracker.cs` : passer la fonction d'écriture du mapper en second argument du
  constructeur, `(record => record.Version, mapper.WriteTo)`, et supprimer son `FlushTo`, sauf s'il écrit
  quelque chose que `WriteTo` n'écrit pas. Ce changement est obligatoire une fois le nouvel
  `AggregateTracker.cs` en place.
- `Rows/Tracking/I<Feature>Tracker.cs` : le supprimer, et nommer à sa place
  `IAggregateTracker<<Feature>, <Feature>Record>` dans le repository, et dans `PersistenceModule.cs` tant que le
  module enregistre encore le tracker par son nom plutôt que
  [par convention](#un-projet-qui-enregistre-chaque-feature-par-son-nom).
- `Access/Repositories/<Feature>Repository.cs` : dériver de `AggregateRepository<<Feature>, <Feature>Record>`,
  en lui passant le tracker, `mapper.ToAggregate` et `record => record.Id`, et supprimer son `LoadOrTrack`.
- `Access/Queries/<Feature>SortMap.cs` et `<Feature>Queries.cs` : remplacer la table par une `SortTable`, une
  ligne par champ triable, et les deux méthodes de page par `ToPageAsync`, comme le montrent
  [les mécanismes partagés](../architecture/mecanismes-partages.md#pagination).
- `Common/Queries/OwnerIdPage.cs` dans le projet de persistance : le supprimer. Ce changement est obligatoire
  une fois le nouveau `Common/Queries/Pages.cs` en place, dont `ToOwnerIdPageAsync` a la même signature dans le
  même espace de noms : le build trouverait l'appel ambigu.

## Un agrégat généré avec un paramètre par champ

Un agrégat que `add feature` a écrit auparavant prend un paramètre par champ dans son constructeur, `Create`,
`Rehydrate` et `Update`. À partir de huit paramètres, l'analyseur Sonar qu'apporte le nouveau
`Directory.Build.props` fait échouer le build sur S107 : le rapport nomme donc chacun de ces agrégats sous
**Generated features that carry code the generator no longer writes**, comme un changement obligatoire une fois
ce fichier en place. `add feature` écrit désormais les champs en un seul record ; réécrire la feature de la même
façon :

- `Model/Entities/<Feature>Content.cs`, à côté de l'agrégat : un record positionnel des champs, dans leur ordre
  et avec leurs types.
- `Model/Entities/<Feature>.cs` : le constructeur, `Create`, `Rehydrate` et `Update` prennent un
  `<Feature>Content content` à la place des champs. `Create` et `Update` le passent par un `Checked` privé, qui
  renvoie un nouveau contenu fait du résultat du `Require<Field>` de chaque champ, ou de sa valeur quand il n'a
  pas de règle ; `Rehydrate` le remet au constructeur sans contrôle.
- Les handlers de création et de mise à jour construisent le record depuis la commande, le `ToAggregate` du
  mapper depuis la ligne, et les tests de l'agrégat et du mapper depuis leurs exemples.

Un agrégat qui a moins de champs se construit tel quel, mais `add field` compare chaque membre à ce qu'écrit
aujourd'hui `add feature` et refuse, comme modifié à la main, chacun de ceux encore écrits à l'ancienne manière.

## Une feature générée avant que le contexte ne balaie son assembly

`AppDbContext` applique désormais chaque configuration de son assembly par un balayage et ne déclare aucun set
ni aucun schéma de feature. Une feature que `add feature` a écrite auparavant garde ses lignes dans le contexte,
et marche tant que le projet garde son `AppDbContext.cs` ; le rapport ne la nomme pas. Prendre le nouveau
`AppDbContext.cs` demande trois changements à chacune de ces features :

- `Rows/Configurations/<Feature>RecordConfiguration.cs` : déclarer `internal const string Schema = "<schema>";`,
  la valeur que déclarait le contexte, et passer `Schema` à `ToTable` ; son test dans `Persistence.UnitTests`
  nomme `<Feature>RecordConfiguration.Schema`.
- `Access/Queries/<Feature>Queries.cs`, `Access/Repositories/<Feature>Repository.cs` et
  `Access/Stores/<Feature>Store.cs`, selon ceux qu'elle a : lire `context.Set<<Feature>Record>()` là où ils
  lisent `context.<Features>`.
- `TestDatabase` dans les tests d'intégration, et le test d'anonymisation ou d'effacement de l'auteur de la
  feature si elle en a un : écrire le schéma en littéral, `"<schema>"`, là où ils nomment
  `AppDbContext.<Features>Schema`.

Son manifeste reste tel quel : `remove feature` défait les lignes du contexte qu'il enregistre tant qu'elles
sont encore là, et y lit le schéma de la feature. Le nouvel `add feature` refuse un contexte qui ne balaie pas,
car la feature qu'il écrit n'atteindrait jamais le modèle.

## Un projet qui enregistre chaque feature par son nom

Un projet généré avant
[l'enregistrement par convention](../architecture/couches-et-projets.md#enregistrement-par-convention) nomme
chaque feature dans ses modules et dans chaque host, et continue de marcher tant qu'il garde ces fichiers.
Prendre le nouvel `ApplicationModule.cs`, un module d'infrastructure plus récent ou la composition plus récente
d'un host emporte la convention avec lui, et ces lignes partent alors :

| Fichier | Lignes à supprimer | Ce qui les enregistre désormais |
|---|---|---|
| `ApplicationModule.cs` | chaque méthode `Add<Feature>()`, l'aide `AddFeature`, chaque ligne `AddDomainEventConsumer` | `AddApplicationModule(configuration)`, qui se termine par `AddFeatureServices` et garde les réglages qu'il lie |
| le `<Host>Composition.cs` de chaque host | chaque ligne `services.Add<Feature>()`, `AddPurgeExpiredIdempotencyKeys`, `AddOrphanedUserDataSweep`, `AddExternalIdentity` | un seul `services.AddApplicationModule(configuration)` |
| chaque module d'infrastructure | chaque `TryAddScoped` ou `AddScoped` d'une classe d'un dossier d'adaptateurs, chaque ligne `AddScopedTracker`, une méthode qu'elles laissent vide comme `AddExternalIdentityPersistence` | `return services.AddAdapters(typeof(<Capability>Module).Assembly);`, la dernière ligne du module |
| `BackgroundJobsModule.cs` | chaque appel `Add<Feature>Jobs(configuration)` | `AddBackgroundJobs`, qui trouve chaque classe `IFeatureJobs` de son host |

Chaque méthode `Add<Feature>Jobs` d'un host devient un fichier `<Feature>Jobs.cs` qui contient une classe
`internal sealed` implémentant `IFeatureJobs`, dont `Add` reprend le corps de la méthode, comme le montre
`MaintenanceJobs.cs` ; le fichier d'extension part une fois qu'il ne contient plus rien d'autre. Une ligne
oubliée ne coûte rien pour un adaptateur, dont la convention saute alors le port, et enregistre deux fois un
consommateur ou une politique d'effacement, ce que compte `SeveralImplementationsTests` : supprimer celles-là
d'abord. Un adaptateur que le projet garde dans un dossier hors du tableau de la convention reste enregistré par
sa propre ligne.

Une feature que `add feature` a écrite auparavant a ses enregistrements notés dans son manifeste. Supprimer en
entier chaque bloc noté : `remove feature` lit un bloc disparu comme défait, et refuse un bloc laissé en partie.
Les nouveaux `add feature` et `add event` refusent un module qui n'enregistre pas par convention, car ce qu'ils
écrivent ne serait jamais enregistré. Une copie de `OrphanedUserDataSweepJobsExtensions.cs.txt` sous
`code-templates/add-feature` ne nomme plus aucun template : copier de nouveau `OrphanedUserDataSweepJobs.cs.txt`
et y reporter les changements de la copie.

Les templates de code de `add event` et de `add setting` ne prennent plus d'indicateur `configured`, car chaque
test qu'ils écrivent compose la couche application par `AddApplicationModule` : une copie qui nomme l'indicateur
est refusée. Copier donc de nouveau le template et y reporter les changements de la copie.

## Un projet qui définit les anciennes clés d'e-mail

Un projet généré avant le déplacement des clés SMTP sous `Email:Smtp`, et de la section Postmark sous `Email`,
définit les anciennes clés. Son host s'arrête au démarrage et nomme la clé qui remplace chacune de celles qu'il
trouve encore. Renommer chacune, dans les fichiers appsettings, l'environnement et le déploiement :

| Ancienne clé | Nouvelle clé | Variable d'environnement |
|---|---|---|
| `Email:Host` | `Email:Smtp:Host` | `Email__Smtp__Host` |
| `Email:Port` | `Email:Smtp:Port` | `Email__Smtp__Port` |
| `Email:Security` | `Email:Smtp:Security` | `Email__Smtp__Security` |
| `Email:UserName` | `Email:Smtp:UserName` | `Email__Smtp__UserName` |
| `Email:Password` | `Email:Smtp:Password` | `Email__Smtp__Password` |
| `Email:AllowInsecureTransport` | `Email:Smtp:AllowInsecureTransport` | `Email__Smtp__AllowInsecureTransport` |
| `Postmark:ServerToken` | `Email:Postmark:ServerToken` | `Email__Postmark__ServerToken` |
| `Postmark:ApiBaseUrl` | `Email:Postmark:ApiBaseUrl` | `Email__Postmark__ApiBaseUrl` |
| `Postmark:MessageStream` | `Email:Postmark:MessageStream` | `Email__Postmark__MessageStream` |

Le rapport liste les anciennes clés qu'un fichier appsettings d'ici définit encore ; une valeur définie dans
l'environnement ou dans un déploiement est à chercher par vous.

## Un projet qui confirme les adresses par un lien envoyé par e-mail

Un projet généré avant le code d'inscription crée un compte quand une adresse s'inscrit, et confirme l'adresse
quand son titulaire ouvre un lien reçu par e-mail. La version plus récente ne crée aucun compte tant que l'adresse
n'a pas prouvé un code qui lui est envoyé
([inscription](../features/comptes.md#inscription-et-confirmation-de-ladresse-e-mail)). Un projet généré avant elle
devrait la prendre, et faire à la main ce que le rapport ne peut pas faire :

1. Écrire la migration du contexte d'identité pour les inscriptions en attente avec
   `dotnet cleanarch migrations add <Name> --context auth`, puis l'appliquer comme toute autre.
2. Lancer `dotnet cleanarch openapi` : `register` répond un `registrationId`, `register/verify` et
   `register/resend` s'y ajoutent, et les clients écrits depuis la référence suivent.
3. Supprimer les sections `EmailConfirmation` et `IdentityTokens` des fichiers appsettings, et leurs clés de
   l'environnement et du déploiement, `CONFIRM_EMAIL_URL` sous Compose comprise : plus rien ne les lit. La
   nouvelle section `Registration` n'a besoin d'aucune valeur.
4. Remplacer la page `/confirm-email` d'un front par une étape de sa page d'inscription qui demande le code reçu
   par e-mail, comme le dit [le contrat des pages](../features/comptes.md#les-pages-quouvrent-les-liens-des-e-mails) :
   `register/verify` prend le code avec le `registrationId` et connecte le compte.

Un lien envoyé avant la mise à niveau n'ouvre plus rien : `confirm-email` et `resend-confirmation-email`
répondent `410` `auth.emailConfirmation.retired`, et son titulaire s'inscrit de nouveau. Un compte dont
l'adresse n'a jamais été confirmée ne peut plus l'être non plus. La passe de maintenance supprime chacun de ces
comptes à son premier passage, quels que soient son âge et ses connexions externes, comme le fait la suppression
par un administrateur, et une inscription vérifiée ou une connexion externe à son adresse le remplace.
`Jobs:Maintenance:PurgeUnconfirmedAccountsEnabled` à `false` les garde.
`DELETE /api/v1/maintenance/accounts/unconfirmed` les supprime aussitôt.

Les comptes déjà confirmés restent tels quels. Les passer en revue, et envisager de demander à leurs titulaires
de vérifier leurs sessions et leurs méthodes de connexion, et de réinitialiser leur mot de passe par
`forgot-password` si quelque chose leur y semble inconnu.

## Ce que compare le rapport

- **Les fichiers qu'écrivent bootstrap ou la CLI d'un framework ne sont pas comparés.** Les migrations et,
  partout où ce projet en a, une référence OpenAPI, les clients écrits depuis elle, un lockfile web et les
  fichiers qu'un scaffold crée d'après son descripteur n'existent dans aucune génération brute. Le rapport les
  liste à part, avec la commande qui les écrit. Un fichier que bootstrap modifie, comme
  `.config/dotnet-tools.json`, n'est jamais proposé à prendre tel quel.
- **Ce qui n'est pas une différence.** Les fins de ligne et une marque d'ordre des octets en tête, que règlent
  `.gitattributes` et l'éditeur ; l'ordre des directives using d'un fichier C#, que fixe bootstrap ; les GUID
  que `dotnet new` tire pour les entrées d'une solution, lus comme les entrées qu'ils nomment ; et ceux qu'il
  tire pour les `guids` que déclare un template, comme le `UserSecretsId` de chaque host : un GUID qu'aucun des
  deux paquets ne contient est lu comme tiré, donc un GUID que le template écrit tel quel compte encore.
- **Une solution dans l'autre format.** Un projet généré avec un `.sln` le voit sous Removed et le `.slnx` sous
  Added, car la version plus récente écrit la solution en `.slnx`
  ([le fichier de projet](../reference/organisation-du-projet.md#le-fichier-du-projet)). Ne prendre ni l'un ni l'autre comme
  listé : lancer `dotnet sln <Name>.sln migrate`, qui écrit le `.slnx` d'après les projets que contient la
  solution de ce projet, ceux des scaffolds compris, puis supprimer le `.sln`.
- **Les parties ajoutées depuis.** La génération prend les hosts sous les noms qu'elle leur donne et la première
  application web ; chaque autre application, paquet et host rejoue son template d'élément, dans l'ordre
  qu'enregistre `cleanarch.json`, avec les valeurs par défaut de ce que le fichier n'enregistre pas : une
  application est rejouée sur son `port` enregistré, ou sur celui par défaut de son framework quand le fichier
  n'en enregistre aucun, et une application enregistrée sans port est un fichier à compléter à la main, avec le
  numéro que son `src/Web/apps/<App>/compose.yml` donne à `WEB_<NAME>_HOST_PORT`, comme le demande
  `ProjectFileTests`. Leurs raccordements ne sont pas rejoués, donc un fichier que modifie un raccordement se
  lit sous Merge, avec une note.
- **Les templates de code appartiennent à ce projet.** Les fichiers sous `code-templates/` ne sont dans aucune
  des deux générations : le rapport les compte donc avec les fichiers propres au projet et n'en compare aucun.
  Les templates dont ils sont copiés viennent avec l'outil, que l'étape 8 met à jour, et les générateurs
  avertissent d'une copie dont le template a changé.
- **Rien de ce que contient un paquet ne s'exécute.** Une version dont les templates déclarent une action
  postérieure autre que l'affichage d'instructions est refusée, et de même une valeur qu'enregistre
  `cleanarch.json` et que la version plus récente n'offre plus : les deux vous laissent la comparaison.

Un projet sans `cleanarch.json` n'a aucun enregistrement d'où se régénérer : générer un projet depuis la version
plus récente, sous le même nom et avec les mêmes options, dans un dossier à part, et comparer à la main.

## Vérifier

`dotnet cleanarch verify` passe, et `dotnet cleanarch upgrade-report` dit qu'aucune version stable plus récente
que celle qu'enregistre `cleanarch.json` ne génère encore le .NET de ce projet.

## Annuler

Rien à annuler : le rapport n'écrit rien dans le projet. Ce que vous en avez pris, git le reprend.
