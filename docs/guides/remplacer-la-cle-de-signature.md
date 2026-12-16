---
type: guide
title: Remplacer la clé de signature
description: Comment remplacer la clé qui signe les jetons d'accès sans refuser un appelant connecté.
---

# Remplacer la clé de signature

## Quand

La clé qui signe les jetons d'accès, `Jwt:Key`, est remplacée : à échéance régulière, quand une personne qui la
détenait s'en va, ou parce qu'elle a fuité. À la fin, chaque nouveau jeton d'accès est signé avec la nouvelle
clé, et aucun appelant connecté n'a été refusé en chemin.

Un jeton d'accès est un JWT HS256 signé avec `Jwt:Key`. Chaque host qui émet des sessions
([les hosts qui détiennent la clé de signature](../features/authentification.md#les-hosts-qui-détiennent-la-clé-de-signature))
accepte un jeton signé avec `Jwt:Key` ou avec l'une des `Jwt:PreviousKeys`, et ne signe qu'avec `Jwt:Key` ;
[la référence de configuration](../reference/configuration.md#jwt) contient les règles imposées à chaque clé.

Un jeton ne porte aucun identifiant de clé et aucun document JWKS ne publie les clés : chaque host qui valide un
jeton détient déjà le secret, et essayer une ou deux clés HS256 ne coûte rien. Un `kid`, lui, devrait être
nommé, stocké et tenu à jour sur chaque host, et un endpoint JWKS est une route, un cache et un dépôt de clés de
plus à faire tourner. Remplacer la clé sur place refuserait chaque appelant une fois par rotation, et des
instances qui redémarrent une à une refuseraient les jetons les unes des autres ; un dépôt de clés partagé par
les hosts, comme le trousseau Data Protection, permettrait une rotation sans redémarrage, au prix d'un dépôt que
chaque host doit atteindre avant de pouvoir valider un jeton. Une partie qui ne détient aucun secret et doit
valider les jetons demande plutôt une clé asymétrique et un jeu de clés publié.

| Ce que détient un appelant | Ce que la rotation lui fait |
|---|---|
| Un jeton d'accès | accepté jusqu'à son expiration tant que sa clé figure dans `Jwt:PreviousKeys`, refusé une fois la clé retirée |
| Un jeton de rafraîchissement | rien : c'est une valeur aléatoire stockée hachée, jamais signée avec la clé, donc chaque session survit ([sessions](../features/authentification.md#sessions)) |
| Une clé d'accès, ou un cookie de session que garde un host à rendu serveur | rien : une clé d'accès est une valeur aléatoire stockée hachée, et un cookie est protégé par les clés Data Protection de son host ; aucun des deux n'est signé avec cette clé |

Une clé qui a fuité est l'exception : les jetons qu'elle a signés doivent cesser de marcher aussitôt, donc elle
ne va jamais dans `Jwt:PreviousKeys`. Définir la nouvelle `Jwt:Key` seule ; un appelant refusé avec `401` se
rafraîchit, et obtient un jeton signé avec la nouvelle clé, puisque la fuite n'a exposé aucun jeton de
rafraîchissement.

## Étapes

1. Générer la nouvelle clé, de 32 octets au moins : `openssl rand -base64 48`.
2. Sur chaque host qui émet des sessions, donner à `Jwt__Key` la nouvelle clé et à `Jwt__PreviousKeys__0`
   l'ancienne, depuis le coffre de secrets que lit le déploiement, puis redémarrer les hosts : les options sont
   lues une fois, au démarrage. Un host refuse de démarrer quand une clé précédente fait moins de 32 octets, est
   la clé de développement hors de Development, est égale à `Jwt:Key` ou en répète une autre, et il nomme
   `Jwt:PreviousKeys:<n>`.
3. Attendre au moins `Jwt:AccessTokenLifetimeInMinutes`, plus les 30 secondes de décalage d'horloge que permet
   la validation, après que le dernier host a commencé à signer avec la nouvelle clé : aucun jeton signé avec
   l'ancienne clé n'est alors encore valide.
4. Retirer `Jwt__PreviousKeys__0` et redémarrer les hosts.

Plusieurs instances d'un même host qui redémarrent une à une portent un moment les deux configurations, et une
instance encore sur l'ancienne clé refuserait un jeton signé par une instance redémarrée. Faire une étape de
plus avant l'étape 2 : donner à `Jwt__PreviousKeys__0` la nouvelle clé sur chaque instance, garder `Jwt__Key`
telle quelle, et les redémarrer toutes. Chaque instance accepte alors la nouvelle clé avant qu'une seule ne
signe avec elle.

La pile locale ne définit aucune clé précédente : pour y faire une rotation, ajouter `Jwt__PreviousKeys__0` à
côté de `Jwt__Key` dans chaque service de `docker-compose.yml` qui la détient, et la retirer ensuite.

## Vérifier

Un jeton d'accès émis avant l'étape 2 répond encore `200` sur une route protégée après l'étape 2, jusqu'à son
expiration :

```bash
curl -i -H "Authorization: Bearer <token issued before step 2>" http://localhost:8080/api/v1/auth/me
```

Un host démarré avec `Jwt__PreviousKeys__0` égale à sa propre `Jwt__Key` s'arrête avant de servir et nomme
`Jwt:PreviousKeys:0`. `SessionTokenVerifierTests` tient que le jeton d'une clé précédente est accepté, qu'une
clé qui n'est plus listée est refusée et qu'un nouveau jeton est signé avec `Jwt:Key` ;
`JwtOptionsValidatorTests` tient chaque refus.

## Annuler

La rotation se fait dans l'autre sens : remettre l'ancienne clé comme `Jwt:Key`, lister la nouvelle dans
`Jwt:PreviousKeys` jusqu'à l'expiration des jetons qu'elle a signés, puis la retirer.
