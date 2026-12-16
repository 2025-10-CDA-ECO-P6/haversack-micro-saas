---
type: feature
title: E-mail
description: Comment ce projet envoie les e-mails, et comment il choisit la langue dans laquelle un e-mail est écrit.
---

# E-mail

Comment ce projet envoie les e-mails, et comment il choisit la langue dans laquelle un e-mail est écrit.

## Envoi

Chaque e-mail passe par un seul port, `IEmailSender`
(`src/Application/H.Application.Core/Common/Ports/IEmailSender.cs`), et un seul adaptateur choisi par
`Email:Transport` au démarrage :

| `Email:Transport` | Adaptateur | Réglages qu'il lit |
|---|---|---|
| `Smtp` (par défaut) | MailKit sur SMTP | `Email:Smtp` : hôte, port, sécurité, identifiants de connexion |
| `Postmark` | l'API HTTP de Postmark | `Email:Postmark` : jeton du serveur, flux |
| `None` | aucun | rien |

Choisir `Postmark` là où l'hébergeur bloque le SMTP sortant, comme la plupart le font. `Email:FromAddress` et
`Email:FromName` valent pour les deux transports qui envoient. `None` est pour un host qui n'envoie aucun e-mail : le
démarrage ne demande ni relais ni expéditeur, et le premier e-mail que quoi que ce soit envoie lève une exception qui
nomme `Email:Transport` (`NoTransportEmailSenderTests`) ; `EmailTransportTests` le refuse dans l'`appsettings.json`
d'un host tant qu'un type qui prend un `IEmailSender` ou un `IBackgroundEmailSender` est livré. Chaque transport est
une entrée d'`EmailTransports` (`src/Infrastructure/H.Infrastructure.Email/Common/Options/EmailTransports.cs`), qui
enregistre son adaptateur et ses réglages : un nouveau transport est une nouvelle entrée, et un nom inconnu arrête le
démarrage avec un seul message qui nomme les transports existants (`EmailModuleTests`). SMTP refuse, contre tout hôte
autre que la boucle locale, un mode qui pourrait envoyer en clair, sauf si `Email:Smtp:AllowInsecureTransport` le dit
explicitement, ce que seul Development accepte. Chaque opération SMTP (connexion, authentification, envoi) a dix
secondes, pas les deux minutes par défaut de MailKit, donc un relais bloqué fait échouer l'envoi au lieu de retenir
qui l'attend ; `MailKitEmailSenderTests` vérifie la borne.

Ce projet envoie des e-mails, donc l'`appsettings.json` de chaque host fixe `Email:Transport` à `Smtp`, et Compose
lance Mailpit pour les intercepter.

L'expéditeur SMTP garde une seule connexion pour le scope où il vit : il se connecte au premier e-mail, réutilise la
connexion pour les suivants et dit `QUIT` à la fin du scope, donc ce qui envoie plusieurs e-mails dans un scope paie
une seule connexion. La fermeture ne fait jamais échouer le scope : MailKit abandonne une connexion dont le relais ne
répond plus à `QUIT`, et l'expéditeur se ferme aussi depuis un scope libéré de façon synchrone, qui refuse un service
seulement `IAsyncDisposable`. Chaque lot que vide la file des e-mails de compte partage aussi un seul scope, et une
seule connexion.

Un relais peut fermer une connexion inactive. Avant d'en réutiliser une, l'expéditeur demande avec `NOOP` et se
reconnecte une fois si le relais est parti ; l'e-mail n'est pas encore écrit, donc il ne peut pas partir deux fois.
Une reconnexion qui échoue, comme tout envoi raté, échoue comme elle le ferait sur une connexion neuve, et l'e-mail
suivant en ouvre une nouvelle. `MailKitEmailSenderTests` vérifie chacun de ces points contre une doublure de relais.

Il y a un seul transport et aucun repli, et un envoi raté n'est pas réessayé : envoyer est un `POST`, et la politique
des appels sortants ne réessaie que les verbes sûrs.

## Les e-mails de compte partent après la réponse

`register`, `register/resend` et `forgot-password` n'envoient un e-mail qu'à certaines adresses, donc un e-mail envoyé
pendant la requête rendrait la réponse plus lente pour une adresse qui a un compte. Leur handler écrit l'e-mail dans
la requête, dans la langue de la requête, `register/resend` dans celle du `register` qu'il renvoie, quoi que demande
le renvoi, et le remet à `IBackgroundEmailSender`
(`src/Application/H.Application.Core/Common/Ports/IBackgroundEmailSender.cs`) ; la réponse part aussitôt, et
`EmailDelivery` envoie l'e-mail par `IEmailSender` depuis un scope de fond. `AccountMailDeliveryTests` vérifie les
deux : la réponse arrive alors que le relais retient encore l'e-mail, et un e-mail renvoyé est dans la langue que son
inscription a demandée, pas dans celle du fond.

La file est en mémoire et contient 1 000 e-mails. Une file pleine abandonne le nouvel e-mail et journalise un
avertissement plutôt que de faire attendre la requête, ce qui ramènerait l'écart de temps
(`BackgroundEmailSenderTests`). Quand le host s'arrête, la file se ferme et se vide dans le délai d'arrêt du host ; ce
qui est encore en file quand ce délai s'écoule, e-mail que retient le relais compris, est perdu et compté dans un
avertissement, et ce qui est en file quand le processus plante est perdu. Un e-mail qui échoue pendant que le host
tourne, envoi annulé par son propre délai compris, est journalisé et le suivant part quand même
(`EmailDeliveryTests`). Il n'y a pas d'outbox : un appelant qui n'a pas reçu un e-mail de compte le redemande avec
`register/resend` ou `forgot-password`, et l'inscription répond la même chose que l'e-mail soit parti ou non.

