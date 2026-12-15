---
type: reference
title: Analyse d'impact
description: Les risques du produit pour les personnes dont il traite les données, les mesures faites ou prévues, et ce qui reste sans réponse.
---

# Analyse d'impact

**Première version, non validée.** Un juriste doit dire si une analyse d'impact (AIPD) est obligatoire. Elle
est faite ici par prudence.

## Pourquoi cette analyse

Le produit garde du texte libre qui peut décrire de vraies personnes. Il accueille des personnes sans compte,
et peut attirer des mineurs. En revanche, il ne note personne, ne décide rien automatiquement et n'affiche
pas de publicité. Les traitements sont dans [le registre](registre-des-traitements.md).

## Nécessité et proportion

| Question | Réponse |
|---|---|
| Collecte-t-on le minimum ? | Un compte demande une adresse et un nom d'affichage. Un invité donne seulement un nom. Le mode local ne demande rien |
| La durée est-elle limitée ? | Oui, sauf les lignes « à décider » de [Conservation et effacement](conservation-et-effacement.md#durées) |
| La personne est-elle informée ? | Prévu, dans la politique de confidentialité et à côté des champs |
| Peut-elle exercer ses droits ? | Prévu dans l'application, et par une [procédure](procedure-droits-invites.md) pour les invités |

## Risques et mesures

La gravité et la vraisemblance ne sont pas cotées : aucune échelle n'a été choisie.

| Réf. | Risque pour la personne | Mesures | État |
|---|---|---|---|
| IR-01 | Un nouvel invité lit les notes privées de l'ancien joueur du même personnage | Notes lues par leur auteur seul ; notes supprimées avec le compte | Après le MVP, avec les notes des joueurs |
| IR-02 | Une personne est reconnue après la suppression de son compte | Nom effacé ; aucun journal ne relie compte et adresse ; sauvegardes limitées dans le temps | Journaux faits, le reste prévu |
| IR-03 | Une donnée à effacer est gardée, ou une donnée à garder est détruite | Effacement immédiat, politique écrite par feature, balayage de rattrapage | Mécanisme fait, politiques prévues |
| IR-04 | Le nom ou l'adresse IP d'un invité reste sans raison | Purge à 90 jours et à 30 jours, sans dépendre de l'espace. Reste une faille : une session jamais terminée ([conservation](conservation-et-effacement.md#durées)) | Prévu, à compléter |
| IR-05 | Quelqu'un se fait passer pour un invité et obtient ses données | Aucune méthode de vérification n'est choisie | À décider |
| IR-06 | Un compte est détourné | Preuve de l'adresse avant le compte, verrouillage, second facteur, sessions révocables | Fait |
| IR-07 | Un contenu privé ou secret est lu sans droit | Accès décidé à un seul endroit, visibilité dans la requête, signal sans contenu | Prévu |
| IR-08 | Un tiers apprend qu'une adresse a un compte | Réponses identiques dans tous les cas | Fait |
| IR-09 | La mesure d'usage laisse sortir un contenu | Compteurs sans contenu, gardés sur l'appareil jusqu'à une migration confirmée | Prévu |
| IR-10 | Un mineur utilise le service sans protection | Attestation d'au moins 16 ans, sans vérification | Prévu, suffisance à valider |
| IR-11 | L'adresse d'une personne est gardée après sa suppression | L'e-mail de confirmation part avant ; aucune adresse n'est gardée | Adresse effacée : fait. E-mail : prévu |
| IR-12 | Un MJ note une donnée sensible sur une personne réelle : santé, croyances, orientation (art. 9) | Consigne dans les conditions d'utilisation ; Haversack ne lit pas le contenu | Aucune mesure technique, à valider |

Les protections techniques sont décrites dans [Sécurité](../securite.md).

## Ce qui reste

- **IR-05** est le seul risque sans aucune mesure. Tant que la méthode n'est pas choisie, une demande dont
  l'auteur n'est pas certain ne doit pas donner accès à des données.
- **IR-02** ne disparaît pas : un texte gardé peut désigner son auteur, et le journal de sécurité garde une
  adresse IP jusqu'à 90 jours.
- **IR-10** dépend de l'avis du juriste.
- Une personne décrite dans le texte d'un MJ ne le sait pas forcément. Les conditions d'utilisation
  demanderont au MJ d'en répondre.

## Pour terminer l'analyse

1. Choisir une échelle de gravité et de vraisemblance, puis coter chaque risque.
2. Faire valider l'obligation, les bases légales et les risques restants.
3. Recueillir l'avis de quelques MJ et joueurs.
4. La revoir à chaque nouveau traitement, et avant l'ouverture.
