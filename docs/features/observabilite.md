---
type: feature
title: Observabilité
description: Comment voir ce que fait ce projet par ses journaux, ses métriques, ses traces et ses sondes de santé.
---

# Observabilité

Comment voir ce que fait l'API : ses journaux, ses métriques et ses traces, et ses sondes de santé.

## Journaux

L'API journalise du JSON structuré dans la console (`AddJsonConsole`, scopes compris) ; le niveau de chaque catégorie
est `Logging:LogLevel:*`. Chaque requête, sauf celles que servent les deux endpoints de santé, écrit une entrée, issue
de la journalisation HTTP d'ASP.NET Core sous la catégorie `Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware` ;
son message se lit :

```
Request and Response:
Method: POST
PathBase:
Path: /api/v1/notes
StatusCode: 201
Duration: 12
```

et ses scopes portent `RequestId`, l'identifiant de trace de la requête, et `TraceId`. L'entrée est une liste fixe de
champs. Elle ne lit jamais les en-têtes, les cookies, la chaîne de requête ni le corps, donc un identifiant secret ne
peut pas atteindre le journal par elle ; ce que l'on journalise soi-même n'a pas cette garantie. Seule l'API l'écrit.
Un use case qui échoue écrit une entrée de plus, sous la catégorie `Haversack.UseCases` au niveau `Information` : le
nom de son message, son code d'erreur et sa durée, jamais le message lui-même. Le document de problème d'un refus
porte le même `traceId` que le `RequestId` de l'entrée, donc le signalement d'un client se relie à l'entrée du
journal, et l'entrée à la trace.

Avec `OpenTelemetry:Enabled`, les mêmes enregistrements partent aussi par OTLP, vers l'endpoint et avec le protocole
qu'utilisent les métriques et les traces, et la console continue d'écrire. Chaque enregistrement exporté porte son
niveau, sa catégorie, ses identifiants de trace et de span, son message mis en forme, ses scopes et, comme attributs,
les valeurs que nomme le message : ce que porte la ligne de la console, pas plus. Le collecteur reçoit ces valeurs
dans des champs protobuf, donc un saut de ligne dans une valeur reste dans son champ ; c'est pourquoi la règle qui
veut que chaque host écrive du JSON dans la console n'a pas besoin d'équivalent ici. L'export applique les mêmes
seuils `Logging:LogLevel:*` que la console. Il n'ajoute à un enregistrement aucun en-tête, cookie ni corps de
requête : la ligne de requête ci-dessus n'en lit aucun, et tout ce que l'on journalise soi-même est exporté tel
qu'écrit. Garder donc un identifiant secret ou une valeur personnelle hors d'un message, d'un scope et d'une valeur
structurée, comme pour la console.

### Ce qui n'atteint jamais un journal

Aucun secret et aucun contenu d'utilisateur. Le `ToString` généré d'un record affiche tous ses membres, donc un record
des couches application ou présentation qui porte un mot de passe, un jeton, un code, une clé ou un nonce redéfinit
`ToString` : le membre garde son nom et affiche `RedactedMembers.Mark` à la place de sa valeur
(`src/Application/H.Application.Core/Common/Redaction/RedactedMembers.cs`), et le record garde son égalité par valeur
et `with`. `SecretPrintingTests` le vérifie. Un membre dont le type n'est pas un type valeur et dont le nom correspond
à l'un des motifs que la règle liste en un seul endroit (`*Password`, `*Token`, `*Code`, `*Codes`, `Key`, `SharedKey`,
`IdToken`, `*Nonce`) fait échouer son record jusqu'à ce que le record écrive son propre `ToString` ; `Value` compte
aussi dans un record dont le nom lui-même correspond, comme un jeton émis. La règle affiche ensuite chacun de ces
records avec une sentinelle dans chaque membre secret, et le fait échouer si la sentinelle apparaît ou si la marque
n'apparaît pas. La règle a une seule exception, `Error.Code` : un code d'erreur stable de la table des codes d'erreur,
jamais une valeur fournie par l'appelant.