Chaque host qui compose les comptes locaux (l'API, et le portail, le serveur MCP et le worker là où ils existent)
enregistre la file et vide la sienne : un e-mail mis en file dans un processus ne peut pas partir d'un autre. Ce
vidage n'est pas une tâche de fond. Il vit sous `Common/Email`, pas dans un dossier `Jobs`, donc il reste dans son
host quand les tâches partent vers le worker, et il ne prend aucun bail, puisqu'aucun autre processus ne détient les
e-mails qu'il envoie. Les tests de host qui gardent les tâches hors du portail et du serveur MCP comptent les services
hébergés sous un dossier `Jobs`, ce qui le laisse de côté.

## Templates et langues

Un e-mail est un template HTML par langue, `<Mail>EmailTemplate.<tag>.html`, embarqué dans le module qui l'envoie. Son
objet est le `<title>` du template, donc un objet et son corps sont toujours dans la même langue. L'anglais et le
français sont livrés, et l'anglais est obligatoire pour chaque e-mail.

Un emplacement s'écrit `{{Key}}`, dans le corps ou dans le `<title>`. `EmailTemplate`
(`src/Infrastructure/H.Infrastructure.Core/Common/Templating/EmailTemplate.cs`) les remplit en une seule passe :
chaque valeur est lue une fois, encodée en HTML dans le corps, gardée sur une seule ligne dans l'objet, et jamais
relue, donc une valeur qui ressemble à un emplacement reste telle que saisie. Un emplacement sans valeur, y compris un
emplacement mal orthographié, arrête le rendu avec une exception qui nomme l'e-mail et la clé plutôt que d'envoyer
`{{Key}}`. Le même rendu tire la partie texte du HTML rempli : les mots sans le balisage, chaque lien sous la forme
`text (url)`. Un e-mail voyage comme un seul `EmailMessage` qui tient les deux parties, et chaque transport envoie les
deux, pour un lecteur sans HTML et pour les filtres antispam qui pénalisent un e-mail sans partie texte.
`EmailTemplateTests` vérifie le rendu, et les tests de chaque transport les deux parties.

| La langue vient de | |
|---|---|
| Une requête à l'API | son `Accept-Language` : l'étiquette bien formée au `q` le plus élevé |
| Une requête à l'API qui n'en nomme aucune | `Localization:DefaultCulture` |
| Une tâche de fond, dans n'importe quel host | `Localization:DefaultCulture`, toujours |
| Une langue sans template | son parent (`fr-CA` atteint `fr`), puis l'anglais |

Un e-mail demande sa langue à `ICurrentLanguage`, une étiquette BCP-47 plutôt qu'un `CultureInfo` : ce projet se
construit avec la globalisation invariante, donc l'étiquette choisit le texte et rien d'autre. Hors d'une requête,
chaque host répond avec `Localization:DefaultCulture`. L'API répond d'après l'en-tête de la requête tant qu'elle en
sert une, comme le dit [le pipeline des requêtes](../architecture/pipeline-des-requetes.md#langue-de-la-réponse).

Ajouter une langue, c'est ajouter un template par e-mail, dans les dossiers ci-dessous ; il n'y a aucune liste à
mettre à jour. Un `*.fr.html` embarqué a besoin de `WithCulture="false"` dans son `.csproj`, déjà posé pour ces
dossiers, sinon MSBuild le compile dans un assembly satellite. `EmailTemplateCoverageTests` refuse une langue qu'un
e-mail a et qui manque à un autre, deux langues d'un e-mail qui partagent un objet, et un balisage qu'un client de
messagerie abandonnerait : une ligne ou une cellule qu'aucun `<table>` ne contient, ou une balise laissée ouverte. Il
trouve les e-mails en parcourant `src` à la recherche de `*EmailTemplate.*.html`, donc un nouvel e-mail ou un nouveau
dossier d'e-mails est vérifié sans aucune liste à mettre à jour.

## Les e-mails

| E-mail | Envoyé quand | Dossier du template |
|---|---|---|
| `RegistrationCode` | une adresse qu'aucun compte ne détient s'inscrit, ou demande un nouveau code | `src/Infrastructure/H.Infrastructure.Auth/Features/Accounts/Resources/Templates/` |
| `AlreadyRegistered` | une adresse qu'un compte détient s'inscrit, est nommée par un changement d'adresse, ou est prise après l'envoi de son code | le même |
| `PasswordReset` | `forgot-password` nomme un compte | le même |
| `EmailChange` | `change-email` nomme une adresse libre | le même |
| `AddressChanged` | un changement d'adresse est confirmé, à l'adresse précédente | le même |

## Mailpit en local

Compose lance Mailpit sous le nom `mailpit` : chaque e-mail que l'API envoie arrive à <http://localhost:8025>, aucun
ne quitte la machine. L'API le joint à `mailpit:1025` avec `Email:Smtp:Security` = `None` et
`Email:Smtp:AllowInsecureTransport` = `true` ; sur la machine hôte, `appsettings.Development.json` pointe vers
`localhost:1025`, où la boucle locale ne demande aucune autorisation explicite.

## Réglages

| Section | Ce qu'elle règle |
|---|---|
| [`Email`](../reference/configuration.md#email) | le transport et l'expéditeur |
| [`Email:Smtp`](../reference/configuration.md#emailsmtp) | le serveur SMTP |
| [`Email:Postmark`](../reference/configuration.md#emailpostmark) | le jeton, l'URL de base et le flux de Postmark |
| [`Localization`](../reference/configuration.md#localization) | la langue par défaut |
