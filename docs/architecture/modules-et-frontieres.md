---
type: concept
title: Modules et frontières
description: De quoi une feature ou un module d'infrastructure peut dépendre, pour que chacun reste retirable.
---

# Modules et frontières

Une feature ne peut en atteindre une autre que par les ports de celle-ci ou par ses événements du domaine, et
un module d'infrastructure ne peut atteindre aucun autre module. Ces règles gardent chaque feature et chaque
module retirables, et les tests d'architecture tiennent chacune d'elles.

## Une infrastructure par capacité

Chaque capacité est un projet, avec un seul appel d'enregistrement et, là où elle stocke des données, un seul contexte
sur les schémas qu'elle possède. Un module contient toute la technologie de sa capacité : le module d'e-mail porte ses
deux transports, choisis par configuration, plutôt qu'un projet par transport. Le point de séparation qui apporte la
portabilité est le port de l'application que le module implémente, une couche plus à l'intérieur ; un second projet en
dessous serait une interface sous l'interface qui compte.

Un module référence les projets d'application dont il implémente les ports et `Haversack.Infrastructure.Core`.
Il ne référence jamais un module voisin, et `Haversack.Infrastructure.Persistence` ne référence aucun module
non plus. Tout ce dont deux modules ont tous deux besoin est un port de la couche application ou un mécanisme
de `Haversack.Infrastructure.Core`. `InfrastructureModules_ReferenceOnlyTheLayersCoreHorizontally` et
`NoInfrastructureModule_DependsOnAnotherInfrastructureModule` le tiennent.

Le mot « Module » ne nomme qu'une chose : la classe d'enregistrement d'un projet, comme `PersistenceModule` ou
`HttpPipelineModule`. C'est une notion de composition, jamais un découpage du métier.

## Les modules

| Module | Enregistre | Stockage |
|---|---|---|
| `Haversack.Infrastructure.Persistence` | `AppDbContext`, `IUnitOfWork`, `ILeaderLease`, les repositories, requêtes et stores des features métier, le store d'idempotence | `AppDbContext` : un schéma par feature métier, plus `platform` |
| `Haversack.Infrastructure.Auth` | les ports d'authentification sur ASP.NET Core Identity, les jetons d'accès et ce qui les valide, les jetons de rafraîchissement, le trousseau de clés de protection des données, les données initiales de développement | `AuthDbContext` : le schéma `identity` |
| `Haversack.Infrastructure.Email` | `IEmailSender` sur SMTP ou Postmark | aucun |
| `Haversack.Infrastructure.Storage` | le store du contenu des fichiers, le transfert direct, l'inventaire et l'analyseur | un bucket compatible S3 ou un dossier local |
| `Haversack.Infrastructure.InMemory` | des doublures qu'un test compose par-dessus un vrai module | aucun |

