---
type: reference
title: Validation juridique avant l'ouverture
description: Les questions qu'un juriste en droit européen doit trancher avant l'ouverture au public, et l'ordre des documents à produire.
---

# Validation juridique avant l'ouverture

Aucun test ne peut répondre à ces questions. Elles bloquent la [cohorte
pilote](../../../../conception/decouverte/plan-de-recrutement.md#la-cohorte-pilote), qui joue de vraies parties, et
l'ouverture au public, pas le développement. Aucun juriste n'a encore été saisi : il le sera pendant J2. L'ouverture
se fait en France d'abord.

## Les cinq questions

| # | Question | Position de la conception | Si elle est refusée |
|---|---|---|---|
| 1 | Le service vise-t-il des enfants ? L'article 8 s'applique-t-il, alors que les comptes reposent sur le contrat et les invités sur l'intérêt légitime ? Quel âge par pays (15 ans en France) ? Un mineur peut-il accepter les conditions ? | Service tout public, 16 ans attestés par prudence, sans vérification | Vérifier l'âge, ou recueillir l'accord d'un parent |
| 2 | Haversack est-il sous-traitant du MJ pour le contenu qui décrit d'autres personnes (art. 28) ? L'espace personnel est-il concerné ? | Sous-traitant, au moins pour les espaces partagés | Haversack devient responsable, et doit informer ces personnes |
| 3 | L'intérêt légitime tient-il pour le nom des invités, et pour les contributions gardées après un départ ? | Oui, données minimes et autres membres à protéger ([arguments](#le-nom-dun-invité)) | Revoir la base du nom, ou effacer les contributions |
| 4 | Peut-on effacer tout l'espace personnel avec le compte, sans délai (art. 17) ? | Oui, personne d'autre n'y a accès | Prévoir un délai ou un avertissement |
| 5 | Comment traiter une adresse utilisée par quelqu'un qui ne la possède pas ? | La question a presque disparu : un compte naît après la preuve de l'adresse ([inscription](../../../features/comptes.md#inscription-et-confirmation-de-ladresse-e-mail)) | Confirmer que rien ne reste à traiter |

### Le nom d'un invité

Ébauche d'arguments pour l'intérêt légitime, que le juriste doit peser et compléter :

- **Nécessaire** : sans nom, la table ne sait pas qui est là. C'est le seul identifiant demandé.
- **Proportionné** : la personne le donne elle-même, un pseudonyme suffit, et aucun profil n'en est tiré.
- **Attendu** : autour d'une table de jeu de rôle, on s'attend à être reconnu par un nom.

Deux autres bases sont écartées :

- **Le consentement** se retire à tout moment : il faudrait alors effacer le nom en pleine partie.
- **Le contrat** lie Haversack au MJ. L'invité, qui entre sans s'inscrire, n'en a pas avec Haversack.

## Questions liées

- Le texte libre d'un MJ peut contenir des données sensibles sur ses joueurs (art. 9). Que doit faire Haversack,
  au-delà d'une consigne ?
- Une [analyse d'impact](analyse-d-impact.md) et un délégué à la protection des données sont-ils obligatoires ?
- La suppression immédiate des espaces partagés du propriétaire est-elle équitable pour les autres membres ?
- Garder 90 jours un journal de sécurité avec l'adresse IP est-il proportionné ?
- Les compteurs d'usage écrits dans le navigateur demandent-ils un consentement ?
- Compter les ouvertures d'un document partagé, sans dire par qui, doit-il être annoncé aux joueurs et aux invités ?
- La demande d'un invité sur ses données peut-elle reposer sur la seule confirmation du MJ
  ([procédure](procedure-droits-invites.md#vérifier-lidentité)) ?
- Le texte affiché à la suppression du compte, sur la copie qui peut rester 30 jours dans les sauvegardes,
  convient-il ?
- Quelle base légale et quelle information pour les entretiens et la cohorte pilote
  ([registre](registre-des-traitements.md#traitements), PR-16) ?
- L'export d'un espace suffit-il pour la portabilité ?
- Effacer un compte après 24 mois sans connexion, 30 jours après un e-mail, est-ce la bonne durée ?
- L'accord de sous-traitance peut-il s'accepter avec les conditions générales, comme prévu ?
- Quels textes s'appliquent au paiement, quand l'offre Pro arrivera ?

## Ordre des livrables

```mermaid
flowchart LR
    B["1. Bases légales"] --> Q["2. Cinq questions"]
    Q --> D["3. Accord de<br/>sous-traitance"]
    D --> P["4. Politique de<br/>confidentialité"]
    P --> M["5. Mentions à<br/>la collecte"]
    P --> R["6. Registre final"]
```

| # | Livrable | Point de départ | État |
|---|---|---|---|
| 1 | Base légale de chaque traitement | [Registre](registre-des-traitements.md) | Proposée |
| 2 | Réponses aux cinq questions | Cette page | À valider |
| 3 | Accord de sous-traitance | [Plan](plan-de-l-accord-de-sous-traitance.md) | À rédiger |
| 4 | Politique de confidentialité | [Brouillon](public/politique-confidentialite.md) | Brouillon |
| 5 | Textes courts à l'inscription et à l'entrée d'un invité | [Règles](../../../features/espaces/regles.md#données-personnelles-des-invités) | À rédiger |
| 6 | Registre | [Registre](registre-des-traitements.md) | Conception |

Cet ordre est une proposition ; le juriste peut le changer. Les
[conditions d'utilisation](public/cgu.md) et les [mentions légales](public/mentions-legales.md) demandent
aussi sa relecture, et l'identité de l'éditeur.
