# Décisions de décembre 2026

Les choix du produit : qui a décidé, quand, et pourquoi. Les règles citées « Décision de décembre 2026 » viennent
d'ici. L'énoncé exact d'une règle reste dans la page `regles.md` de sa feature ; un choix d'architecture coûteux à
défaire a sa page dans `docs/decisions/`, à partir de 1000.

**Cette page ne garde que le choix en vigueur.** Quand un choix change, sa ligne est remplacée, dans le même commit que les
règles et les pages qu'il touche. L'historique est dans git.

## Qui a décidé

« Validé » veut dire que le porteur du projet l'a choisi, ou a accepté cette proposition précise.

L'assistant de rédaction a proposé une partie de ces choix pour combler un manque. Le porteur les a acceptés en bloc le
15 décembre, d'après ce tableau. Une règle peut encore changer avant d'être codée.

## Offres et espaces

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| Une offre payante existe. Ses limites ne touchent que les espaces en ligne | RB-02-10 | Le mode local reste libre | Validé le 15 décembre |
| Gratuit : 3 espaces partagés, 500 Mo. Pro : environ 7 € par mois. Le paiement et le gel attendent | RB-02-10 | Raison non notée ; les offres sont dans [la vision](vision/vision.md#3-modèle-de-monétisation) | Validé le 15 décembre |
| Gratuit : 6 joueurs par session, au lieu de 4. Le chiffre se revoit quand Pro sera vendu | RB-09-21 | [Thomas](decouverte/personas/persona-01-thomas.md), le persona principal, a six joueurs, et personne ne peut acheter Pro pendant le MVP | Validé le 15 décembre |
| Les 500 Mo comptent les fichiers déposés, corbeille comprise, pas le texte | R-SPA-42 | Le texte pèse peu, et un compteur qui monte en écrivant inquiète | Validé le 15 décembre |
| Un espace ne se supprime pas pendant une session `LIVE` | R-SPA-40 | Personne ne doit perdre sa partie en cours | Validé le 15 décembre |
| Les espaces d'un compte supprimé partent avec lui. L'écran avertit, le serveur ne bloque pas | RB-10-17, R-SPA-17 | Aucun espace sans propriétaire ; le transfert vient après le MVP | Validé le 15 décembre |
| Les autres membres sont prévenus par e-mail | R-SPA-45 | Sinon la campagne disparaît pour les joueurs sans un mot. Bloquer la suppression a été écarté : c'est un droit | Validé le 15 décembre |

## Corbeille

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| 30 jours pour un espace comme pour un document, puis effacement | R-SPA-11, R-LIB-28 à R-LIB-30 | Réparer une erreur | Validé le 15 décembre |
| Pas de corbeille en mode local | R-LOC-34 | Aucune tâche de fond ne peut la vider dans un navigateur fermé | Validé le 15 décembre |

## Invités et comptes

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| Le lien est une invitation. Ouvert sans compte, il crée un accès personnel, révocable seul | R-SPA-28, R-SPA-36 | Retirer une personne sans toucher aux autres | Validé le 15 décembre |
| Un invité qui devient membre garde son personnage | R-SPA-41 | Ne pas perdre le travail de la table | Validé le 15 décembre. |
| Le lien de session ne porte pas de personnage : le MJ l'associe à l'arrivée | R-SPA-43 | Toute la table partage le même lien. Un lien par personnage attend l'après-MVP | Validé le 15 décembre |
| Seul le propriétaire accepte un invité comme membre | R-SPA-37 | Il répond de sa table | Validé le 15 décembre |
| Un seul nom d'affichage pour tous les espaces | RB-10-16 | Plus simple à comprendre et à effacer | Validé le 15 décembre |
| Le lien de réinitialisation dure 15 minutes | RB-10-12 | Raison non notée | Validé le 15 décembre |
| L'attestation des 16 ans est aussi demandée avec Google | R-ACC-15 | Même règle pour tous | Validé le 15 décembre |

## Sessions

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| Une session oubliée se termine seule | R-SES-32 | Sinon les accès des invités n'expirent jamais | Validé le 15 décembre |
| Le délai est de 24 heures après la dernière action du MJ, et non après le lancement | R-SES-32 | Une partie jouée sur un week-end n'est pas coupée | Validé le 15 décembre |
| La zone de notes de la vue session ne crée que des notes de session. Un document durable passe par la création à la volée | R-SES-34 | Deux objets différents ne doivent pas naître du même geste | Validé le 15 décembre |
| Le titre se corrige ; une session ne se supprime pas au MVP | R-SES-33 | Garder l'historique de la campagne | Validé le 15 décembre |

## Bibliothèque et mode local

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| Seul le type `SCENARIO` a des propriétés au MVP | R-LIB-38 | Les autres se remplissent en texte libre ; en ajouter plus tard ne casse rien. On perd le résumé par propriété d'un personnage non joueur | Validé le 15 décembre |
| Changer de type retire les propriétés en trop, après confirmation | R-LIB-39 | Pas de donnée cachée que personne ne voit | Validé le 15 décembre |
| 50 tags au plus par document | R-LIB-40 | Le socle demande une limite | Validé le 15 décembre |
| Pas d'image en mode local | R-LOC-33 | La place d'un navigateur est comptée, et la migration n'a pas de fichier à envoyer | Validé le 15 décembre |
| Un espace importé pèse 10 Mio au plus | R-LOC-35 | Borner une requête, sans gêner un texte même très long | Validé le 15 décembre |
| Deux titres identiques s'importent | R-LOC-36 | Un doublon de titre n'est pas une erreur | Validé le 15 décembre |
| La copie locale est effacée après un import confirmé | R-LOC-37 | L'appareil peut être partagé | Validé le 15 décembre |
| Le serveur garde l'empreinte de chaque import. Si la copie locale a changé depuis, elle n'est pas effacée | R-LOC-39 | Une reprise après coupure effaçait sinon les derniers ajouts | Validé le 15 décembre |
| Un scénario sans dossier choisi va dans le premier dossier prévu pour les scénarios | R-LIB-41 | Demandé par UC-03 | Validé le 15 décembre |
| Effacer un document efface ses images, sauf celles qu'un autre document cite encore | R-LIB-43 | Sinon la place ne se libère jamais | Validé le 15 décembre |
| Un espace archivé arrive archivé | R-LOC-38 | Ne pas l'ajouter à la limite par surprise | Validé le 15 décembre |

## Choix du 16 décembre

L'assistant a proposé ces réponses ; le porteur les a acceptées ce jour-là.

| Choix | Règles | Pourquoi |
|---|---|---|
| Les notes d'une session archivée sont figées : ni leur texte, ni leur partage, ni leur suppression | R-SES-35 | Archiver promet une trace qui ne bouge plus. On accepte de ne plus corriger une faute de frappe |
| Le mode local et le passage au compte viennent avant la session. L'export d'un espace est dans le même sprint que le mode local | [Backlog](backlog.md) | Une partie se prépare avant de se mener. On accepte de tester la vue session plus tard |
| On se déconnecte depuis le profil, et on revient à l'accueil | R-ACC-16 | Un seul endroit pour ce qui touche au compte |
| Un document naît d'un petit formulaire qui demande son titre, puis l'éditeur s'ouvre | R-LIB-44 | Le titre est le seul champ obligatoire, et l'éditeur se code après |
| Au départ, l'éditeur propose paragraphe, titre, liste, gras et italique | R-LIB-12 | Assez pour écrire ; la liste s'allonge sans rien casser |
| Deux niveaux de titre, listes à puces et numérotées | R-LIB-12 | Assez pour structurer une page |
| Si deux onglets se contredisent, le MJ garde sa version ou prend celle enregistrée ; le texte écarté reste affiché jusqu'au choix | R-LIB-48 | Rien ne se perd en silence, sans écrire une fusion |
| L'enregistrement part deux secondes après la dernière frappe, et en quittant le document | R-LIB-49 | Peu de requêtes, et peu à perdre |
| Le navigateur avertit avant de fermer un onglet dont la saisie n'est pas partie | R-LIB-50 | La saisie vit dans l'onglet tant que rien ne la garde sur l'appareil |
| Un document pèse 1 Mio au plus, images à part | R-LIB-45 | Borner une requête. Le chiffre est une proposition, à vérifier avec un vrai long scénario |
| Les espaces se trient par dernière modification, et non par dernier accès | R-SPA-46 | La date existe déjà ; noter chaque visite serait une donnée personnelle de plus |
| À la limite d'espaces, « Nouvelle campagne » reste actif et explique la limite | RB-02-12 | Un bouton éteint n'explique rien |
| Un membre retiré ne revient pas non plus par un ancien lien de session | R-SPA-25 | Retirer quelqu'un doit suffire |
| Le temps réel prévient aussi le MJ | [1005](../docs/decisions/1005-le-temps-reel-n-envoie-qu-un-signal.md) | Sa vue montre les joueurs qui entrent |
| La mesure d'usage est un ticket à part, avant les premiers testeurs | R-LIB-46, R-SES-31, R-SES-36 | Un usage non compté ne se rattrape pas |
| Voir et fermer ses sessions de connexion attend l'après-MVP | — | Aucun écran ne le permet, donc aucune page ne le promet |
| L'écran d'un lien montre l'espace et le MJ ; un lien inutilisable ne dit rien | R-SPA-49, R-ACC-09 | Le joueur reconnaît sa table et sait qui l'invite |
| L'invite à créer un compte a un seul texte, et dit « votre compte », jamais « cloud » | [AR-13](../docs/features/mode-local/ecrans.md#ar-13--invite-à-créer-un-compte) | Un texte, un endroit ; un mot que tout le monde comprend |
| Un compte Google resté sans nom ni attestation est supprimé après 7 jours | R-ACC-17 | Ne pas garder de données inutiles |
| Se déconnecter avec une saisie non envoyée : rester, ou partir et la perdre | R-ACC-18 | L'appareil peut être partagé |
| Une connexion dure 30 jours au plus, et finit après 14 jours sans usage | R-ACC-19 | Borner l'usage d'un jeton volé, sans déconnecter un MJ qui joue chaque semaine |
| Mot de passe de 12 caractères, sans règle de composition, haché par PBKDF2 | R-ACC-20, R-ACC-21 | Le NIST déconseille ces règles ; aucune dépendance de plus |
| Un compte inactif est prévenu après 24 mois, puis effacé 30 jours plus tard | R-ACC-22 | Ne pas garder de données sans fin. Durée à valider par le juriste |
| Le propriétaire modifie le nom et la description d'un espace partagé | R-SPA-48 | Une faute de frappe ne doit pas rester |
| Dans un espace archivé, le propriétaire peut encore retirer un accès | R-SPA-10 | Fermer un accès doit toujours être possible |
| Un ancien invité retrouve sa session au tableau de bord | RB-09-15 | Il n'a pas à garder le lien |
| Retirer un membre coupe aussi son accès d'invité ; refuser un invité, non | RB-11-12, R-SPA-51 | Retirer veut dire retirer. Refuser n'est pas exclure |
| Un invité qui a déjà un compte se connecte depuis l'écran du lien | R-SPA-50 | Éviter deux identités |
| Un espace n'a pas de nom court | — | Les adresses portent son identifiant |
| Dans un espace partagé, la liste des documents montre « privé MJ » ou « visible » | R-LIB-51 | Éviter de révéler un secret par erreur |
| Un document créé depuis un scénario laisse le MJ dans son scénario | R-LIB-44 | Il ne perd pas le fil |
| Les scénarios et leur statut se voient dans le dossier Scénarios | R-LIB-52 | Pas d'écran de plus |
| Une image passe par l'API ; un fichier que rien ne cite est effacé après 24 heures ; sa version réduite est hors quota | R-LIB-53 à R-LIB-55 | Contrôler avant de garder, laisser le temps d'annuler, ne compter que ce que le MJ dépose |
| Le MJ voit un lien vers un document en corbeille et peut le restaurer ; le joueur ne voit rien | R-LIB-20 | Une scène ne perd pas son PNJ en silence |
| La date d'un partage n'est pas gardée | — | Une seule date ne fait pas un historique |
| Le joueur ne sait pas ce qui est épinglé, ni par l'écran, ni par l'ordre d'une recherche | R-SES-21, RB-14-08 | L'épinglage est un outil du MJ |
| Un invité se révoque encore après l'archivage de la session | R-SES-37 | Même raison que pour un espace archivé |
| Une session locale oubliée finit 24 heures après la dernière action | R-SES-32 | La même règle qu'en ligne |
| `Alt+N` ouvre la création rapide, à tester | RB-07-09 | Une lettre seule gênerait la saisie |
| L'export d'un espace en ligne est un ZIP, images jointes | R-LOC-14 | Un export sans images est incomplet |
| L'import garde l'ordre des notes, n'écrase rien, et tient un espace en corbeille pour absent | R-LOC-39 à R-LOC-41 | Ne jamais perdre la dernière bonne copie |
| Les compteurs d'usage auront leur propre feature | [Backlog](backlog.md#à-savoir-avant-les-sprints-2-et-3) | Ce sujet n'appartient à aucune autre |
| L'ouverture se fait d'abord en France ; le juriste est saisi pendant J2 | [Points ouverts](../docs/reference/dossier-projet/points-ouverts.md) | Une langue et un seul cadre à valider |
| On dit « tag », jamais « étiquette » | [Glossaire](../docs/reference/glossaire.md) | Un mot par chose |

## Choix techniques

Validés le 15 décembre. Les solutions écartées et leurs raisons sont dans les décisions liées.

| Question | Choix | Règle |
|---|---|---|
| Reconnaître un invité sans compte | Un cookie `HttpOnly` réservé aux invités, révocable aussitôt ([1006](../docs/decisions/1006-un-invite-n-est-pas-un-compte.md)) | R-SPA-44 |
| Ouvrir le temps réel sans jeton dans l'adresse | Un cookie `HttpOnly` limité au canal, avec contrôle de l'origine ([1005](../docs/decisions/1005-le-temps-reel-n-envoie-qu-un-signal.md)) | [Temps réel](../docs/architecture/temps-reel.md#le-jeton-et-le-navigateur) |
| Montrer l'image d'un document partagé | Passer par le document : le serveur vérifie le droit, puis envoie l'image ([1004](../docs/decisions/1004-l-acces-passe-par-l-espace.md)) | R-LIB-42 |

## Socle du projet

Choisi le 14 décembre, avant de générer le projet. Les valeurs et la version du template sont dans
[la vue d'ensemble](../docs/prise-en-main/vue-d-ensemble.md#comment-ce-projet-a-été-généré) ; voici pourquoi.

| Choix | Pourquoi |
|---|---|
| Repartir d'un template, et le suivre par défaut | Comptes, fichiers, e-mails, tests et contrôles existent déjà. Le temps va au métier |
| Comptes locaux | L'adresse vérifiée et la rotation des jetons y sont déjà, et Google y est prévu. Discord vient après le MVP |
| PostgreSQL | La base déjà retenue pour le projet |
| Aucune feature d'exemple | On code le métier de Haversack, pas des exemples à retirer |
| Le module de fichiers | Un document contient des images (UC-04) |
| Les tâches de fond dans l'API, sans programme à part | Seules des purges sont prévues ; une seule instance suffit |
| Docker Compose, sans Aspire | Une seule façon de lancer le projet ; Aspire peut s'ajouter |
| GitHub, avec l'analyse Sonar | Le dépôt sera public, et Sonar est gratuit dans ce cas. Une mesure de qualité sert au dossier de formation |
| Deux apps Angular : `App` et `Landing` | [La décision 1007](../docs/decisions/1007-angular-pour-les-deux-apps.md) |

## Hébergement

| Choix | Pourquoi | État |
|---|---|---|
| Un serveur au domicile du porteur d'abord, puis OVH | Essayer sans abonnement, avec quelques testeurs, avant de louer une machine à la bonne taille ([déploiement](../docs/reference/dossier-projet/dossier-d-architecture.md#déploiement)) | Choisi le 15 décembre. La raison est celle comprise par l'assistant, à corriger si besoin |
