---
type: feature
title: Authentification
description: Qui peut appeler ce projet, et comment un appelant prouve qui il est.
---

# Authentification

Qui peut appeler l'API, et comment un appelant prouve qui il est. La vie d'un compte, de l'inscription à la
suppression, est dans [Comptes](comptes.md).

## Le mode qu'utilise ce projet

Ce projet tient ses propres comptes, sur ASP.NET Core Identity : un appelant se connecte avec une adresse e-mail et un
mot de passe, une passkey ou un jeton de Google, Microsoft ou Apple, et reçoit un jeton d'accès et un jeton de
rafraîchissement émis par cette API.

Le mode a été choisi à la génération du projet, et il décide quels modules existent. Les comptes locaux portent le
schéma d'identité et les routes de compte ; un fournisseur externe porte une correspondance entre les sujets du
fournisseur et les identifiants de propriétaire ; une API publique ne porte ni l'un ni l'autre. Changer de mode est
une décision de produit, consignée par rapport à la base de départ :
[la pile technique](../architecture/README.md#la-pile).

## Comptes locaux

### Se connecter

`POST /api/v1/auth/login` prend une adresse e-mail et un mot de passe et répond sous l'une de deux formes, que
distingue son champ `status` :

```json
{ "status": "authenticated", "tokens": { "accessToken": "…", "accessTokenExpiresAt": "…", "refreshToken": "…", "refreshTokenExpiresAt": "…" } }
{ "status": "twoFactorRequired", "challengeToken": "…" }
```

Un client lit `status` plutôt que de deviner d'après les champs présents. Tout refus est le même `401`
`auth.login.invalidCredentials` : une adresse inconnue, un mot de passe faux, une adresse non confirmée et un compte
verrouillé coûtent le même temps et se lisent de la même façon, donc la route ne révèle rien sur qui a un compte
([inscription](comptes.md#inscription-et-confirmation-de-ladresse-e-mail)).

### Jetons d'accès et de rafraîchissement

Le jeton d'accès est un JWT signé en HS256, valable 15 minutes par défaut ; son émetteur, son audience et son
algorithme sont toujours vérifiés, avec 30 secondes de tolérance d'horloge. Chaque requête vérifie aussi le tampon de
sécurité du compte et la session du jeton, donc un changement de mot de passe, un verrouillage ou une déconnexion
prend effet avant l'expiration du jeton.

Le jeton porte `stamp_fingerprint`, une empreinte SHA-256 du tampon en base64url, jamais le tampon lui-même : qui lit
un jeton, un script injecté dans la page par exemple, n'apprend rien dont Identity dérive des codes. Le tampon fait
160 bits aléatoires, donc son empreinte ne peut pas être inversée, et une clé ne le cacherait qu'à quelqu'un qui
détient déjà le tampon, au prix d'un secret à remplacer. `SecurityStampVerifier` compare l'empreinte du tampon actuel
en temps constant ; un jeton émis avant un renouvellement, ou pour un compte supprimé depuis, est refusé. Le module
n'enregistre que les fournisseurs de jetons qu'il utilise : celui de l'application d'authentification, et ses propres
`PasswordResetTokenProvider` et `EmailChangeTokenProvider`. Les fournisseurs Email et Phone d'Identity, dont les codes
dérivent du tampon, ne sont pas enregistrés : une feature qui envoie un code par e-mail enregistre celui dont elle a
besoin. Le module compose le cœur d'Identity plutôt que `AddIdentity` et n'enregistre aucun schéma à lui, donc aucun
des schémas de cookie d'Identity n'est enregistré : l'API ne lit aucun cookie d'authentification d'Identity.

Le jeton de rafraîchissement est une valeur aléatoire opaque de 32 octets, dont seule une empreinte SHA-256 est
stockée. `POST /api/v1/auth/refresh` le consomme et renvoie une nouvelle paire. Présenter un jeton déjà consommé est
traité comme un vol : toutes les sessions du compte sont révoquées.

Un jeton de rafraîchissement vit `RefreshToken:LifetimeInDays`, 7 jours par défaut, à partir de l'instant de son
émission, et chaque rotation émet le suivant avec une durée de vie complète : la durée est glissante. Une session
rafraîchie au moins une fois pendant cette durée ne se termine donc jamais d'elle-même ; elle se termine à une
déconnexion, à un changement d'identifiants de connexion, à un rejeu ou au verrou d'un administrateur.

`RefreshToken:MaximumSessionLifetimeInDays` borne une session à partir de sa connexion, le `CreatedAt` de sa famille ;
sans valeur, ce qui est le défaut, rien ne la borne. Une rotation au-delà de la borne est refusée avec la réponse que
reçoit un jeton expiré, `auth.refreshToken.invalid`, et l'appelant se connecte de nouveau. Le refus ne révoque rien :
une session arrivée à son terme n'est pas un signe de vol, contrairement à un rejeu, donc les autres sessions du
compte continuent, et l'autorisation refusée expire d'elle-même. Une rotation en deçà de la borne émet un jeton qui
expire au plus tard à la borne, donc le cookie du navigateur, qui reprend cette expiration, se termine avec la
session. `RefreshTokenRotationTests` et `MaximumSessionLifetimeTests` vérifient les deux côtés de la borne et le
défaut sans borne.

Un jeton ne porte aucun identifiant de clé, et aucun document JWKS ne publie les clés : la validation essaie
`Jwt:Key`, puis chacune des `Jwt:PreviousKeys`, toutes lues dans la configuration, puisque chaque host qui valide un
jeton détient déjà le secret et qu'essayer une ou deux clés HS256 ne coûte rien. Une clé asymétrique et un jeu de clés
publié sont la forme à prendre dès qu'une partie qui ne détient aucun secret doit valider les jetons ;
[remplacer la clé de signature](../guides/remplacer-la-cle-de-signature.md) donne les étapes.

### Les hosts qui détiennent la clé de signature

Le module d'identité se compose en deux moitiés. `AddAccountsCore` apporte Identity et ses stores, les services de
compte et leurs tables, la rotation, la révocation et la purge des jetons de rafraîchissement, et les services
d'authentification sans aucun schéma, que le gestionnaire de connexion d'Identity lit dans n'importe quel host.
`AddSessionTokens` apporte la section `Jwt`, l'émetteur de jetons d'accès et ce qui valide un jeton qu'il a émis :
`SessionTokenVerifier`, qui construit les paramètres de validation à partir de la section `Jwt`, et
`SessionPrincipalVerifier`, qui refuse un principal sans claims, sans empreinte de tampon, sans session, sans compte,
avec une session terminée depuis ou celle d'un autre compte, ou avec un tampon renouvelé depuis. Aucune des deux
moitiés n'enregistre de schéma d'authentification : l'API ajoute le schéma bearer, dont les événements appellent les
deux. L'API appelle les deux, comme tout host qui connecte un appelant ; un host qui ne fait que vérifier des
identifiants de connexion qu'il n'a pas émis, ou que lancer les tâches de fond, n'appelle que la première. Un tel host
n'a pas besoin de `Jwt:Key`, donc qui le compromet ne peut pas forger un jeton pour l'API. Les use cases qui
connectent un appelant y sont enregistrés malgré tout, puisque Mediator enregistre tous les handlers du module, mais
chacun d'eux ouvre sa session par `ISessionTokensService.StartSessionAsync`, qui refuse sur un tel host avec un
message qui nomme `AddSessionTokens`. Il signe d'abord le jeton d'accès et écrit la session ensuite, donc une
connexion refusée ne laisse aucune session à lister par `GET /api/v1/auth/sessions`, comme le montrent
`SessionStartTests` et `SessionTokensServiceTests`.

### Sessions

Une connexion est une session : la famille de jetons de rafraîchissement que cette connexion a ouverte. Le jeton
d'accès porte un claim `sid` qui la nomme. `GET /api/v1/auth/sessions` liste les sessions en cours de l'appelant,
`DELETE /api/v1/auth/sessions/{sessionId}` en termine une, `logout` termine la session actuelle et `logout-all` les
termine toutes.

Chaque jeton d'accès d'une session porte l'instant de sa connexion dans `auth_time`, même après un rafraîchissement,
donc détenir un jeton de rafraîchissement ne passe jamais pour une connexion récente. Un jeton sans `sid` est refusé,
comme le montre `SessionlessTokenTests`, et aucun jeton n'est émis pour une session qui n'existe plus. Un
rafraîchissement demande une fois si le compte peut encore se connecter ; la rotation elle-même ne lit jamais le
compte, puisqu'en supprimer un supprime ses autorisations, comme le montre `RefreshTokenRotationTests`. Un jeton émis
avant l'existence d'`auth_time` n'en porte aucun et compte comme une connexion ancienne. `RecentSignInTests`
rafraîchit une session au-delà de cinq minutes et se voit demander de se connecter de nouveau.

Un changement d'identifiants de connexion (mot de passe, second facteur, retrait d'une passkey) termine toutes les
autres sessions ; une réinitialisation de mot de passe ou un changement d'adresse confirmé les termine toutes.

Les sessions terminées dépendent de l'origine du changement. Faits depuis une session, un changement de mot de passe,
l'armement ou l'abandon du second facteur, ou le retrait d'une passkey épargnent cette session, qui vient de prouver
la nouvelle posture ; une réinitialisation ne vient d'aucune session et n'en épargne aucune, pas plus qu'un changement
d'adresse confirmé, que le verrou ou le changement de rôle d'un administrateur, ni qu'un jeton qui ne nomme aucune
session. Le tampon de sécurité fait échouer chaque jeton d'accès à sa validation suivante, mais les jetons de
rafraîchissement sont propres à ce projet et survivent à un renouvellement du tampon. Tout changement d'identifiants
de connexion passe donc par `CredentialInvalidationPolicy`, qui révoque les autorisations, renouvelle le tampon par
`ISecurityStampService` et enregistre le renouvellement, dans cet ordre, comme le montre
`CredentialInvalidationPolicyTests`. Révoquer d'abord fait qu'un renouvellement qui échoue ne laisse quand même aucune
autorisation derrière lui : il réessaie une fois quand une autre requête a écrit le compte entre-temps, puis lève une
exception, et rien n'est enregistré ; un compte déjà disparu n'a pas de tampon à renouveler et n'est pas enregistré
non plus, comme le montre `SecurityStampServiceTests`. Un use case qui révoque aussi un autre identifiant de connexion
le fait avant d'appeler la politique, pour la même raison. Identity renouvelle de lui-même le tampon pour certains de
ces changements, donc le tampon y change deux fois ; aucun use case n'émet de jeton entre les deux. Une nouvelle
opération qui retire un accès appelle la politique plutôt que de renouveler elle-même le tampon. `logout-all` révoque
toutes les autorisations et ne renouvelle rien : le jeton d'accès qui l'a demandé se termine malgré tout avec sa
session.

Une session enregistre le `User-Agent` de son client à sa dernière utilisation, pour qu'un détenteur distingue ses
appareils, et aucune adresse. Terminer une session tient en deux instructions conditionnelles, la famille puis ses
autorisations en cours, jamais en une boucle sur les autorisations, puisque le chemin du rejeu est un chemin qu'un
attaquant peut déclencher à volonté. La rotation ne fait que signaler un jeton consommé comme un rejeu ;
`RefreshAccessToken` décide de ce qu'il coûte : terminer toutes les sessions du compte et enregistrer
`RefreshTokenReplayDetected`, comme il le fait pour un compte qui ne peut plus se connecter.
`SecurityStampRotationTests` et `RefreshTokenTests` rejouent le jeton en circulation après chaque changement ;
`RefreshTokenRotationTests` prouve sur une vraie base de données qu'une seule de deux rotations simultanées l'emporte.

Un jeton d'accès se termine avec sa session, pas à son expiration. Chaque requête lit la famille que nomme son `sid`,
par clé primaire, à côté du compte que lit la vérification du tampon, et refuse le jeton dès que cette famille est
révoquée ou disparue, quelle qu'en soit la cause : `logout`, `logout-all`, la liste des sessions, un changement
d'identifiants de connexion, un rejeu ou le verrou d'un administrateur. Le rafraîchissement du client échoue aussi,
donc il se connecte de nouveau. Une autre session du compte continue de fonctionner, comme le montre
`EndedSessionTokenTests`.

### Second facteur

Une application d'authentification (TOTP), sur les primitives mêmes d'ASP.NET Core Identity. `two-factor/setup`
fournit une clé, `two-factor/confirm` l'arme et renvoie dix codes de récupération à usage unique, montrés une seule
fois. L'armement exige le mot de passe actuel, donc un compte qui ne se connecte que par un fournisseur externe n'en
arme jamais ; le désarmement réauthentifie comme toute opération sensible ci-dessous. Quand le facteur est armé,
`login` répond `twoFactorRequired`, et `login/two-factor` échange le défi et un code contre les jetons. Un défi vit
cinq minutes. Un code faux compte pour le verrouillage d'Identity, dans le compteur qu'alimente un mot de passe faux,
donc `Identity:LockoutMaxFailedAccessAttempts` échecs de l'une ou l'autre sorte verrouillent le compte pendant
`Identity:LockoutDurationInMinutes`, et un code juste remet le compteur à zéro. Un compte verrouillé est refusé avant
la lecture de son code, donc un verrouillage automatique ne remplace jamais le verrou d'un administrateur ;
`login/two-factor` le refuse comme tout autre défi. Comme pour le mot de passe, le compte des échecs suit chaque
réponse, donc quelques codes vérifiés en concurrence peuvent dépasser le seuil avant l'écriture du verrou. Un décompte
qui perd la course face au tampon de concurrence d'Identity est relu et réessayé, trois fois au plus ; un code dont le
décompte perd à chaque fois est refusé sans être compté, ce que vérifie `SecondFactorVerifierTests`. Un code est
accepté une seule fois, comme le demande la RFC 6238 §5.2 : le compte garde une empreinte de chaque code d'application
qu'il a accepté, armement du facteur compris, jusqu'à ce que la fenêtre d'Identity, deux pas de 30 secondes de chaque
côté, se soit refermée sur lui, et le refuse tant qu'elle est gardée. Un code jamais présenté reste acceptable tant
que la fenêtre le contient, même s'il est plus ancien qu'un code déjà accepté.

### Réauthentification

Un appelant connecté prouve de nouveau qui il est avant une opération qui permettrait à une session volée de garder ou
de prendre le compte. `ReAuthenticationPolicy` décide, de la même façon pour chacune d'elles, depuis le
`Common/Policies/` de l'application d'authentification, puisque les features qu'elle protège l'appellent toutes : le
mot de passe actuel, plus un code de second facteur ou de récupération quand le second facteur est armé ; pour un
compte sans mot de passe, une connexion de moins de cinq minutes, lue dans `auth_time`, qu'un rafraîchissement ne
renouvelle pas. Une preuve absente ou fausse répond `400` en nommant `currentPassword` ou `twoFactorCode` ; une
connexion trop ancienne répond `401` `auth.account.reAuthenticationRequired` avec
`WWW-Authenticate: Bearer error="insufficient_user_authentication", max_age=300`, comme le veut la RFC 9470, et le
client se connecte de nouveau plutôt que de rafraîchir, ce qui garderait l'ancien `auth_time`. L'erreur porte la
fenêtre de la politique, et la traduction des erreurs de l'API écrit l'en-tête à partir d'elle, donc chaque opération
que la politique protège répond de la même façon et déclare ce `401` dans le document OpenAPI. Le mot de passe passe
par `SignInManager.CheckPasswordSignInAsync`, comme à la connexion : un mot de passe ou un code faux compte pour le
verrouillage, un mot de passe stocké avec d'anciens paramètres de hachage est haché de nouveau avec les paramètres
actuels, et une adresse qui n'est plus confirmée est refusée. Un compte verrouillé répond `403`
`auth.account.lockedOut`. Une session volée peut donc verrouiller exprès son détenteur : le rafraîchissement vérifie
le verrouillage, donc le voleur perd la session, et le détenteur attend la fin de `Identity:LockoutDurationInMinutes`.
Seule la tentative qui verrouille le compte est enregistrée comme `AccountLockedOut` : essayer de nouveau un compte
verrouillé, verrou d'un administrateur compris, n'enregistre aucun nouveau verrouillage.

La politique protège la suppression du compte, le changement de son adresse e-mail, le désarmement du second facteur,
et l'enregistrement ou le retrait d'une passkey. Une nouvelle opération de ce genre appelle la politique plutôt
que de vérifier une preuve à elle, et l'adaptateur derrière elle n'en vérifie aucune non plus. L'armement du second
facteur et le changement du mot de passe demandent à la politique le seul mot de passe actuel, quelle que soit l'heure
de connexion, donc un mot de passe faux y compte aussi, et Identity le lit encore une fois en écrivant le nouveau mot
de passe. Un compte sans mot de passe n'arme jamais le facteur, ce sur quoi s'appuie la règle d'un tel compte.
`ReAuthenticationPolicyTests` vérifie la règle ; `ReAuthenticationServiceTests` pour le mot de passe, et
`TwoFactorServiceReAuthenticationTests` pour le code, que la politique vérifie par le port du second facteur,
distinguent un compte verrouillé avant la tentative d'un compte que la tentative verrouille ; `RecentSignInTests`
rafraîchit une ancienne session d'un compte sans mot de passe et se voit refuser une passkey, son retrait et la
suppression, et `EmailChangeFlowTests` change l'adresse d'un tel compte qui vient de se connecter.
`TwoFactorReplayTests` rejoue un code déjà utilisé à la connexion et en réauthentification, `TwoFactorLockoutTests`
verrouille un compte par ses codes, un à la fois et en parallèle, et `PasswordReAuthenticationTests` le verrouille par
ses mots de passe, dans une réauthentification et à un changement de mot de passe, hache de nouveau un mot de passe
aux paramètres dépassés et refuse une adresse qui n'est plus confirmée.

### Passkeys

WebAuthn sur ASP.NET Core Identity. L'enregistrement prend deux appels (`passkeys/register/options`, puis
`passkeys/register`) et [réauthentifie](#réauthentification) l'appelant. La connexion prend deux appels anonymes
(`passkeys/sign-in/options`, puis `passkeys/sign-in`). Une passkey avec vérification de l'utilisateur est une
connexion entière, donc elle ne demande jamais le second facteur. L'état de la cérémonie voyage scellé jusqu'au
client, vit cinq minutes et se dépense une seule fois.

Identity garde l'état entre les deux appels dans un cookie, or cette API ne pose aucun cookie pour l'état de la
cérémonie et ne garde aucune session entre les appels, donc le client le porte : un protecteur de données limité dans
le temps le scelle sous un usage propre à chaque sorte de cérémonie et, pour un enregistrement, à chaque compte,
pendant `Passkey:CeremonyLifetime`. Il est dépensé à sa première présentation, avant toute vérification, par une seule
insertion dont la clé est son empreinte. La base de données décide donc laquelle de deux présentations l'emporte, sur
n'importe quelle instance, et un état capturé ne peut pas connecter deux fois, même avec une passkey synchronisée qui
ne tient aucun compteur de signatures. Un état réécrit, expiré, de la mauvaise sorte ou déjà dépensé est refusé comme
une cérémonie qui ne se vérifie pas.

Les cérémonies exigent la vérification de l'utilisateur, qu'aucun réglage n'assouplit, donc la possession et le
contrôle de l'utilisateur ont lieu ensemble : les deux facteurs qu'apportent un mot de passe et un code. Enregistrer
une passkey ne termine aucune session, et réauthentifier d'abord empêche une session volée, même rafraîchie
pendant des heures, d'enregistrer la passkey de son voleur. En retirer une réauthentifie aussi, et compte comme un
changement de mot de passe, qui renouvelle le tampon et termine toutes les autres sessions.
`PasskeyCeremonyStateTests` refuse les états altérés, étrangers, de la mauvaise sorte et déjà dépensés avec un
vérificateur qui accepte tout, donc seul l'état peut être la cause du refus ; `CompletePasskeySignInTests` vérifie la
règle de connexion.

### Se connecter avec Google, Microsoft ou Apple

Le client mène le parcours d'autorisation du fournisseur avec PKCE et envoie l'`id_token` à
`POST /api/v1/auth/login/external`. L'API le vérifie avec les clés publiées du fournisseur et émet ses propres jetons,
avec les mêmes formes de `status` que `login`, plus `accountCreated`. Un seul adaptateur sert tous les fournisseurs
OpenID Connect : en ajouter un est une entrée sous `ExternalIdentity:Providers`, sans secret. Une identité est liée
par le couple (fournisseur, sujet) ; un compte existant n'est lié automatiquement que si le fournisseur et le compte
ont tous deux prouvé l'adresse. Une identité dont l'adresse prouvée est détenue par un compte non confirmé crée un
compte à sa place, le compte remplacé étant enregistré et annoncé comme un compte supprimé, et termine les
inscriptions en attente de l'adresse ([inscription](comptes.md#inscription-et-confirmation-de-ladresse-e-mail)). Un second
facteur armé s'applique toujours.

Le fournisseur prouve l'adresse par le claim que son entrée nomme dans `EmailVerifiedClaim`, `email_verified` par
défaut, lu comme le booléen JSON `true` ou la chaîne `"true"`. Toute autre valeur, ou l'absence de claim, laisse
l'adresse non prouvée, et une identité dont l'adresse n'est pas prouvée ne crée aucun compte ni n'est liée à aucun.
Google envoie `email_verified` comme un booléen et Apple comme un booléen ou la chaîne `"true"`, donc les deux
fonctionnent avec la valeur par défaut. Entra ID n'envoie jamais `email_verified` : son inscription d'application
ajoute `email` et `xms_edov` au jeton d'identité comme claims optionnels, et l'entrée du fournisseur fixe
`EmailVerifiedClaim` à `xms_edov`. `ExternalIdentityVerifierTests` vérifie les deux lectures et le claim configuré.

Chaque connexion porte un nonce. Le client tire une valeur aléatoire, donne au fournisseur son SHA-256 en hexadécimal
minuscule comme paramètre `nonce`, et envoie la valeur elle-même comme `nonce` à côté de l'`id_token`. L'API refuse un
jeton dont le claim `nonce` n'est pas cette empreinte, donc un jeton émis pour une autre connexion est refusé, et le
fournisseur ne voit jamais la valeur, comme dans les parcours OpenID Connect natifs d'Apple et de Firebase. Un
fournisseur dont le SDK ne laisse pas le client fixer le nonce, comme MSAL sur mobile, met `RequireNonce` à `false`
dans son entrée : une connexion par lui peut alors omettre `nonce`, et celle qui l'envoie est toujours vérifiée. Cette
entrée renonce à ce lien : qui obtient un de ses jetons non dépensés, dans un journal ou une autre application du même
client id, se connecte une fois comme son utilisateur avant que son détenteur ne le fasse. Le réglage reste donc à
`true` partout où le fournisseur accepte un nonce.

Un jeton qui se vérifie est ensuite dépensé par une seule insertion dont la clé est l'empreinte de sa partie signée,
l'en-tête et la charge utile, comme l'est l'état d'une passkey, donc un même `id_token` connecte une seule fois,
sur n'importe quelle instance. La signature est laissée hors de la clé parce qu'une signature ECDSA peut être réécrite
en une autre, valide pour le même jeton. Sa ligne vit jusqu'à deux tolérances d'horloge après l'expiration du jeton,
le plus tard où une instance dont l'horloge a une tolérance de retard pourrait encore l'accepter, et la connexion
externe suivante la supprime, donc aucune tâche ne tourne. La vérification de la durée de vie et la purge lisent la
même horloge. `ExternalIdentityVerifierTests` vérifie le nonce et son réglage, l'usage unique sous une signature
réécrite, les bornes de la durée de vie et la purge ; `SpentExternalTokenTableTests` vérifie l'insertion qui décide,
sur la base de données du projet.

### Navigateurs : le cookie du jeton de rafraîchissement

Un client qui envoie `X-Refresh-Token-Mode: cookie` sur `login`, `login/two-factor`, `login/external`,
`passkeys/sign-in`, `register/verify`, `refresh` et `logout` reçoit le jeton de rafraîchissement dans le cookie
`refresh_token` (`HttpOnly`, `Secure`, `SameSite=Strict`) au lieu du corps. Son chemin est celui des routes
d'authentification de la version par laquelle la requête est arrivée, `/api/v1/auth` pour la version 1, donc un client
d'une version ultérieure rafraîchit sous les routes de cette version. Le cookie n'est lu qu'à côté de cet en-tête, qui
est la défense contre les requêtes venues d'un autre site ; `refresh` et `logout` ne prennent alors aucun corps. Tout
projet à comptes locaux répond à l'en-tête, avec ou sans app web, et un client qui ne l'envoie jamais fonctionne comme
ci-dessus.

Un navigateur ne peut pas garder un jeton de rafraîchissement là où un script le lit : une faille de cross-site
scripting lit aussi `localStorage`, et le jeton survit à la page pendant des jours. Ainsi, une faille dans la page
peut utiliser le jeton d'accès tant que la page vit, mais jamais garder la session. Le cookie est limité à l'hôte et
ne porte pas de préfixe `__Host-`, qui imposerait `Path=/` et l'enverrait avec chaque requête. `SameSite=Strict`
arrête les autres sites, mais un autre port du même hôte est le même site ; ce qu'une telle page ne peut pas faire,
c'est envoyer un en-tête personnalisé avec des identifiants de connexion, puisque la requête passe par une requête
préliminaire (preflight) et que la politique CORS n'autorise jamais les identifiants de connexion. Les use cases
voient une chaîne : `BrowserSession`, dans la couche API, est seul à connaître le cookie. Toute valeur de l'en-tête
autre que `cookie` est un `400`. Un backend-for-frontend qui garderait tous les jetons sur un serveur épargnerait le
cookie au navigateur, au prix d'un serveur à côté de chaque application monopage, que nginx sert seul. L'ingress du
déploiement envoie HSTS, ce qui empêche une page en HTTP simple de planter un cookie de ce nom. `BrowserSessionTests`
et `RefreshTokenCookieTests` vérifient le cookie, l'en-tête et les refus. Une app de navigateur servie depuis un autre
site que l'API est refusée par `SameSite=Strict`, et demande de revoir ce mode.

Les apps web monopages de ce projet utilisent ce mode par le paquet `api-client` : le jeton d'accès reste dans une
variable, le cookie porte le jeton de rafraîchissement, et un seul rafraîchissement tourne à la fois. Une app rendue
sur le serveur n'utilise ni l'un ni l'autre : son serveur se connecte en mode corps, garde les deux jetons, et donne
au navigateur un cookie de session à lui. La façon dont une app se connecte est dans
[Front web](front-web.md#se-connecter).

## Rôles et politiques

L'autorisation refuse par défaut : chaque endpoint exige un appelant authentifié, sauf s'il porte `[AllowAnonymous]`
([Pipeline des requêtes](../architecture/pipeline-des-requetes.md#autorisation)). La propriété est vérifiée dans
chaque requête en base, jamais par une politique ([ADR 0004](../decisions/0004-la-propriete-est-dans-la-requete.md)) ;
pour le contenu d'un espace, l'accès vient de l'espace ([accès aux espaces](../architecture/acces-aux-espaces.md)).

Une seule politique, `Administrator`, protège les routes d'administration et de maintenance. Elle exige le rôle
`Admin`, tenu dans le schéma d'identité et accordé par `PUT /api/v1/auth/accounts/{userId}/roles/Admin` par un autre
administrateur, ou par les données de départ en développement ([Comptes](comptes.md#données-de-départ-en-développement)).

Une nouvelle politique est une constante à côté d'`Administrator` dans
`src/Presentation/H.Presentation.Core/Common/Security/AuthorizationPolicies.cs` et un appel à `AddPolicy` là où le
module compose son authentification. Une politique protège une route ou une page du host, jamais un use case, donc un
host qui expose un use case d'administration y remet la politique
([Pipeline des requêtes](../architecture/pipeline-des-requetes.md#autorisation)).

## Réglages

| Section | Ce qu'elle règle |
|---|---|
| [`Jwt`](../reference/configuration.md#jwt) | la clé de signature (un secret, 32 octets au moins), l'émetteur, l'audience, la durée de vie du jeton d'accès |
| [`RefreshToken`](../reference/configuration.md#refreshtoken) | la durée de vie du jeton de rafraîchissement, la borne d'une session et la durée pendant laquelle les lignes expirées sont gardées |
| [`Identity`](../reference/configuration.md#identity) | la politique de mot de passe et le verrouillage |
| [`TwoFactor`](../reference/configuration.md#twofactor) | la durée de vie du défi, les codes faux permis, les codes de récupération, le libellé que montre une application d'authentification |
| [`Passkey`](../reference/configuration.md#passkey) | le domaine de la partie de confiance et la durée de vie de la cérémonie |
| [`ExternalIdentity`](../reference/configuration.md#externalidentity) | les fournisseurs dont l'API accepte l'`id_token` |
| [`RateLimiting`](../reference/configuration.md#ratelimiting) | `AuthenticationPermitLimit`, le budget par adresse des routes de connexion |

La section `Identity` est la seule politique de mot de passe : Identity l'applique à l'inscription, au changement et à
la réinitialisation, et ses refus reviennent sur le champ du mot de passe. Les validateurs de requête ne vérifient que
la présence et un plafond de 256 caractères. La longueur a un plancher de 8 que la configuration ne peut pas abaisser.

`Passkey:ServerDomain` se fixe une seule fois, avant le premier enregistrement : le changer invalide toutes les
passkeys.

## Tests

Les parcours tournent sur la vraie base de données du projet dans `tests/Integration/H.Api.IntegrationTests/Auth/`
(inscription, second facteur, passkeys, changements de mot de passe et d'adresse). Les garanties ont chacune un
test dans `tests/Integration/H.Api.IntegrationTests/Security/` : `LoginUniformityTests` (une seule réponse, une seule
durée), `RefreshTokenTests` et `RefreshTokenCookieTests` (rotation, rejeu, cookie), `SecurityStampRotationTests`,
`AccountLockoutTests`, `PasswordPolicyTests`, `DefaultDenyAuthorizationTests` et `AdministratorPolicyTests`.

## Décisions

- [0004 La propriété est dans la requête](../decisions/0004-la-propriete-est-dans-la-requete.md)
