# Parcours de bout en bout

Un parcours suit un persona du début à la fin, à travers plusieurs cas d'utilisation, et vérifie que chaque
étape laisse ce dont la suivante a besoin. Le détail pas à pas d'un cas d'utilisation, avec sa carte
d'expérience et son flux, est dans la page `besoin.md` de sa feature.

| Parcours | Persona | Cas d'utilisation |
|---|---|---|
| [Thomas](parcours-01-thomas.md) | MJ préparateur, du mode local au compte | UC-01 à UC-10 |
| [Émilie](parcours-02-emilie.md) | MJ improvisatrice, capture en séance | UC-01, 02, 04 à 10 |
| [Lucas](parcours-03-lucas.md) | Joueur réfractaire, du lien à la fin de l'accès invité | UC-06, 08, 09, 12 |
| [Nadia](parcours-04-nadia.md) | MJ occasionnelle, démarrage sans configuration et retour après absence | UC-01, 02, 04, 05, 06, 14 |
| [Antoine](parcours-05-antoine.md) | MJ de plusieurs groupes et systèmes | UC-02 à 11 |
| [Rémi](parcours-06-remi.md) | MJ papier, hors cible du MVP | UC-01, 02, 04, 05, 06, en mode local |
| [Sonia](parcours-07-sonia.md) | MJ one-shot, non servie par le MVP | UC-01 à 06, 08, 09, 10 |

## Lire un parcours par cas d'utilisation

| Partie | Ce qu'elle montre |
|---|---|
| Carte d'expérience | Le ressenti par étape et par persona, de 1 (frustrant) à 5 (fluide) |
| Flux fonctionnel | Les choix et les étapes |
| Points de friction | Où l'utilisateur risque d'abandonner |
| Opportunités UX | Ce qui peut distinguer Haversack |

| Persona | Note basse attendue sur |
|---|---|
| Émilie | Les étapes de configuration longues |
| Thomas | Ce qui ne se configure pas |
| Nadia | Ce qui demande de se souvenir de l'outil |
| Sonia | La création d'une campagne |
| Antoine | L'absence de structure typée |
| Rémi | Le fait de devoir reconstruire son organisation |
| Lucas | Toute demande de compte ou d'inscription |

## Après la migration, le partage

Quand Émilie passe au compte, elle retrouve ses espaces et tout leur historique : sessions passées, notes,
documents épinglés. Elle peut inviter ses joueurs dans ces mêmes espaces (UC-08, UC-09, UC-11). Le passage
du jeu préparé seul au jeu partagé se fait sans rupture ; seule la vue session est à reconfigurer.
