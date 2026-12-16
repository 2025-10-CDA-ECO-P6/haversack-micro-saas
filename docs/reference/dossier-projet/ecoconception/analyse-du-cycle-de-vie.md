---
type: reference
title: Analyse du cycle de vie
description: Une première estimation chiffrée des impacts de deux gestes, par phase et par composant, avec ses facteurs, ses calculs et ses limites.
---

# Analyse du cycle de vie

**C'est une estimation, faite avant le code.** Elle sert à trouver les postes importants. Elle ne donne pas l'empreinte
réelle du produit et n'est pas conforme aux normes ISO 14040 et 14044. Les durées et la fréquentation sont des
hypothèses. Aucune donnée personnelle n'a été utilisée.

## Méthode

La méthode est un **screening** : parcourir tout le cycle de vie avec des données déjà publiées, pour repérer les points
chauds. Ce choix tient à quatre contraintes : pas d'utilisateur, pas de machine connue, pas de mesure du parcours, une seule
personne pour le faire. D'habitude, un screening ne cherche pas un chiffre précis. Ici, chaque résultat est donc une
fourchette.

L'indicateur principal est le changement climatique, en grammes d'équivalent CO₂ (g CO₂e). Les autres sont traités
dans [Ce qui n'est pas chiffré](#ce-qui-nest-pas-chiffré).

## Utilité et solution sans numérique

Haversack aide un maître du jeu (MJ) à retrouver ses notes pendant la partie, et à montrer aux joueurs ce qu'il choisit.
Un cahier, des fiches et des documents imprimés rendent une partie de ce service, sans appareil à la table. Ils ne
permettent ni la recherche, ni le partage immédiat à distance. La comparaison n'est pas chiffrée : le nombre de pages
imprimées n'est pas connu. L'utilité réelle se vérifiera par
[les entretiens](../../../../conception/decouverte/guide-d-entretien.md), qui restent à mener.

## Unités fonctionnelles et flux de référence

| Unité | Énoncé |
|---|---|
| **UF1** | Un MJ connecté retrouve un document de sa campagne et le modifie, sur un ordinateur portable |
| **UF2** | Un joueur invité lit un document que le MJ vient de partager, sur une tablette |

**Toutes ces valeurs sont des hypothèses**, avec un cas bas et un cas haut. Le produit n'a pas encore d'utilisateur : ce
scénario est posé pour calculer, pas observé.

| Donnée | Cas bas | Cas haut | D'où vient l'hypothèse |
|---|---|---|---|
| MJ actifs | 20 | 500 | 20 est la taille de [la cohorte pilote](../../../../conception/decouverte/plan-de-recrutement.md#deux-groupes-deux-moments). 500 est choisi pour voir l'effet du nombre |
| Joueurs par MJ | 4 | 4 | Choisi. [L'offre gratuite](../../../features/espaces/regles.md#limites-de-loffre-gratuite) en accepte 6 |
| UF1 par MJ et par mois | 8 | 20 | Choisi |
| UF2 par joueur et par mois | 6 | 16 | 2 sessions de 3 documents, ou 4 sessions de 4 documents |
| **Flux de UF1 par mois** | **160** | **10 000** | 20 × 8 ; 500 × 20 |
| **Flux de UF2 par mois** | **480** | **32 000** | 80 × 6 ; 2 000 × 16 |
| Durée de UF1 | 3 min | 10 min | Choisi |
| Durée de UF2 | 1 min | 5 min | Choisi. Seule la lecture compte, pas la session entière |
| Données de UF1 | 0,15 Mo | 2 Mo | Choisi. Le squelette charge 97,6 ko, mais sans le parcours |
| Données de UF2 | 0,05 Mo | 10,49 Mo | Du texte seul, ou une image à la limite actuelle de 10 MiB |

## Périmètre

```mermaid
flowchart LR
    T["Terminal<br/>fabrication, distribution,<br/>usage, fin de vie"] --- R["Réseau<br/>phases regroupées"]
    R --- S["Machines de production<br/>fabrication et usage"]
    S -.- X["Hors calcul : CI, postes de<br/>développement, sauvegardes,<br/>e-mail, connexion Google"]
```

En texte : le calcul compte le terminal pendant le geste, avec ses quatre phases ; le réseau, sans séparer les phases ;
et les machines de production, fabrication et usage seulement. Il laisse dehors la CI, les postes de développement,
les sauvegardes, l'e-mail et la connexion Google.

## Facteurs

Tous consultés le 15 décembre 2026.

| N° | Facteur | Valeur | Source |
|---|---|---|---|
| F1 | Ordinateur portable | Fabrication 142 892 g, distribution 8 309 g, fin de vie 2 206 g. 5 ans, 2,42 h par jour, 34,5 W | [Impact CO₂, ADEME](https://impactco2.fr/outils/numerique/ordinateurportable) ; durée et puissance dans le [modèle ADEME 2.3.0](https://github.com/incubateur-ademe/publicodes-acv-numerique) |
| F2 | Tablette | Fabrication 55 853 g, distribution 3 006 g, fin de vie 2 624 g. 3 ans, 0,75 h par jour, 22,1 W | Même modèle |
| F3 | Électricité consommée en France | 46,1 g CO₂e par kWh | Même modèle, d'après la Base Empreinte 2025 |
| F4 | Réseau fixe | 0,603 g par Go, plus 2,871 g par heure d'abonnement ; débit moyen 135 Go par heure | Même modèle, d'après l'[étude ADEME, Arcom et Arcep de 2024](https://librairie.ademe.fr/economie-circulaire-et-dechets/7667-etude-de-l-impact-environnemental-des-usages-audiovisuels-en-france.html) |
| F5 | Réseau mobile, pour comparer | 10,4 g par Go, hors abonnement ; 49,4 g par Go dans une valeur de 2022 | Même modèle ; valeur de 2022 lue dans [la presse](https://www.lemondeinformatique.fr/actualites/lire-indicateur-co2-des-consommations-de-donnees-fixes-et-mobiles-quel-interet-85315.html), source secondaire |
| F6 | Petite machine, 2 processeurs virtuels et 2 Go | Fabrication 2,24 à 3,97 kg par an ; 1,79 à 18,0 W | [Boavizta, API 3.0.0](https://api.boavizta.org/docs), `scaleway`, `dev1-s`, France, 8 760 h |
| F7 | Machine moyenne, 4 processeurs virtuels et 8 Go | Fabrication 5,16 à 10,15 kg par an, valeur centrale 7,7 ; 4,06 à 36,8 W, valeur centrale 22,57 | Même source, `dev1-l` |
| F8 | PUE, l'électricité totale d'un centre de données divisée par celle de ses machines | 1,30 pour les centres récents, 1,42 en moyenne en 2024 | [Arcep, enquête 2026](https://www.arcep.fr/fileadmin/user_upload/observatoire/enquete-pns/edition-2026/enquete-annuelle-pour-un-numerique-soutenable_edition2026_mai2026.pdf) |

Le nom de l'offre dans F6 et F7 sert d'exemple pour le calcul. **Ce n'est pas le choix du projet**, qui est un serveur à domicile, puis OVH : à recalculer avec ces deux machines. F8 est ajouté car
[Boavizta ne compte pas](https://doc.api.boavizta.org/Explanations/services/cloud/) le bâtiment ni le refroidissement.

## Calcul

| Étape | Formule | Résultat |
|---|---|---|
| Terminal, une heure | (fabrication + distribution + fin de vie) ÷ heures de vie + puissance × F3 | Portable : 153 407 ÷ 4 416,5 + 1,59 = **36,3 g**. Tablette : 61 483 ÷ 821,25 + 1,02 = **75,9 g** |
| Réseau, cas bas | Go × 0,603, plus l'abonnement pendant le téléchargement seulement | UF1 : 0,0001 g. UF2 : 0,00003 g |
| Réseau, cas haut | Go × 0,603, plus l'abonnement pendant tout le geste | UF1 : 0,48 g. UF2 : 0,25 g |
| Machines, cas bas | Une petite machine : 2,238 + 1,791 W × 8,76 × 1,30 × 0,0461 | **3,2 kg par an** |
| Machines, cas haut | Deux machines moyennes : 2 × (10,15 + 36,82 W × 8,76 × 1,42 × 0,0461) | **62,5 kg par an** |
| Machines, par geste | kg par an × 1 000 ÷ 12 ÷ gestes du mois, UF1 et UF2 à parts égales | De 0,006 g (petite machine, 42 000 gestes) à 8,1 g (deux machines, 640 gestes) |

Par heure, la tablette pèse plus que le portable. Ce n'est pas qu'elle soit pire : la source lui donne une vie plus
courte et un usage plus rare, donc sa fabrication se répartit sur moins d'heures.

## Résultats

Le cas **bas** prend les gestes courts, une petite machine et beaucoup d'utilisateurs. Le cas **haut** prend les gestes
longs, deux machines et peu d'utilisateurs.

### Par unité et par partie du service

| En g CO₂e par geste | UF1 bas | UF1 haut | UF2 bas | UF2 haut |
|---|---|---|---|---|
| Terminal | 1,8 | 6,1 | 1,3 | 6,3 |
| Réseau | moins de 0,001 | 0,5 | moins de 0,001 | 0,2 |
| Machines | 0,006 | 8,1 | 0,006 | 8,1 |
| **Total** | **1,8** | **14,7** | **1,3** | **14,7** |

Avec la fréquentation haute et deux machines, les machines ne font plus que 0,12 g par geste.

### Par phase du cycle de vie

| En g CO₂e par geste | UF1 bas | UF1 haut | UF2 bas | UF2 haut |
|---|---|---|---|---|
| Fabrication, terminal et machines | 1,62 | 8,03 | 1,14 | 8,31 |
| Distribution, terminal seulement | 0,09 | 0,31 | 0,06 | 0,31 |
| Usage, terminal et machines | 0,08 | 5,76 | 0,02 | 5,58 |
| Fin de vie, terminal seulement | 0,02 | 0,08 | 0,05 | 0,27 |
| Réseau, phases non séparées | moins de 0,001 | 0,48 | moins de 0,001 | 0,25 |

### Par composant

Terminal et réseau seulement, **répartis selon un temps supposé**. Les machines ne sont pas réparties : aucune mesure ne
dit quel composant les charge.

| Composant | Temps supposé | Bas | Haut |
|---|---|---|---|
| UF1, lire et modifier le document | 150 à 480 s | 1,51 g | 5,23 g |
| UF1, chercher | 20 à 90 s | 0,20 g | 0,98 g |
| UF1, se connecter | 10 à 30 s | 0,10 g | 0,33 g |
| UF2, lire le document et son image | 50 à 270 s | 1,05 g | 5,91 g |
| UF2, entrer dans la session | 10 à 30 s | 0,21 g | 0,66 g |

### Par an

| En kg CO₂e par an | Terminaux et réseau | Machines |
|---|---|---|
| Fréquentation basse | 11 à 50 | 3,2 à 62,5 |
| Fréquentation haute | 704 à 3 307 | 3,2 à 62,5 |

Deux machines pour la fréquentation haute sont une hypothèse. Aucun essai de charge ne dit si elles suffisent.

## Points chauds, par priorité

1. **La fabrication du terminal.** Premier poste dès que le produit est assez utilisé. Un portable gardé 10 ans au lieu de
   5 passe de 34,7 à 17,4 g par heure, hors électricité. Le projet ne décide pas de cette durée. Il peut seulement ne pas
   la raccourcir.
2. **Une machine trop grande pour peu d'utilisateurs.** Dans le cas haut, elle dépasse la moitié du total. Avec les
   valeurs centrales, une machine moyenne fait 20,6 kg par an, et deux en font 41,3.
3. **Le temps d'écran.** Le terminal compte au temps passé. Une tablette allumée pendant toute une session de 4 heures
   pèserait 304 g, bien plus que la lecture d'un document. UF2 ne compte pas cette attente : c'est la limite la plus
   importante de ce calcul.
4. **Le transfert.** Passer une image de 10,49 à 0,3 Mo évite 6 mg par lecture sur le réseau fixe, et 106 à 503 mg sur le
   réseau mobile. Compresser le JavaScript de la Landing évite 0,1 mg par première visite sur le réseau fixe, et 2 à 9 mg
   sur le mobile.

## Fiabilité

| Donnée | Confiance | Pourquoi |
|---|---|---|
| Fabrication des terminaux | Moyenne | Moyenne nationale publiée, pas les appareils des joueurs |
| Durées et fréquentation | **Faible** | Hypothèses. Le total suit la durée presque en proportion |
| Réseau | Faible | Le facteur mobile change de 1 à 5 selon la source. L'effet reste petit ici |
| Machines | Faible | Taille non choisie, machine à domicile non décrite. La puissance varie de 1 à 10 dans la source |
| Électricité | Bonne pour un ordre de grandeur | RTE donne 29,0 g par kWh produit en 2025, sur le cycle de vie ; 46,1 g porte sur l'électricité consommée |

**Contrôle croisé.** L'Arcep compte 0,19 kWh par Go sur les réseaux mobiles en 2024. Avec F3, cela fait 8,8 g par Go, pour
l'électricité seule : proche des 10,4 g de F5.

## Ce qui n'est pas chiffré

| Sujet | Pourquoi |
|---|---|
| Eau | Le modèle ADEME donne des litres, mais juge lui-même la fin de vie peu fiable, et son facteur d'électricité est provisoire |
| Métaux et minéraux | Boavizta donne 0,5 à 2,6 g d'équivalent antimoine par an pour les machines. Aucun facteur retenu pour le terminal : pas de total |
| Fin de vie et transport des machines | Absents de la source |
| Stockage des fichiers et sauvegardes | Volume et nombre de copies inconnus |
| Canal en direct | Aucun code. Réglages de départ à mesurer ([temps réel](../../../architecture/temps-reel.md)) |
| CI, postes de développement, e-mail, connexion Google | Aucune consommation relevée |
| Papier | Nombre de pages inconnu |

## Refaire l'analyse

À refaire quand le parcours de UF1 existe, puis quand chaque machine est connue, puis avec une vraie fréquentation. Remplacer
d'abord les durées et les octets supposés par les [mesures](mesures.md). Garder l'ancienne version pour comparer, avec
les mêmes facteurs.
