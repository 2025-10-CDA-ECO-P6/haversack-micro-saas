# Plan de recrutement

Trouver les personnes à interroger, puis celles qui essaieront Haversack. Les questions et la conduite d'un
entretien sont dans le [guide d'entretien](guide-d-entretien.md) ; les seuils à atteindre, dans la
[vision](../vision/vision.md).

**État en décembre 2026** : rien n'est commencé. Les nombres et les délais de cette page sont des propositions.

## Deux groupes, deux moments

| Groupe | Qui | Combien | Quand | Sert à |
|---|---|---|---|---|
| Entretiens | 10 MJ et 5 joueurs, selon les [quotas du guide](guide-d-entretien.md#2-profils-à-interviewer) | 15 | Dès maintenant, sans attendre de code | Vérifier que les personas et les problèmes existent |
| Cohorte pilote | MJ qui ont une partie prévue dans le mois | 20 au départ, avec leurs tables | Après J2, aux [conditions](#la-cohorte-pilote) données plus bas | Avant J3, mesurer H1, H2 et, pour H5, le seul besoin de sauvegarde en ligne. Après J3, H3, H4 et le reste de H5 |

Vingt MJ, parce que H5 attend 10 % de conversions : avec cinq personnes, une seule ferait 20 %. Même à vingt,
un pourcentage reste fragile. Il se lit toujours avec les entretiens.

Les entretiens donnent dix MJ au plus, si tous acceptent l'essai. Les autres se cherchent par les mêmes canaux.

H5 se lit à 90 jours. Une décision marché prise plus tôt s'appuie donc sur une mesure incomplète.

## Où chercher

| Canal | Profils | Comment |
|---|---|---|
| Entourage et tables connues | Tous | Deux personnes au plus : un proche dit rarement ce qui déplaît |
| Associations et boutiques de jeu de Toulouse | MJ débutant, MJ de convention, joueur occasionnel | Passer à une soirée, laisser une affichette |
| Discord et forums francophones | MJ expérimenté, MJ débutant | Demander l'accord des modérateurs avant de publier |
| Conventions | MJ de convention, joueur occasionnel | Prendre rendez-vous sur place, interroger après |
| Les MJ déjà interrogés | Joueur régulier | Demander un joueur de leur table |

Pas plus de cinq personnes par canal : sinon, on mesure un groupe et non des MJ.

## Le message

> Bonjour, je prépare un outil pour les maîtres de jeu. Avant de le construire, je cherche à comprendre comment
> vous préparez et menez vos parties aujourd'hui. L'échange dure 45 minutes, en ligne ou sur place. Il n'y a rien
> à vendre ni à tester. Seriez-vous d'accord pour en parler ?
>
> Je garde seulement votre prénom ou un pseudonyme, un moyen de vous joindre et votre profil de jeu, pour organiser
> l'échange. Je les efface à la fin de l'essai, ou dès que vous me le demandez.

Il ne décrit pas le produit : la personne répondrait sur l'idée, et non sur ses habitudes.

Avant d'accepter quelqu'un, trois questions : combien de parties menées cette année, avec quels outils, et quand
est la prochaine. Une personne sans partie récente n'est pas retenue.

## Le déroulement

| Semaine | À faire | Fini quand |
|---|---|---|
| 1 | Publier sur trois canaux, demander aux proches, écrire aux associations | 5 rendez-vous pris |
| 2 et 3 | Mener 8 entretiens, faire le compte rendu le jour même | 8 comptes rendus |
| 3 | Relire les 8 ensemble, revoir les questions qui n'apprennent rien | Une page de constats |
| 4 à 6 | Mener les 7 autres, en visant les profils manquants | Les quotas sont atteints |
| 6 | Écrire la synthèse par hypothèse, et corriger les personas | [Les résultats](entretiens/README.md) sont remplis |

**Si la semaine 2 commence avec moins de trois rendez-vous**, ajouter un canal. Ne pas baisser les critères.

**Pour un jury proche**, cinq entretiens menés et relus valent mieux que quinze annoncés. Dire combien ont eu
lieu, et ce qu'ils ont contredit.

## La cohorte pilote

Elle joue de vraies parties, avec les données de vraies personnes. Elle commence seulement quand le juriste a donné
son avis, que les sauvegardes sont en place et que le disque du serveur est chiffré
([déploiement](../../docs/reference/dossier-projet/dossier-d-architecture.md#déploiement)).

1. Proposer l'essai à la fin de chaque entretien, sans insister.
2. Noter la date de la prochaine partie : l'essai commence une semaine avant.
3. Fixer les seuils avant le premier essai, jamais pendant.
4. Écrire à chaque personne à 14, 30, 60 et 90 jours, les délais de H1 à H5.
5. Demander pourquoi à celles qui arrêtent : c'est la réponse la plus utile.

## Les données des personnes

Le traitement est inscrit [au
registre](../../docs/reference/dossier-projet/rgpd/registre-des-traitements.md#traitements) (PR-16). Sa base légale et
le texte d'information sont à valider par le juriste.

- Dire à chaque personne, dès le premier message, ce qui est gardé, pourquoi, combien de temps et comment le faire
  effacer.
- Garder un prénom ou un pseudonyme, un moyen de contact et le profil. Rien de plus.
- Demander l'accord avant d'enregistrer la voix, et effacer l'enregistrement après le compte rendu.
- Garder les contacts hors du dépôt. Les effacer à la fin de l'essai, ou dès que la personne le demande.
- Un compte rendu ne contient ni nom complet, ni détail qui désigne une autre personne de la table. Il
  reste hors du dépôt.
- Le dépôt ne reçoit que la [synthèse](entretiens/README.md), sans citation ni pseudonyme.
