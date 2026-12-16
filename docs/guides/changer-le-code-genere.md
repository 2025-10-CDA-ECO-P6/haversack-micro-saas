---
type: guide
title: Changer le code généré
description: Comment ce projet change le code qu'écrit un générateur, par des templates de code à lui.
---

# Changer le code généré

## Quand

Chaque feature qu'écrit `add feature` devrait porter quelque chose que le code de l'outil n'a pas : un attribut sur
chaque enregistrement, un en-tête, le test d'une règle de la maison, une autre disposition d'une classe. Le réécrire à
la main après chaque exécution est le changement que ce guide remplace. À la fin, `add feature` et `add field`
écrivent ces fichiers à partir de templates de code que ce projet détient et modifie, et tous les autres fichiers
comme avant.
`add use-case`, `add event` et `add setting` prennent des templates de code de la même façon, chacun dans son propre
dossier.

## Étapes

1. Lister les templates de code du générateur, c'est-à-dire le chemin à partir duquel chaque fichier est écrit :

   ```bash
   dotnet cleanarch templates copy add-feature --dry-run
   ```

   Chacun se trouve à son chemin dans la feature de référence, `Placeholders`, de type `Placeholder`, avec `.txt` à la
   fin : celui du contrôleur est le template qui finit par `PlaceholdersController.cs.txt`.

2. Copier ceux à changer, par leur chemin ou par la fin de celui-ci après un `/` ; sans nom, la commande les copie
   tous :

   ```bash
   dotnet cleanarch templates copy add-feature PlaceholdersController.cs PlaceholderRecord.cs
   ```

   Chaque copie arrive dans `code-templates/<generator>/<reference path>.txt`, et `code-templates/manifest.json`
   consigne la version de l'outil dont elle vient et le SHA-256 de ce texte. La commande n'écrase jamais un fichier :
   un template déjà copié est listé comme gardé.

