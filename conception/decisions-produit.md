# Décisions de décembre 2026

Les choix faits en reprenant l'ancien corpus : qui a décidé, quand, et pourquoi. Les règles citées « Décision de
décembre 2026 » viennent d'ici. L'énoncé exact d'une règle reste dans la page `regles.md` de sa feature ; un choix
d'architecture aura son ADR dans `docs/decisions/`.

## Qui a décidé

| Mot | Sens |
|---|---|
| **Validé** | Le porteur du projet l'a choisi, ou a accepté cette proposition précise |
| **Reprise** | La règle vient de l'ancien corpus ; elle n'avait pas été recopiée |
| **À confirmer** | L'assistant de rédaction l'a choisi pour combler un manque. La règle est écrite, mais le porteur ne l'a pas encore relue en détail |

Une règle « à confirmer » se confirme ou se change avant d'être codée.

## Offres et espaces

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| Une offre payante existe. Ses limites ne touchent que les espaces en ligne | RB-02-10 | Le mode local reste libre | Validé le 15 décembre |
| Gratuit : 3 espaces partagés, 4 joueurs par session, 500 Mo. Pro : environ 7 € par mois. Le paiement et le gel attendent | RB-02-10 | Chiffres de l'ancien corpus | Validé le 15 décembre |
| Les 500 Mo comptent les fichiers déposés, corbeille comprise, pas le texte | R-SPA-42 | Le texte pèse peu, et un compteur qui monte en écrivant inquiète | À confirmer |
| Un espace ne se supprime pas pendant une session `LIVE` | R-SPA-40 | Personne ne doit perdre sa partie en cours | Validé le 15 décembre |
| Les espaces d'un compte supprimé partent avec lui. L'écran avertit, le serveur ne bloque pas | RB-10-17, R-SPA-17 | Aucun espace sans propriétaire ; le transfert vient après le MVP | Validé le 15 décembre. **À revoir** : voir plus bas |

## Corbeille

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| 30 jours pour un espace comme pour un document, puis effacement | R-SPA-11, R-LIB-28 à R-LIB-30 | Réparer une erreur | Validé le 15 décembre |
| Pas de corbeille en mode local | R-LOC-34 | Aucune tâche de fond ne peut la vider dans un navigateur fermé | À confirmer |

## Invités et comptes

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| Le lien est une invitation. Ouvert sans compte, il crée un accès personnel, révocable seul | R-SPA-28, R-SPA-36 | Retirer une personne sans toucher aux autres | Validé le 15 décembre |
| Un invité qui devient membre garde son personnage | R-SPA-41 | Ne pas perdre le travail de la table | Validé le 15 décembre. La réservation pendant la demande est à confirmer |
| Le lien de session ne porte pas de personnage : le MJ l'associe à l'arrivée | R-SPA-43 | Toute la table partage le même lien. Un lien par personnage attend l'après-MVP | À confirmer |
| Seul le propriétaire accepte un invité comme membre | R-SPA-37 | Il répond de sa table | À confirmer |
| Un seul nom d'affichage pour tous les espaces | RB-10-16 | Plus simple à comprendre et à effacer | Validé le 15 décembre |
| Le lien de réinitialisation dure 15 minutes | RB-10-12 | Valeur de l'ancien corpus | Validé le 15 décembre |
| L'attestation des 16 ans est aussi demandée avec Google | R-ACC-15 | Même règle pour tous | À confirmer |

## Sessions

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| Une session oubliée se termine seule | R-SES-32 | Sinon les accès des invités n'expirent jamais | Validé le 15 décembre |
| Le délai est de 24 heures après le lancement | R-SES-32 | Couvre une longue soirée | À confirmer. **À revoir** : voir plus bas |
| La zone de notes de la vue session ne crée que des notes de session. Un document durable passe par la création à la volée | R-SES-34 | Deux objets différents ne doivent pas naître du même geste | À confirmer |
| Le titre se corrige ; une session ne se supprime pas au MVP | R-SES-33 | Garder l'historique de la campagne | À confirmer |

## Bibliothèque et mode local

| Choix | Règles | Pourquoi | État |
|---|---|---|---|
| Seul le type `SCENARIO` a des propriétés au MVP | R-LIB-38 | Les autres se remplissent en texte libre ; en ajouter plus tard ne casse rien. On perd le résumé par propriété d'un personnage non joueur | À confirmer |
| Changer de type retire les propriétés en trop, après confirmation | R-LIB-39 | Pas de donnée cachée que personne ne voit | À confirmer |
| 50 tags au plus par document | R-LIB-40 | Le socle demande une limite | À confirmer |
| Pas d'image en mode local | R-LOC-33 | La place d'un navigateur est comptée, et la migration n'a pas de fichier à envoyer | À confirmer |
| Un espace importé pèse 10 Mio au plus | R-LOC-35 | Borner une requête, sans gêner un texte même très long | À confirmer |
| Deux titres identiques s'importent | R-LOC-36 | Un doublon de titre n'est pas une erreur | À confirmer |
| La copie locale est effacée après un import confirmé | R-LOC-37 | L'appareil peut être partagé | À confirmer |
| Le serveur garde l'empreinte de chaque import. Si la copie locale a changé depuis, elle n'est pas effacée | R-LOC-39 | Une reprise après coupure effaçait sinon les derniers ajouts | À confirmer |
| Un scénario sans dossier choisi va dans le premier dossier prévu pour les scénarios | R-LIB-41 | Règle de l'ancien UC-03, oubliée à la migration | Reprise |
| Effacer un document efface ses images, sauf celles qu'un autre document cite encore | R-LIB-43 | Sinon la place ne se libère jamais | À confirmer |
| Un espace archivé arrive archivé | R-LOC-38 | Ne pas l'ajouter à la limite par surprise | À confirmer |

## Choix techniques attendus par les ADR

Validés le 15 décembre. Les solutions écartées et leurs raisons iront dans les ADR.

| Question | Choix | Règle |
|---|---|---|
| Reconnaître un invité sans compte | Un cookie `HttpOnly` réservé aux invités, révocable aussitôt | R-SPA-44 |
| Ouvrir le temps réel sans jeton dans l'adresse | Un cookie `HttpOnly` limité au canal, avec contrôle de l'origine | [Temps réel](../docs/architecture/temps-reel.md#le-jeton-et-le-navigateur) |
| Montrer l'image d'un document partagé | Passer par le document : le serveur vérifie le droit, puis envoie l'image | R-LIB-42 |

## À revoir

Trois choix posent un problème vu après coup. Les règles restent telles quelles tant que le porteur n'a pas répondu.

| Choix | Problème | Proposition |
|---|---|---|
| Fin automatique 24 heures après le **lancement** (R-SES-32) | Une partie jouée sur un week-end est coupée, sans retour possible | Compter 24 heures depuis la dernière action du MJ |
| Espaces effacés avec le compte (RB-10-17, R-SPA-17) | La campagne disparaît aussi pour les joueurs, sans délai ni message, alors qu'un espace supprimé seul attend 30 jours | Garder la règle et prévenir les membres par e-mail. Autre voie : bloquer tant que l'espace a des membres |
| 4 joueurs par session (RB-09-21) | [Thomas](decouverte/personas/persona-01-thomas.md), le persona principal, en a six, et Pro n'est vendu qu'après le MVP | Passer à 6 pendant le MVP |