Le module en mémoire est celui qu'aucun host ne compose ; voir [Ports et
adaptateurs](ports-et-adaptateurs.md#le-module-en-mémoire).

## Les features se rencontrent par des ports et des événements

Une feature n'en utilise une autre que par le port public d'application de celle-ci ou par ses événements du
domaine, jamais par ses records, ses configurations EF, ses sets ou ses tables. La surface d'une feature tient
en deux espaces de noms : `Ports` dans le projet d'application et `Model/Events` dans le projet du domaine. La
feature qui possède les données déclare le port, pour les lire ou les changer ; une demande à laquelle
répondent plusieurs features est un port déclaré une seule fois sous `Common/Ports/` de
`Haversack.Application.Core`, qui ne nomme aucune feature, et chaque propriétaire l'implémente tandis que
l'appelant prend toutes les implémentations. Un port que déclarerait l'appelant ferait implémenter au
propriétaire une interface du dossier de chaque appelant, donc dépendre des features qui dépendent de lui :
retirer un appelant modifierait le propriétaire ; un port par paire de features dans un dossier partagé ferait
nommer des features au code partagé.

Un adaptateur qui répond à un tel port vit dans le module qui possède les données qu'il lit, et la méthode de
composition de ce module l'enregistre : chaque host qui compose le module reçoit donc l'unique exemplaire. Un
host n'implémente que ce qui lit sa propre requête ou son propre principal, comme `ICurrentUser`.
`AddAccountsCore` enregistre `AccountUserAccountDirectory`, sur les comptes locaux, à la place de tout autre
annuaire enregistré avant lui : le module qui possède les comptes répond pour eux. `HostAdapterTests` refuse
un type de host qui implémente un port qu'un module fournit.

La raison est l'extraction : chaque référence qui passe au-delà d'un port est une modification dont la feature
restante aurait besoin avant que l'autre puisse partir. `FeatureIsolationTests` lit à la fois le projet d'application
et celui de persistance, parce qu'une requête peut lire les lignes d'une autre feature sans qu'aucune signature ne le
montre. Il lit aussi les features à l'intérieur de l'authentification, dans `Haversack.Application.Auth` et
`Haversack.Infrastructure.Auth`, où une feature n'en atteint une autre que par ses `Ports`. Ce que plusieurs d'entre
elles partagent n'a pas de feature à soi : les lignes d'utilisateur et de rôle d'ASP.NET Core Identity et l'annuaire
posé dessus sont dans `Common/Identity/` du projet d'infrastructure. Comme le reste de ce `Common/`, il ne connaît
aucune feature : `AuthDbContext` applique toutes les configurations de lignes qu'il trouve dans son assembly et ne
déclare aucun set pour les lignes d'une feature ; les adaptateurs les lisent donc par `Set<T>()`, et
`EveryModuleCommon_KnowsNoFeature` tient tout le dossier sans exception. Un adaptateur qui lit un compte par son
identifiant passe par cet annuaire, `IAppUserDirectory`, plutôt que par `UserManager` ; l'annuaire écarte aussi ce
qu'une requête échouée a laissé en attente sur le compte et construit les claims du compte, ce qu'`UserManager`
n'offre pas en tant que tel. Une recherche par e-mail ou par connexion externe n'a rien à ajouter aux
`FindByEmailAsync` et `FindByLoginAsync` d'`UserManager`, et les appelle directement. Les règles que partagent les
features, la réauthentification et l'invalidation des identifiants de connexion, sont dans `Common/` du projet
d'application, qui ne voit une feature que par ses `Ports`, comme le vérifie le même test. `ModuleDependencyTests`
garde les dossiers `Common/` libres de toute feature, `PortConventionTests` refuse un port que personne n'appelle, et
`ContainerCompositionTests` un port sans enregistrement. [Atteindre une autre
feature](../guides/appeler-une-autre-feature.md) donne les étapes de chaque voie d'entrée.

Un port d'écriture lie deux features à un seul commit dans un seul contexte. La règle est revue quand deux
features changent toujours ensemble et que chaque port entre elles reflète le modèle de l'autre, ce qui en
fait une seule feature, ou quand une feature doit quitter le contexte métier, ce qui transforme ses ports
d'écriture en appels distants qui ne font plus leur commit avec l'appelant.

## Deux dossiers Common/

Chaque projet peut avoir un `Common/` à côté de son `Features/`, et une seule question range un type entre les
deux : **connaît-il une feature ?**

| Dossier | Contient | Exemple |
|---|---|---|
| `<Layer>.Core/Common/` | des mécanismes indépendants du métier ; rien n'y peut jamais nommer une feature | `Result`, `PageRequest`, `IUnitOfWork`, `AggregateRoot`, `UserId` |
| `<Layer>/Common/` | ce que plusieurs features partagent en tant que métier | un objet valeur que possèdent deux agrégats |
| le `Common/` de l'API | les mécanismes HTTP que partage chaque feature du host | la base des contrôleurs, les documents de problème, les préconditions, l'idempotence |
| le `Common/` d'un module | ce qui sert le module lui-même | son contexte, ses options partagées |

`Common/Tagging/`, dans les deux projets métier, est le cas exemplaire : `TagSet` nomme le type métier `Tag`,
il ne peut donc pas être dans un projet `.Core`, et chaque agrégat à tags en possède un.

Un dossier du `Common/` métier se mérite en nommant un type métier, pas en étant répété : la précondition de
version et la lecture paginée que fait chaque feature ne nomment aucune feature, elles vivent donc un projet
plus à l'intérieur. `EveryModuleCommon_KnowsNoFeature`, `ThePersistenceMechanisms_KnowNoFeature` et
`TheCommonHttpCode_NamesNoFeature` tiennent la règle. La première, et la règle selon laquelle Persistence ne
dépend d'aucun module, lisent les modules dans l'arborescence : un module ajouté plus tard est donc tenu par
elles sans liste à modifier. `AppDbContext` ne fait pas exception : il applique les configurations de son
assembly par un balayage, et les requêtes, repositories et stores d'une feature atteignent ses lignes par
`Set<TRecord>()`, si bien que le contexte n'en nomme aucun.

## À l'intérieur d'une feature

Sous `Features/<Feature>/`, chaque chemin répond à quatre questions dans l'ordre :

| Niveau | Dossier | Question |
|---|---|---|
| 1 | `Common/` ou `Features/<Feature>/` | connaît-il une feature ? |
| 2 | un concept : `UseCases/`, `Ports/`, `Model/`, `Access/`, `Rows/`, … | quel rôle joue-t-il ? |
| 3 | une nature : `Commands/`, `Dtos/`, `Repositories/`, `Models/`, … | qu'est-ce que c'est ? |
| 4 | un sujet : `<Operation>/`, `<Port>/`, `<Event>/` | lequel ? |

Un dossier de concept n'existe que s'il a un contenu. Ce qui sert une seule opération reste dans le dossier de
cette opération, ce qui sert un seul port reste avec le port, et ce qui en sert plusieurs monte dans les
dossiers de concept. Le vocabulaire est fermé par projet et vérifié dans les deux sens ; [l'organisation du
projet](../reference/organisation-du-projet.md) liste chaque mot, le suffixe que prend chacun, et le test qui le
tient.

Des noms libres dérivent, le `Handlers/` d'une feature à côté du `UseCases/` d'une autre et un `Helpers/` qui
ramasse ce qui n'a pas trouvé de place, et une page de conventions ne tient que jusqu'au premier changement
qui ne la lit pas. Une liste fermée permet à un chemin de dire ce qu'est un fichier, et à un générateur de
savoir où écrire. Un nouveau mot est un changement de la liste : une entrée dans `LayoutConventionTests`, une
ligne dans l'organisation du projet, et une relecture qui demande si un mot existant le dit déjà. Un fichier
qui n'entre dans aucun mot est une question de conception posée en relecture, pas un dossier créé en chemin.
La liste est revue quand la plupart des nouveaux dossiers demandent un nouveau mot, ou quand une feature a
besoin d'une forme que les quatre niveaux ne peuvent pas exprimer.

Chaque module garde le même découpage, `Common/` plus `Features/<Feature>/`, qu'il serve une feature ou
plusieurs : l'arborescence dit donc quels fichiers partent avec une feature.

## Décisions

- [0003. Les use cases sont des messages Mediator, et les ports sont explicites](../decisions/0003-les-use-cases-sont-des-messages-mediator-et-les-ports-sont-explicites.md)