3. Committer les copies intactes, puis les modifier dans le langage décrit [plus bas](#le-langage). Le premier commit
   est la base dont une fusion ultérieure a besoin, comme le dit
   [prendre le changement de l'outil](#quand-loutil-change-un-template).

4. Lancer le générateur, d'abord avec `--dry-run` :

   ```bash
   dotnet cleanarch add feature <Features> <Feature> --access shared --dry-run
   ```

   Il écrit chaque fichier à partir de la copie de ce projet quand il y en a une, et du texte de l'outil sinon. Une
   copie laissée telle que copiée écrit les mêmes octets que le texte de l'outil.

Une équipe qui veut que chaque fichier d'un générateur vienne de son propre texte les copie tous ; celle qui veut
changer un seul fichier copie celui-là, et les autres suivent l'outil de version en version.

## Ce qu'une copie change

Une copie change le texte d'un fichier, ou d'un rapport, et rien d'autre :

| Une copie décide | L'outil décide |
|---|---|
| le texte du fichier qu'elle écrit : ses `using`, ses membres, ses attributs, ses commentaires, ses tests | quels fichiers une génération écrit, leurs chemins et leurs noms |
| quelles lignes chaque option garde, par ses directives | les options, leurs valeurs par défaut et leurs refus |
| comment s'écrivent les champs, les paramètres ou les clés, par ses blocs | leur grammaire et le code que contient chaque jeton |
| | les modifications des fichiers qu'aucun template n'écrit : les pages de référence, les listes fermées, les index de pages |
| le texte du rapport, par ses directives et ses jetons | les faits qu'il rapporte, et les refus, les avertissements et les étapes d'une exécution |
| | la page de la feature, écrite à partir de `docs/_page-templates/feature.md` |

Les modifications vont dans des fichiers qu'aucun template n'écrit, donc une copie ne peut pas les déplacer ; une
copie qui renomme un type ou un espace de noms qu'une modification nomme casse le build suivant, qui nomme la ligne.

## Le langage

Une copie est le C# de la feature de référence avec quatre ajouts, lus dans cet ordre : les directives, les noms de
référence, les blocs et les jetons. Le texte en dehors d'eux est écrit tel quel.

### Directives

Une ligne dont les premiers caractères non blancs sont `#if <condition>`, `#elif <condition>`, `#else` ou `#endif`
garde ou retire les lignes jusqu'à la directive suivante, et est elle-même retirée ; `#else` et `#endif` ne prennent
rien après eux, et un `#if` au milieu d'une ligne est du texte. Les directives s'imbriquent, et une directive dans une
branche qui ne s'applique pas est lue quand même, donc une faute de frappe y est refusée aussi.

Une condition se lit comme C# la lit : un drapeau, `!`, `&&`, `||` et des parenthèses, `&&` liant plus fort que `||`,
comme `#if configured && !required` dans un template de `add setting`. Un drapeau est l'un de ceux du tableau de son
générateur, plus bas, et rien d'autre : un fichier généré ne peut donc pas porter un vrai `#if DEBUG`.

### Noms de référence

Une copie nomme la référence de son générateur, et chaque nom devient celui de la génération partout où il apparaît, à
l'intérieur d'un mot ou dans du texte ; le nom du projet de référence, qu'une copie contient là où le nom de ce projet
figure dans ses espaces de noms et ses chemins, devient celui de ce projet. La section de chaque générateur, plus bas,
liste ses noms de référence.

### Blocs

Un bloc répète son corps une fois par élément de la liste de son générateur, `field`, `parameter` ou `key`, dans
l'ordre où la commande les donne. Sur des lignes à lui :

```text
//#each <list> [where <trait>] [separator "<text>"]
    <body>
//#end ["<tail>"]
```

À l'intérieur d'une ligne, le même bloc s'écrit `/*#each <list> ...*/<body>/*#end*/`. `where <trait>` garde les
éléments qui ont le trait ; `separator "<text>"` les joint par le texte, `\n` valant un saut de ligne, alors que sans
lui un bloc de lignes les joint par un saut de ligne et un bloc en ligne par rien ; une fin entre guillemets après
`#end` suit le dernier élément. Un bloc qui ne garde aucun élément n'écrit rien, sa fin comprise. Les blocs ne
s'imbriquent pas, et une directive à l'intérieur d'un bloc est décidée une fois par génération, pas une fois par
élément. Dans un bloc, `%<list>.<Token>%` est une valeur de l'élément, prise dans le tableau de son générateur.

### Jetons

Un `%Token%` hors d'un bloc est du code que le générateur calcule pour toute la génération, au milieu d'une ligne, là
où une directive ne peut pas se placer : les arguments d'un appel, la clé que casse un test. Une copie déplace ou
retire ceux qu'elle contient, et peut utiliser tous ceux que contiennent les templates de son générateur ; un jeton
que la génération ne renseigne pas est refusé au lieu d'être écrit comme du code.

Un `using` marqué `//?<Type>|<Type>` à la fin de sa ligne n'est gardé que si le code qui suit l'espace de noms nomme
un de ces types : une branche peut donc retirer le dernier usage d'un espace de noms sans laisser un `using`
inutilisé.

## Les templates de add feature

`add feature` et `add field` écrivent les fichiers d'une feature à partir des templates sous
`code-templates/add-feature`, chacun à son chemin dans la feature de référence.

### Noms de référence de add feature

`Placeholders` devient le dossier de la feature, `Placeholder` son type, et `placeholder` le type en minuscules. Une
copie qui a besoin du mot `placeholder` pour elle-même ne peut pas l'avoir.

### Les drapeaux de add feature

`add feature` pose les drapeaux que donnent ses options, et `add field` les mêmes drapeaux à partir des options que
consigne le manifeste de la feature. Un drapeau est le mot d'une option là où une option le décide, et dit sinon ce
que fait la feature :

| Drapeau | Vaut quand |
|---|---|
| `get` | `get` est parmi `--operations` : un élément se lit par son identifiant. |
| `list` | `list` est parmi `--operations` : une page d'éléments se lit. |
| `create` | `create` est parmi `--operations`. |
| `update` | `update` est parmi `--operations`. |
| `delete` | `delete` est parmi `--operations`. |
| `owner` | `--access owner` : chaque élément appartient à l'appelant qui l'a créé, et la suppression de ce compte l'atteint. |
| `shared` | `--access shared` : chaque appelant atteint chaque élément. |
| `record` | `--model record` : un service sur un store, sans agrégat du domaine. |
| `aggregate` | `--model aggregate` : un use case par opération sur un agrégat du domaine. |
| `etag` | `--concurrency etag` : une version persistée, un `ETag` et `If-Match`. |
| `erase` | `--deletion delete` : les lignes d'un compte supprimé sont retirées. |
| `anonymise` | `--deletion anonymise` : ce qui identifie le propriétaire d'un compte supprimé est réécrit. |
| `prefixedTables` | La base de données est SQLite, qui n'a pas de schémas, donc le nom d'une table commence par le schéma de sa feature. |
| `writes` | `create`, `update` ou `delete` est parmi les opérations, donc la feature écrit par un store ou un repository. |
| `changesOne` | `update` ou `delete` est parmi les opérations : chacune change un élément qui peut être absent, ou périmé sous `etag`. |
| `takesContent` | `create` ou `update` est parmi les opérations : chacune prend le contenu de la feature et le valide. |
| `returnsOne` | `get`, `create` ou `update` est parmi les opérations : chacune répond un élément en entier. |
| `readsOne` | `get` est parmi les opérations, ou un `record` crée ou met à jour et relit ce qu'il a écrit : le port des requêtes lit un élément par son identifiant. |
| `reads` | La feature a un port de requêtes : elle lit un élément, liste, ou est `owner`, dont la suppression de compte liste les propriétaires. |
| `store` | Un `record` qui écrit ou est `owner` prépare ses changements par un store. |
| `notFound` | Une opération peut répondre qu'un élément est introuvable : `get`, `update`, `delete`, ou le `create` d'un `record`. |
| `stampsTime` | Un `record` crée ou met à jour, donc son service lit l'heure qu'il inscrit. |
| `anonymisedText` | Sous `anonymise`, un texte obligatoire est réécrit en un texte fixe : un champ est une chaîne non nullable. |
| `trimsText` | `create` ou `update` prend un texte dont le service retire les espaces de bord : un champ est une chaîne. |
| `constants` | Une limite du contenu est déclarée comme constante : un champ est un `string`, un `text` ou un `decimal`, ou a une borne. |

### Blocs sur les champs

Un bloc de `add feature` se répète sur `field`, les champs de la feature dans l'ordre où `--fields` les donne. Ce bloc
écrit les paramètres du record de contenu de l'agrégat, un par ligne :

```text
//#each field separator ",\n"
    %field.Type% %field.Name%
//#end ");"
```

| Jeton | Écrit |
|---|---|
| `Name` | le nom du champ, `DueDate` |
| `Type` | son type C#, `?` compris quand il est nullable |
| `Parameter` | son nom comme paramètre, `dueDate` |
| `RecordProperty` | sa propriété sur l'enregistrement de persistance |
| `Configuration` | sa configuration EF : colonne, longueur, précision, index |
| `Stored` | la valeur que le store écrit dans l'enregistrement |
| `Trimmed` | la valeur du contenu, sans les espaces de bord |
| `Required` | l'appel qui vérifie sa valeur dans le contenu de l'agrégat, ou cette valeur quand il n'a pas de règle |
| `Require` | la méthode de l'agrégat qui le vérifie |
| `Constants` | ses limites, sous forme de constantes |
| `Ceiling`, `IntegerDigits` | la constante de plafond d'un `decimal` et ses chiffres avant la virgule |
| `Anonymised` | la valeur qu'y laisse un compte anonymisé |
| `AnonymisedAccessors` | ses accesseurs dans l'agrégat, modifiables quand il est anonymisé |
| `WireParameter`, `WireDocumentation` | son paramètre sur une requête HTTP, et la documentation de ce paramètre |
| `Sample` | une valeur valide pour un test |
| `Sorting`, `SortColumn` | comment la liste trie par lui, et son entrée dans la table de tri de la feature |

| Trait | Vaut pour un champ |
|---|---|
| `string` | qui est un `string(n)` |
| `decimal` | qui est un `decimal` |
| `constants` | qui a une limite déclarée comme constante : un `string`, un `text`, un `decimal`, ou une borne |
| `require` | qui a une règle que vérifie son agrégat |
| `anonymised` | qu'un compte anonymisé réécrit |
| `summary` | que porte le résumé de la liste : tout champ sauf un `text` |
| `sortable` | par lequel la liste trie |
| `keyset` | que la liste parcourt par curseur |

## Les templates de add use-case

`add use-case` écrit ses fichiers à partir des templates sous `code-templates/add-use-case`. Ceux d'une commande sont
ceux de la commande de référence `ApprovePlaceholder` de la feature `Placeholders`, ceux d'une requête ceux de la
requête de référence `GetPlaceholderTotals`, qui répond `PlaceholderTotalsDto` : le use case, son validateur, les
tests du validateur, le test du handler et le contrat de requête, et pour la requête son DTO et son contrat de
réponse. L'outil décide lesquels une exécution écrit : le validateur et ses tests seulement avec une règle, le test du
handler seulement là où les tests de l'application contiennent la doublure `ValidatedHandler`, le DTO sauf si la
feature le déclare, les contrats seulement là où l'API sert la feature. L'action du contrôleur et la ligne de la route
sont des modifications, qu'aucun template n'écrit.

### Noms de référence de add use-case

`ApprovePlaceholder` et `GetPlaceholderTotals` deviennent le nom du use case, `PlaceholderTotals` le nom par lequel
commencent son DTO et sa réponse, `Placeholders` le dossier de la feature, et `Placeholder` l'agrégat, là où le use
case porte son identifiant. Le texte rédigé prend trois jetons à la place, puisqu'un nom écrit en mots n'est pas un
nom de référence : `%Spoken%` est le nom du use case en mots, `approve invoice` ; `%SpokenAggregate%` celui de
l'agrégat, là où le use case porte son identifiant ; `%SpokenAnswer%` celui de la réponse, dans une requête.

### Les drapeaux de add use-case

| Drapeau | Vaut quand |
|---|---|
| `id` | `id` est dans `--input`, comme par défaut : le message porte l'identifiant de l'agrégat de la feature, en premier. |
| `parameters` | Le message porte une valeur : l'identifiant, une entrée, ou les deux. |
| `dtoDeclared` | La requête répond un DTO que la feature déclare déjà, donc sa réponse contient un membre provisoire au lieu des membres du DTO. |

### Blocs sur les paramètres

Un bloc de `add use-case` se répète sur `parameter`, les valeurs que porte le message dans l'ordre où `--input` les
donne, l'identifiant de l'agrégat en premier. Ce bloc écrit les membres d'un message, un par ligne :

```text
//#each parameter separator ",\n"
    %parameter.Type% %parameter.Name%
//#end ") : ICommand<Result>;"
```

| Jeton | Écrit |
|---|---|
| `Name` | le nom du paramètre, `Reason` |
| `Type` | son type C#, tel que `--input` le donne |
| `WireParameter` | sa déclaration sur un contrat de requête, obligatoire dans l'échange quand c'est un type valeur connu |
| `Required` | le message avec lequel sa règle refuse une valeur vide, `Reason is required.` |
| `Valid` | une valeur valide pour un test, `default!` pour un type dont l'outil ne connaît aucune valeur |
| `Empty` | la valeur vide que sa règle refuse, là où il a une règle |

| Trait | Vaut pour un paramètre |
|---|---|
| `input` | qui est une entrée, pas l'identifiant de l'agrégat, donc un contrat de requête le porte |
| `ruled` | qui a une règle : un type connu qui n'est ni un `bool` ni nullable |
| `malformed` | qui est le premier à avoir une règle, celui que vide le test d'un handler |

## Les templates de add event

`add event` écrit ses fichiers à partir des templates sous `code-templates/add-event`, chacun à son chemin pour
l'événement `PlaceholderNotedDomainEvent` de `Placeholders`, consommé par `Listeners`, dont la réaction est
`NotifyListeners` :

| Template | Écrit |
|---|---|
| `PlaceholderNotedDomainEvent.cs.txt` | toujours : l'événement |
| `PlaceholderNotedDomainEventTests.cs.txt` | quand le projet de tests unitaires du domaine existe |
| `NotifyListenersOnPlaceholderNotedConsumer.cs.txt` | avec `--consumer` : le consommateur |
| `NotifyListenersOnPlaceholderNotedConsumerTests.cs.txt` | avec `--consumer`, quand le projet de tests unitaires de l'application existe |

Ses noms de référence sont `PlaceholderNoted`, le nom de l'événement sans `DomainEvent`, `Placeholders`, le dossier de
la feature qui le lève, `Listeners`, le dossier de la feature qui le consomme, et `NotifyListeners`, la réaction. Le
consommateur n'a besoin d'aucun enregistrement, son dossier étant de ceux que lit la
[convention](../architecture/couches-et-projets.md#enregistrement-par-convention) ; l'entrée d'un événement non consommé
dans `DomainEventTests.cs` reste à l'outil ; son rapport est un template, comme le disent [les rapports](#rapports).
Ses templates ne prennent aucun drapeau.

### Les champs d'un événement

Un bloc se répète sur `field`, les champs de `--fields` dans leur ordre, ou l'identifiant de l'agrégat par défaut. Ses
jetons sont `Name`, le nom du champ, `Type`, son type C#, et `Sample`, la valeur que lui donne le test de
l'événement : une variable locale `guid<n>` pour un `Guid`, avec son rang parmi les champs après `guid`, et un
littéral sinon. Son seul trait, `guid`, vaut pour un champ de type `Guid`, dont le test déclare la variable locale.

## Les templates de add setting

`add setting` écrit ses deux fichiers à partir des templates sous `code-templates/add-setting` : la classe d'options
avec son validateur, dont le template finit par `PlaceholderLimitsOptions.cs.txt`, et leurs tests, dont le template
finit par `PlaceholderLimitsOptionsTests.cs.txt` et qu'il n'écrit que là où le projet de tests unitaires de
l'application existe. Ses modifications restent à l'outil : l'enregistrement, le `appsettings.json` de chaque host
pour une clé obligatoire, la référence de la configuration, Compose et `.env.example`.

Les noms de référence sont la section `PlaceholderLimits` et le dossier de la feature `Placeholders`.
Garder `SectionName` égal au nom de la section : `add setting` et `remove feature` trouvent une section par cette
constante, dans un fichier dont le nom finit par Options.cs. Un `%Token%` hors d'un bloc est `%Broken%`, la clé que
casse le test d'une section hors des bornes, la première qui soit validée, et `%BrokenValue%`, la valeur avec laquelle
il la casse.

### Les drapeaux de add setting

| Drapeau | Vaut quand |
|---|---|
| `required` | Une clé est obligatoire : un `secret`, ou un `string` sans valeur par défaut, donc une section valide lui donne une valeur. |

### Blocs sur les clés

Un bloc de `add setting` se répète sur `key`, les clés dans l'ordre où `--keys` les donne. Le code d'une clé diffère
selon son type, et une directive est décidée une fois par génération, donc ce code est un jeton : `%key.<Token>%` vaut

| Jeton | Écrit |
|---|---|
| `Name` | le nom de la clé, `MaxItems` |
| `Type` | son type C# |
| `Default` | la valeur initiale de sa propriété |
| `Condition`, `Message` | la vérification du validateur qui échoue, et ce que l'échec dit après la clé |
| `PassingCases`, `Passing`, `PassingParameter`, `PassingValue` | les attributs du test d'une valeur valide, la fin de son nom, son paramètre et la valeur qu'il pose |
| `FailingCases`, `Failing`, `Parameter`, `Value` | les cas du test d'une valeur invalide, la fin de son nom, son paramètre et la valeur qu'il pose |
| `Valid` | la valeur qu'une section valide donne à une clé obligatoire |
| `Setting`, `Expected` | une valeur dans les bornes autre que la valeur par défaut, en texte de configuration et en valeur de la propriété liée |

| Trait | Vaut pour une clé |
|---|---|
| `validated` | que le validateur vérifie : tout type sauf `bool` |
| `required` | qui est un `secret`, ou un `string` sans valeur par défaut |
| `supplied` | qui est obligatoire et n'est pas `%Broken%`, donc le test d'une section hors des bornes lui donne une valeur |

## Rapports

Ce qu'un générateur affiche après une exécution, son rapport, vient aussi d'un template :
`code-templates/<generator>/report.txt`, que `templates copy <generator>` copie avec les fichiers du générateur.
`add field` écrit ses fichiers à partir des templates de `add feature`, donc seul son rapport se trouve sous
`code-templates/add-field`, que copie `templates copy add-field`.
Une copie change le texte du rapport et rien de ce que fait une exécution.

Un rapport est du texte rédigé, pas du C# : ses directives et ses noms de référence se lisent comme ceux d'un fichier,
et ses `using` et ses lignes vides sont gardés tels quels. Ses drapeaux sont ceux de son générateur, ceux du mode du
rapport, plus bas, dont un seul vaut, et les siens, listés avec chaque générateur. Un `%Token%` est un fait que
l'outil calcule, comme les fichiers écrits ou les étapes que prend une exécution : une ligne qui est exactement un
`%Token%` devient ses lignes, et est retirée quand le fait est vide. Un rapport ne répète aucun bloc, puisque chaque
liste qu'il montre est un jeton. Une copie ne nomme que les jetons que nomme le `report.txt` de l'outil.

L'outil garde son propre texte pour le reste de ce qu'affiche une exécution : ses refus, ses erreurs et ses
avertissements, la ligne de `--dry-run`, les étapes qu'il lance et ce qu'elles affichent, son code de sortie, et les
copies à partir desquelles il a écrit ses fichiers, listées après le rapport sous
`Written from this project's code templates:`.
`remove feature` et `templates copy` n'ont pas de template de rapport.

Un générateur lit sa copie de `report.txt` avant d'écrire quoi que ce soit, et refuse une copie cassée comme le
listent [les refus](#refus), bien que le rapport lui-même s'affiche après l'exécution.

### Les drapeaux de tout rapport

| Drapeau | Vaut quand |
|---|---|
| `applied` | L'exécution a écrit ses fichiers et fait ses modifications. |
| `dryrun` | `--dry-run` : l'exécution n'a rien écrit, et dit ce qu'elle écrirait. |
| `refused` | Une modification n'a trouvé aucune ligne à côté de laquelle se placer, donc l'exécution n'a rien écrit, et dit ce qu'il faut faire à la main. |

### Le rapport de add feature

Il prend les drapeaux de add feature, ceux de tout rapport, et ceux-ci :

| Drapeau | Vaut quand |
|---|---|
| `api` | Le projet a l'API, donc les routes de la feature et son refus rejoignent la référence de l'API. |
| `reaction` | Le projet n'avait aucune feature portant l'identifiant d'un compte, à propriétaire ou en agrégat partagé, donc la réaction à la suppression d'un compte arrive avec celle-ci, avec la seule modification qui enregistre sa politique d'effacement des auteurs. |
| `fieldTests` | Le test d'intégration des champs est écrit, et la fixture de base de données vide le schéma de la feature. |
| `sorted` | Un champ trie la liste. |
| `kept` | Sous `anonymise`, un champ est gardé tel quel : un champ qui n'est ni un `string`, ni un `text`, ni nullable. |
| `page` | La page de la feature est écrite. |
| `inPlace` | Une modification était déjà en place, donc elle a été laissée telle quelle et n'a pas été consignée. |

Ses jetons : `%Count%` et `%Files%`, les fichiers écrits ; `%Options%`, les options en mots ; `%Manifest%`, le
manifeste de la feature ; `%Skipped%`, les projets de tests absents de l'arborescence ; `%Edits%`, ce qui enregistre
la feature par convention et la modification de la réaction ; `%TestDatabase%`, la fixture de base de données des
tests d'intégration ; `%S%`, le schéma de la feature ; `%Fields%`, `%Sortable%` et `%Kept%`, les champs tels que
déclarés, ceux par lesquels la liste trie et ceux que garde l'anonymisation ; `%Steps%`, les commandes que prend une
exécution ; `%Page%`, `%PageTemplate%` et `%Unwritten%`, la page de la feature, son template, et pourquoi elle n'a pas
été écrite ; `%Routes%` et `%ErrorRow%`, la section des routes et la ligne du refus dans la référence de l'API ;
`%InPlace%`, les modifications trouvées en place.

### Le rapport de add field

Il prend les drapeaux de add feature, ceux de tout rapport, et celui-ci :

| Drapeau | Vaut quand |
|---|---|
| `sorted` | La liste trie par un champ ajouté : `list` est parmi les opérations, et un champ ajouté peut trier. |

Ses jetons : `%Added%`, les champs tels que déclarés ; `%Options%`, les options de la feature en mots ; `%Count%` et
`%Changes%`, les fichiers changés avec chaque membre ; `%Manifest%`, le manifeste de la feature ; `%Compatibility%`,
ce que chaque champ change pour les appelants ; `%Sortable%`, les champs ajoutés par lesquels la liste trie ;
`%Steps%`, les commandes que prend une exécution.

### Le rapport de add use-case

Il prend les drapeaux de add use-case, ceux de tout rapport, et ceux-ci :

| Drapeau | Vaut quand |
|---|---|
| `command` | `--kind command` ; une requête sinon. |
| `api` | L'API sert la feature, donc l'exécution modifie son contrôleur et écrit ses contrats. |
| `request` | Le message porte une entrée, donc un contrat de requête la porte par HTTP. |
| `validator` | Une entrée a une règle, donc un validateur est écrit. |
| `validatorTests` | Les tests du validateur sont écrits. |
| `handlerTests` | Le test du handler est écrit : les tests de l'application contiennent la doublure `ValidatedHandler`. |
| `skipped` | Le projet de tests de l'application est absent de l'arborescence, donc aucun test n'est écrit. |
| `unknown` | Une entrée est d'un type pour lequel la commande ne connaît ni règle ni valeur de test. |
| `manifest` | Un manifeste de feature nomme la feature, et consigne les fichiers et les modifications. |
| `page` | La feature a sa page sous `docs/features`. |
| `fullRoute` | La ligne de la route est écrite en entier, à partir de `/api`, et non relativement au préfixe de son tableau. |

Ses jetons : `%Count%` et `%Files%`, les fichiers écrits ; `%Kind%`, `command` ou `query` ; `%Input%`, le type du
message ; `%Manifest%`, le manifeste de la feature ; `%Skipped%`, le projet de tests absent de l'arborescence ;
`%Unknown%`, les entrées d'un type inconnu ; `%Controller%`, `%Usings%` et `%Action%`, le contrôleur, les `using` qui
lui manquent et l'action ; `%RequestPath%`, `%Request%`, `%ResponsePath%` et `%Response%`, les contrats et leur code ;
`%Steps%`, les commandes que prend une exécution ; `%RouteRow%`, la ligne de la route ; `%Page%`, la page de la
feature ; `%Construction%` et `%Hosts%`, le message à envoyer et les hosts qui servent la feature, sans l'API.

### Le rapport de add event

Il prend les drapeaux de tout rapport, et celui-ci :

| Drapeau | Vaut quand |
|---|---|
| `consumed` | `--consumer` : une feature réagit à l'événement, et son consommateur est écrit. |

Ses jetons : `%Count%` et `%Files%`, les fichiers écrits ; `%Edited%`, les fichiers modifiés :
seulement celui de l'entrée d'un événement non consommé, `DomainEventTests.cs`.

### Le rapport de add setting

Il prend les drapeaux de add setting et ceux de tout rapport, et aucun autre.

Ses jetons : `%Count%` et `%Files%`, les fichiers écrits ; `%Edited%`, les fichiers modifiés ; `%Hosts%`, les hosts
qui composent la feature et lisent la section ; `%Unset%`, ce qu'il faut faire pour chaque clé à laquelle le fichier
ne donne aucune valeur.

## Refus

Un générateur lit toutes ses copies avant d'écrire quoi que ce soit, et refuse ce qui suit, sans rien écrire, avec un
message qui commence par le chemin de la copie, et le numéro de la ligne quand il y en a un :

- un fichier sous `code-templates/<generator>` dont le chemin ne nomme aucun template de ce générateur ; un fichier
  dont le nom commence par un point n'est pas lu ;
- une condition qui nomme un drapeau hors du tableau de son générateur, vide, laissée en suspens ou mal équilibrée ;
- un `#elif`, `#else` ou `#endif` sans son `#if`, un `#if` jamais fermé, du texte après `#else` ou `#endif` ;
- un bloc sur une autre liste que celle du générateur, qui nomme un jeton ou un trait inconnu, laissé ouvert, ou un
  `%<list>.<Token>%` hors de tout bloc ;
- un `%Token%` que la génération ne renseigne pas ;
- dans `report.txt`, un bloc, ou un `%Token%` que le rapport de l'outil ne nomme pas.

Corriger la copie, ou la supprimer, et relancer la même commande.

## Ce que la feature consigne

Le rapport d'un générateur liste chaque copie à partir de laquelle l'exécution a écrit sous
`Written from this project's code templates:`, y compris avec `--dry-run`, et n'en liste aucune quand il refuse.

Le manifeste de la feature, `.feature-manifest/<Features>.json`, consigne sous `templates` chaque copie à partir de
laquelle `add feature` a écrit, avec le SHA-256 de son texte. Une feature écrite à partir du seul texte de l'outil
n'en consigne aucune.

`add field` rend la feature avant et après ses nouveaux champs à partir des mêmes copies, donc les deux rendus qu'il
compare ne viennent jamais de textes différents. Quand une copie n'est pas le texte que consigne le manifeste, qu'elle
ait été changée, ajoutée ou supprimée depuis, il avertit, en commençant par `warning: `, et écrit quand même : un
membre que la différence atteint se lit comme changé à la main, et est refusé comme tel. Une fois l'écriture faite, le
manifeste consigne les copies que cette exécution a utilisées.

`add use-case`, `add event` et `add setting` ne consignent aucune copie dans le manifeste de la feature, puisque seul
`add field` relit cette trace, pour rendre de nouveau les fichiers de `add feature`.

`remove feature` supprime ce que consigne le manifeste d'une feature, quel que soit le texte dont cela est issu, et
laisse `code-templates/` tel quel.

## Quand l'outil change un template

Une copie garde son texte quand une version plus récente de l'outil change le template dont elle est issue. Le
générateur avertit alors, à chaque exécution qui écrit à partir de la copie, `--dry-run` compris, avec
`warning: <path> overrides a template the tool has changed since version <version>, which it was copied from`, et
écrit quand même à partir de la copie : c'est un avertissement, jamais un refus, et le code de sortie ne change pas.
Un `code-templates/manifest.json` que l'outil ne peut pas lire donne aussi un avertissement. Une copie sans trace dans
`code-templates/manifest.json`, écrite à la main au lieu d'être copiée, n'est jamais comparée.

Pour prendre le changement, mettre la copie de côté, copier de nouveau le template, et y reporter les changements de
ce projet. Quand la copie intacte a été committée avant d'être modifiée, ce commit contient la base d'une fusion à
trois voies, et `git merge-file` fusionne à partir d'elle le texte de ce projet et le nouveau texte de l'outil :

```bash
mv <path> <aside>
dotnet cleanarch templates copy <generator> <template>
git commit -m "<message>" -- <path> code-templates/manifest.json
git show <commit>:<path> > <base>
git merge-file <aside> <base> <path>
mv <aside> <path>
```

`<path>` est le chemin de la copie et `<commit>` le commit qui la contient intacte. Copier de nouveau consigne la
version plus récente dans `code-templates/manifest.json`, donc l'avertissement cesse, et committer la nouvelle copie
intacte garde la base de la fusion suivante. `git merge-file` écrit la fusion dans `<aside>` et marque chaque
conflit ; les résoudre avant de la remettre à sa place.

## Vérifier

Le `--dry-run` d'un générateur liste chaque copie à partir de laquelle il écrirait sous
`Written from this project's code templates:`, et refuse une copie cassée en nommant son chemin et sa ligne. Après une
vraie exécution, `dotnet cleanarch check` compile ce qu'il a écrit et lance ses tests.
Le manifeste d'une feature écrite par `add feature` consigne chaque copie sous `templates`.

## Annuler

Supprimer la copie, ou tout le dossier `code-templates/`. L'exécution suivante écrit à partir du texte de l'outil, et
le code déjà écrit garde son texte.
Le prochain `add field` sur une feature écrite à partir d'une copie avertit une fois que ses copies ont changé.
`code-templates/manifest.json` est le fichier de l'outil : une entrée pour une copie supprimée est sans conséquence,
et copier de nouveau le template la remplace.
