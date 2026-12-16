---
type: decision
title: 1006. Un invité n'est pas un compte
description: Pourquoi une personne qui joue une seule fois est reconnue par un accès et un cookie à elle, sans compte caché.
status: Accepted
---

# 1006. Un invité n'est pas un compte

Status: Accepted

## Contexte

Un joueur de passage ouvre un lien, donne un nom et entre dans la partie. Lui demander un compte ferait fuir une
partie de la table. Il faut pourtant le reconnaître d'une requête à l'autre, pouvoir le retirer sans toucher aux
autres, et effacer ses données peu après la partie.

## Décision

- Le lien est une invitation. Chaque personne non membre qui ouvre un lien de session reçoit **son propre accès**,
  limité à cette session.
- Sans compte, cet accès est reconnu par un **cookie `HttpOnly` réservé aux invités**.
- Le cookie porte un **jeton aléatoire**, dont le serveur ne garde que l'empreinte. Il y en a un par accès. Ses
  attributs sont dans [l'accès aux espaces](../architecture/acces-aux-espaces.md#le-cookie-dinvité).
- L'accès est relu à chaque requête : le MJ le retire, et il ne vaut plus rien.
- Le cookie n'ouvre que les routes prévues pour les invités. Ailleurs, la personne n'est pas connectée : `401`.
- Si la personne crée un compte ou se connecte, l'accès est relié à ce compte. Elle ne devient membre qu'avec l'accord
  du propriétaire, et la demande ne part que si elle choisit « Créer un compte » depuis sa vue de joueur (R-SPA-53).
- Dans le code, l'invité est porté par une abstraction à part de `ICurrentUser`, qui ne connaît que les comptes.

Rien n'est codé. Des tests d'intégration vérifieront la révocation immédiate et le refus hors des routes d'invité. Les
règles sont dans [la feature espaces](../features/espaces/regles.md).

## Solutions écartées

- **Un compte anonyme, créé en silence.** Tout le code des comptes servirait tel quel. Mais la base se remplirait de
  comptes sans adresse, et une seule route mal gardée leur ouvrirait ce qui est réservé aux vrais comptes.
- **Le lien comme clé d'accès.** Rien à enregistrer, mais toute la table partage le lien : retirer une personne
  obligerait à exclure tout le monde.
- **Un jeton signé, gardé par le script de la page.** Pas de lecture en base, mais il resterait valable après une
  révocation, et un script malveillant pourrait le voler.

## Conséquences

- L'API connaît deux sortes d'appelants. Chaque route dit si elle accepte les invités.
- Un cookie part tout seul avec la requête : il faut une défense contre les requêtes venues d'un autre site.
  Le cookie est `SameSite=Lax`, et l'origine est vérifiée sur les écritures.
- Une personne peut suivre deux sessions dans le même navigateur.
- Effacer ses cookies fait perdre l'accès. Le lien permet d'en demander un autre.
- Le serveur décide de la fin de l'accès, pas la durée du cookie.

## Quand cette décision ne s'applique pas

- Une personne déjà connectée : son accès est relié à son compte, et le cookie d'invité ne sert pas.
- Le lien d'un espace : il crée un membre, et demande toujours un compte.

## À revoir quand

Les invités doivent garder quelque chose d'une partie à l'autre sans créer de compte.