Un consommateur d'événement du domaine journalise des identifiants et des heures, jamais ce qu'un utilisateur a
écrit : un titre écrit dans un journal survit au compte auquel il appartenait.

## Métriques

Avec `OpenTelemetry:Enabled`, l'API exporte par OTLP les meters d'ASP.NET Core, de `HttpClient`, du runtime .NET, du
pool de connexions Npgsql et du limiteur de débit.

Sur une instance qui lance les tâches de fond, les boucles ajoutent `Haversack.Jobs.Files` et
`Haversack.Jobs.Maintenance`. Chaque use case, dans chaque host, enregistre sa durée sur le meter
`Haversack.UseCases`, dans l'histogramme `haversack.use_cases.duration` étiqueté par son `use_case`, le nom du
message, et son `outcome` (`success`, `failure` ou `exception`). Un consommateur d'événement du domaine enregistre sur
le même histogramme, étiqueté par son `consumer`, le nom de type du consommateur, et son `outcome` (`success` ou
`exception`, le répartiteur passant outre un consommateur qui a levé une exception).

Chaque passage ajoute un à un compteur `haversack.jobs.<loop>.iterations` étiqueté par sa `task` et son `outcome`
(`success`, `failure` ou `exception`), qu'il ait trouvé du travail ou non. Un passage éteint ne compte rien. Placer
une alerte sur une série plate : c'est une boucle arrêtée.

## Traces

