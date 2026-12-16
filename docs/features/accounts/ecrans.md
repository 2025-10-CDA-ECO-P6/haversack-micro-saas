---
type: feature
title: "Comptes : écrans"
description: Ce que montrent l'inscription, la saisie du code, la connexion, le profil et la suppression du compte.
---

# Comptes : écrans

Aucun de ces écrans n'est codé. Leur enchaînement est dans
[la navigation](../../reference/interface.md#navigation). Ils ne dépendent d'aucun espace et visent le grand
écran et la tablette (AR-07).

L'écran de confirmation de migration et l'invite à créer un compte (AR-13) sont dans la feature
local-mode.

## Inscription

Une personne crée son compte, avec Google en un geste ou par e-mail.

Maquette : [inscription](../../../conception/ux/maquettes/sv1-transversaux/inscription/inscription.dc.html).
Couvre : UC-10, UC-01 A1, US-10-01, US-10-03, AR-13, NFR-ACC-02.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Zone d'accès via fournisseur externe | « Continuer avec Google », en premier | Toujours visible | Tous |
| Formulaire d'inscription | Adresse, mot de passe, attestation des 16 ans | Toujours visible | Tous |
| Contexte d'arrivée | Dit d'où l'on vient : travail local conservé, ou campagne rejointe | Si l'on vient d'une invite ou d'un lien | Tous |
| Lien vers la connexion | Pour qui a déjà un compte | Toujours visible | Tous |

**Actions**

- Continuer avec Google → compte créé ou retrouvé, puis [où l'on arrive](besoin.md#où-lon-arrive).
- Soumettre le formulaire → écran du code, que l'adresse soit libre ou non (R-ACC-02).

**États**

- Vide : formulaire vierge, règles du mot de passe visibles avant la saisie.
- Erreur : adresse mal formée, mot de passe trop faible ou attestation absente. Jamais « adresse déjà
  utilisée ».
- Google refuse ou la personne renonce : retour à l'écran, avec un message.

**Accessibilité** : une erreur est annoncée sans déplacer le focus et reliée à son champ. Ordre de lecture :
contexte, Google, formulaire, lien vers la connexion.

## Saisie du code

Une personne prouve son adresse avec le code reçu.

Maquette : [saisie du code](../../../conception/ux/maquettes/sv1-transversaux/saisie-code/saisie-code.dc.html).

Couvre : UC-10, US-10-01, NFR-ACC-02.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Rappel de l'adresse | L'adresse saisie, et comment la corriger | Toujours visible | Tous |
| Saisie du code | Huit chiffres, qu'on peut coller | Toujours visible | Tous |
| Renvoi | Demander un autre code | Toujours visible | Tous |

**Actions**

- Saisir le bon code → compte créé, connecté, puis choix du nom.
- Demander un autre code → l'ancien ne vaut plus. Trois renvois au plus.
- Corriger l'adresse → retour à l'inscription.

**États**

- En attente : dit d'aller voir sa boîte, courrier indésirable compris. Ne dit pas si l'adresse était
  connue.
- Code refusé : un seul message, qui propose de ressaisir ou de demander un autre code.
- Plus d'essai ni de renvoi possible : proposer de recommencer l'inscription. Le serveur répond le même refus
  dans tous les cas, donc l'écran compte lui-même les essais et les renvois.

**Accessibilité** : un seul champ, et non huit. Le refus et l'envoi d'un nouveau code sont annoncés.

## Choix du nom

Une personne dont le compte vient d'être créé dit comment les autres la verront. Il n'y a pas de
maquette.

Couvre : UC-10, US-10-01, US-10-03, R-ACC-06, R-ACC-07.

Un seul champ, de 100 caractères au plus, prérempli avec le nom de Google s'il existe. L'écran dit que ce
nom se voit dans tous les espaces et se change dans le profil. Une personne venue de Google y atteste aussi ses 16
ans (R-ACC-15). Valider → suite du parcours.

## Connexion

Une personne qui a un compte retrouve ses espaces.

Maquette : [connexion](../../../conception/ux/maquettes/sv1-transversaux/connexion/connexion.dc.html).
Couvre : UC-10, US-10-02, US-10-03, US-10-04, NFR-ACC-02.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Zone d'accès via fournisseur externe | « Continuer avec Google » | Toujours visible | Tous |
| Formulaire de connexion | Adresse et mot de passe | Toujours visible | Tous |
| « Mot de passe oublié ? » | Mène à la demande de lien | Toujours visible | Tous |
| Lien vers l'inscription | Pour qui n'a pas de compte | Toujours visible | Tous |

**Actions**

- Se connecter → tableau de bord, ou l'espace dont la personne a ouvert le lien (R-ACC-05).
- Continuer avec Google, au premier accès → choix du nom, puis suite d'une inscription.
- Demander un lien → le même message pour toute adresse.

**États**

- Vide : formulaire vierge.
- Refus : « Adresse ou mot de passe incorrect. », sans désigner un champ, même dans l'annonce vocale. Le
  message rappelle « Mot de passe oublié ? ».
- Trop d'essais depuis cet appareil : dire de réessayer plus tard.

**Accessibilité** : le refus est annoncé sans déplacer le focus. Ordre de lecture : Google, formulaire, mot
de passe oublié, inscription.

## Nouveau mot de passe

Une personne arrive du lien reçu par e-mail et choisit un mot de passe.

Maquette : [nouveau mot de passe](../../../conception/ux/maquettes/sv1-transversaux/nouveau-mot-de-passe/nouveau-mot-de-passe.dc.html).

Couvre : UC-10 A1, US-10-04. La page suit
[le contrat des liens envoyés](../accounts.md#the-pages-the-mailed-links-open).

- Un champ pour le nouveau mot de passe, avec ses règles et le moyen de le montrer.
- Valider → mot de passe changé, sessions fermées, retour à la connexion.
- Mot de passe trop faible → le dire ; le lien sert encore.
- Lien refusé → le dire, et proposer d'en recevoir un autre.

## Profil

Une personne connectée lit et change ce qui la concerne.

Maquette : [profil](../../../conception/ux/maquettes/sv1-transversaux/profil/profil.dc.html). Couvre : UC-10 A2,
US-10-02, US-10-05, NFR-ACC-02.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Informations du compte | Nom, adresse et offre, en lecture seule | Toujours visible | Titulaire |
| Nom d'affichage | Le lire et le changer | Toujours visible | Titulaire |
| Mot de passe | Le changer, en donnant l'actuel | Toujours visible | Titulaire |
| Déconnexion | « Se déconnecter » | Toujours visible | Titulaire |
| Actions sensibles | Mène à la suppression, à l'écart du reste | Toujours visible, en bas | Titulaire |

**Actions**

- Enregistrer son nom → confirmation, et nouveau nom partout (RB-10-16).
- Changer son mot de passe → confirmation ; les autres appareils sont déconnectés.
- Sans mot de passe, recevoir un lien → premier mot de passe (RB-10-10).
- Se déconnecter → retour à l'accueil (R-ACC-16).
- Ouvrir la suppression → écran suivant. Rien n'est supprimé ici.

**États**

- Chargé : l'offre est « Gratuit » ou « Pro » (AR-21).
- Erreur : nom vide ou trop long, mot de passe actuel faux, nouveau trop faible.

Au MVP, l'API ne dit pas à l'écran si le compte a un mot de passe : l'écran propose donc les deux voies à tout
le monde.

**Accessibilité** : chaque confirmation et chaque refus sont annoncés. Ordre de lecture : informations, nom,
mot de passe, déconnexion, actions sensibles.

## Suppression de compte

Une personne comprend ce qu'elle va perdre, puis supprime son compte.

Maquette : [suppression de compte](../../../conception/ux/maquettes/sv1-transversaux/suppression-compte-rgpd/suppression-compte-rgpd.dc.html).
Couvre : UC-10 A4 et E4, US-10-06, NFR-CONF-03, NFR-ACC-02.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| Conséquences | Ce qui disparaît, ce qui reste, et que c'est définitif | Toujours visible, avant toute action | Titulaire |
| Espaces à régler | Chaque espace qui a d'autres membres, leur nombre, et un accès pour le gérer | S'il y en a | Titulaire |
| Confirmation | Preuve d'identité, case « J'ai compris », action finale | Toujours visible | Titulaire |

Ce que disent les conséquences :

- vos espaces et tout leur contenu, images comprises, sont supprimés aussitôt et sans corbeille, pour vous et
  pour leurs membres ;
- un e-mail de confirmation part vers votre adresse.

Après le MVP, quand un joueur pourra écrire, elles diront aussi :

- dans les campagnes des autres, ce que vous avez écrit et partagé reste, sous « Compte supprimé » ;
- vos notes en privé (joueur) sont supprimées, partout.

**Actions**

- Gérer un espace → ses paramètres, pour retirer les membres ou le supprimer.
- Exporter un espace, espace personnel compris → garder une copie avant de partir. Les
  [écrans des espaces](../spaces/ecrans.md) disent d'où part l'export.
- Confirmer → compte supprimé, retour à l'accueil.

**États**

- Aucun espace à régler : conséquences et confirmation.
- Des espaces à régler : ils passent avant la confirmation. Celle-ci reste possible, avec une phrase de plus
  qui dit que ces membres perdront l'accès.
- Mot de passe faux : le dire, sans rien supprimer.
- Compte Google, connexion trop ancienne : demander de se reconnecter avec Google, puis revenir ici.

**Accessibilité** : la liste des espaces et ses changements sont annoncés. L'action finale n'est jamais la
première atteinte au clavier. Ordre de lecture : conséquences, espaces, confirmation.

**Après le MVP** : transférer un espace à un autre membre.

## Écarts avec les maquettes

La page fait foi.

| Maquette | Ce qu'elle montre | Ce qui vaut |
|---|---|---|
| Inscription | Le nom demandé dans le formulaire | Le nom vient après le code (R-ACC-07) |
| Inscription | Aucune étape de code, « Cette adresse est déjà associée à un compte » | Un code, et une réponse uniforme (R-ACC-01, R-ACC-02) |
| Inscription | Aucune attestation d'âge | Une case à cocher (R-ACC-03) |
| Inscription, depuis le mode local | Le travail commencé « reste en place et sera synchronisé » | Après le nom vient la confirmation de migration. Rien n'est synchronisé, et la copie locale d'un espace importé est effacée (R-LOC-37) |
| Inscription | Ni règles du mot de passe, ni contexte « campagne rejointe » | Les règles se voient avant la saisie, et le contexte dit quelle campagne on rejoint |
| Connexion | Un refus sans rappel, et pas d'état « trop d'essais » | Le refus rappelle « Mot de passe oublié ? », et l'écran dit de réessayer plus tard |
| Inscription, connexion | « Continuer avec un fournisseur » | « Continuer avec Google » (R-ACC-04) |
| Profil, suppression | Un état « adresse non vérifiée » | Il n'existe pas : un compte a toujours une adresse prouvée (R-ACC-01) |
| Profil | Aucun moyen de se déconnecter | « Se déconnecter », dans le profil (R-ACC-16) |
| Profil | Mot de passe « sans objet si connexion fédérée », sans effet annoncé | L'écran propose à tous de le changer ou de recevoir un lien, et annonce que les autres appareils sont déconnectés |
| Suppression | Ni export, ni e-mail de confirmation, ni reconnexion avec Google | Les trois sont à l'écran (R-ACC-10, R-ACC-11) |
| Suppression | Vos notes privées de joueur sont supprimées | Personne n'en écrit au MVP : l'écran n'en parle pas encore |
| Suppression | Blocage si un espace a des membres | Un avertissement (RB-10-17) |
| Suppression | Les campagnes partagées survivent, anonymes | Elles sont supprimées (RB-10-18) |
| Suppression | Une case à cocher suffit | La preuve d'identité s'ajoute (R-ACC-10) |