Les traces de l'API couvrent les requêtes entrantes (sondes de santé exclues) et les appels `HttpClient` sortants. Le
module de persistance enregistre lui-même l'instrumentation Npgsql, donc chaque host qui le compose trace ses
commandes SQL et exporte le meter du pool de connexions Npgsql, le worker et les autres starters autant que l'API,
sans rien à ajouter à leur `AddServices`. Chaque use case ajoute un span nommé d'après son message, de la source
`Haversack.UseCases`, étiqueté par son `outcome` et, en cas d'échec, son `error_code`. Chaque consommateur d'événement
du domaine ajoute un span nommé d'après son type, de la même source, étiqueté par son `consumer`, le `domain_event`
qu'il traite et son `outcome` ; il s'ouvre dans le scope propre au consommateur. Un service de la forme simple est
appelé hors du pipeline des use cases et n'a ni span ni métrique, sauf si l'on en ajoute :
[les formes](../architecture/formes-d-une-feature.md#côte-à-côte) le disent. Chaque trace est échantillonnée, un enfant
suivant la décision de son parent, sauf si `OTEL_TRACES_SAMPLER` nomme un autre échantillonneur. Le nom et la version
du service sont lus dans l'assembly `Haversack.Api` et l'instance dans le nom de la machine ; `OTEL_SERVICE_NAME` et
`OTEL_RESOURCE_ATTRIBUTES` les remplacent, par exemple quand plusieurs déploiements partagent un collecteur.

## Export

`OpenTelemetry:Enabled` est le seul interrupteur. Allumé, le host exporte ses journaux, ses traces et ses métriques
vers un seul endpoint OTLP, lu dans les variables que lit tout SDK OpenTelemetry : un exploitant, le sidecar d'un
collecteur ou une plateforme les fixe sans rien traduire.

| Variable | Ce qu'elle règle | Sans valeur |
|---|---|---|
| `OTEL_EXPORTER_OTLP_ENDPOINT` | le collecteur, comme `http://collector:4317` | `http://localhost:4317`, un collecteur sur la même machine ou dans le même pod |
| `OTEL_EXPORTER_OTLP_PROTOCOL` | `grpc` ou `http/protobuf` | `grpc` |
| `OTEL_EXPORTER_OTLP_HEADERS` | les en-têtes qu'envoie chaque export, comme la clé d'un collecteur | aucun |
| `OTEL_SERVICE_NAME` | le nom du service | le nom de l'assembly du host |
| `OTEL_RESOURCE_ATTRIBUTES` | d'autres attributs de ressource, comme `deployment.environment.name=prod` | l'instance est le nom de la machine |
| `OTEL_TRACES_SAMPLER`, `OTEL_TRACES_SAMPLER_ARG` | l'échantillonneur, comme `parentbased_traceidratio` et `0.1` | toutes les traces, un enfant suivant son parent |

Éteint, rien n'est enregistré, quoi que disent ces variables : aucun exportateur de journaux, de traces ni de
métriques. Un endpoint seul dans l'environnement n'allume jamais l'export, donc une plateforme qui le fixe pour tous
les processus ne fait pas exporter à un host ce que son équipe n'a pas décidé d'exporter.

Ne jamais fixer `OTEL_DOTNET_EXPERIMENTAL_ASPNETCORE_DISABLE_URL_QUERY_REDACTION` ni
`OTEL_DOTNET_EXPERIMENTAL_HTTPCLIENT_DISABLE_URL_QUERY_REDACTION` : l'une comme l'autre exporte les chaînes de requête
des requêtes que le host reçoit ou envoie, avec le jeton ou la valeur personnelle qu'elles portent.

Les scopes exportés sont ceux du framework : l'identifiant et le chemin de la requête (jamais sa chaîne de requête),
l'identifiant de la connexion, les identifiants de trace et de span. Le projet n'en ouvre aucun à lui, et le SDK MCP
non plus.

Un collecteur injoignable est sans danger : le démarrage réussit, et les exports ratés sont signalés sur la source
d'événements propre à l'exportateur, pas dans le journal.

## Contrôles de santé

| Route | Vérifie | À utiliser pour |
|---|---|---|
| `/health` | rien : le processus répond | la vivacité, sondée de l'extérieur du conteneur par ce qui le fait tourner, et par `dotnet cleanarch end-to-end` |
| `/health/ready` | la base de données, et si l'arrêt a commencé | la disponibilité, pour router le trafic |

Les deux sont anonymes. La vivacité est hors du limiteur de débit : elle ne lance aucun contrôle, et un `429` sur elle
ferait redémarrer par un orchestrateur un processus sain. La disponibilité a une limite par adresse à elle,
`RateLimiting:ReadinessPermitLimit`, puisque chaque appel interroge la base de données et qu'un endpoint ouvert
laisserait n'importe qui multiplier cette charge ; elle répond `429` au-delà de la limite, ce qu'une sonde lit comme
« pas prêt ». La limite globale ne la compte jamais : derrière un NAT, un Service Kubernetes avec
`externalTrafficPolicy: Cluster` ou un répartiteur de charge que l'API ne connaît pas comme proxy, les sondes arrivent
de l'adresse des utilisateurs, et le trafic des utilisateurs ne doit pas retirer toutes les instances de la rotation.
Les sondes d'un orchestrateur arrivent à raison de quelques-unes par minute, bien en dessous de la limite par défaut ;
une sonde qui interroge plus vite que la limite par fenêtre doit ralentir.

La disponibilité passe à l'état défaillant dès que l'arrêt commence, donc un orchestrateur cesse d'envoyer du trafic
pendant que `Shutdown:Timeout` laisse finir ce qui est arrivé. La vivacité ne touche aucune dépendance, donc une brève
panne de la base de données ne redémarre jamais un processus sain. Aucune des deux ne dit si les tâches de fond
tournent : les compteurs `iterations` le disent.

## Réglages

| Section | Ce qu'elle règle |
|---|---|
| [`OpenTelemetry`](../reference/configuration.md#opentelemetry) | l'interrupteur des journaux, des traces et des métriques ; [les variables `OTEL_*`](#export) règlent le reste |
| [`Shutdown`](../reference/configuration.md#shutdown) | combien de temps les requêtes en cours ont pour finir |
| [Clés standard d'ASP.NET Core](../reference/configuration.md#clés-standard-daspnet-core) | `Logging:LogLevel:*` |
