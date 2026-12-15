---
type: reference
title: Veille
description: Les sources suivies pour l'écoconception, ce que chacune apprend et ce qu'elle change dans le projet.
---

# Veille

**Premier relevé, préparé avec un assistant.** L'auteur du projet doit le reprendre : ouvrir les sources, corriger, puis
tenir la suite. Une veille d'un seul jour n'est pas encore une veille.

## Relevé du 15 décembre 2026

Toutes ces sources ont été ouvertes ce jour-là, parfois en partie seulement : la dernière colonne le dit.

### Référentiels et méthodes

| Source | Ce qu'elle apprend | Effet sur le projet | Lu |
|---|---|---|---|
| [RGESN 2024](https://ecoresponsable.numerique.gouv.fr/docs/2024/rgesn-mai2024/referentiel_general_ecoconception_des_services_numeriques_version_2024.pdf), mai 2024 | 78 critères. Les terminaux portent 65 à 92 % de l'empreinte du numérique (fiche 2.2) | Base de [l'état des lieux](rgesn.md). Le matériel ancien devient l'axe 1 | Fiches utiles en entier, autres en partie |
| [115 bonnes pratiques](https://rweb.greenit.fr/fr), version 5 | Le site compte désormais 119 critères. La liste de 2025 n'autorise ni usage commercial, ni modification | Les pratiques sont citées par leur numéro, jamais recopiées | Liste des titres |
| [GR491](https://en.wiki.isit-europe.org/nr/GR491) | 8 familles et 516 critères. Couvre aussi le social et l'éthique | Contrôle de périmètre seulement | Page de présentation |
| [EcoIndex, la méthode](https://www.ecoindex.fr/comment-ca-marche/) et [la licence](https://www.ecoindex.fr/a-propos/) | Trois mesures, des ordres de grandeur, pas d'usage commercial sans accord | [Écarté comme outil principal](mesures.md#choix-de-loutil) | Sections utiles |

### Chiffres et facteurs

| Source | Ce qu'elle apprend | Effet sur le projet | Lu |
|---|---|---|---|
| [Impact CO₂, ordinateur portable](https://impactco2.fr/outils/numerique/ordinateurportable) | La fabrication, avec la distribution, fait 94 % de l'empreinte d'un portable gardé 5 ans | Le premier poste de [l'analyse](analyse-du-cycle-de-vie.md) | Page et données |
| [Modèle ADEME du numérique](https://github.com/incubateur-ademe/publicodes-acv-numerique), 2.3.0, novembre 2026 | Facteurs détaillés, réutilisables dans un calcul | Facteurs F1 à F5 | Les règles utilisées |
| [Étude ADEME, Arcom et Arcep](https://librairie.ademe.fr/economie-circulaire-et-dechets/7667-etude-de-l-impact-environnemental-des-usages-audiovisuels-en-france.html), octobre 2024 | Sépare une part du réseau liée aux données et une part liée à l'abonnement | Le poids des pages ne peut pas être présenté comme le premier levier | Extraits |
| [Arcep, enquête 2026](https://www.arcep.fr/fileadmin/user_upload/observatoire/enquete-pns/edition-2026/enquete-annuelle-pour-un-numerique-soutenable_edition2026_mai2026.pdf), données 2024 | PUE moyen de 1,42, et 1,30 pour les centres récents. 0,19 kWh par Go sur mobile | Facteur F8, et une question à poser à l'hébergeur | Extraits |
| [RTE, bilan électrique 2025](https://assets.rte-france.com/prod/public/2026-02/Bilan-electrique-2025-principaux-resultats.pdf) | 19,6 g CO₂e par kWh produit, 29,0 sur le cycle de vie | Contrôle du facteur d'électricité | Extraits |
| [Boavizta, instances cloud](https://doc.api.boavizta.org/Explanations/services/cloud/) | Estime une machine, sans le bâtiment ni le refroidissement | F6 et F7, avec le PUE ajouté à part. Priorité donnée à [P6](referentiel.md#p6--une-seule-machine-choisie-sur-mesure) | Page et réponses de l'API |

### Technique

| Source | Ce qu'elle apprend | Effet sur le projet | Lu |
|---|---|---|---|
| [Angular, versions](https://angular.dev/reference/versions) | Angular 22 vise les navigateurs « widely available » au 7 mai 2026 | Cible cohérente avec deux ans, à vérifier dans [P5](referentiel.md#p5--fonctionner-sur-un-matériel-ancien-et-un-réseau-lent) | Section sur les navigateurs |
| [Baseline](https://web.dev/baseline) | « Widely available » : 30 mois après l'arrivée dans tous les grands navigateurs | Même effet | Définition |
| [MDN, cache HTTP](https://developer.mozilla.org/fr/docs/Web/HTTP/Guides/Caching) | `no-cache` permet de garder une réponse, mais oblige à la revalider ; `304` n'a pas de corps | Rend possible [P3](referentiel.md#p3--revalider-au-lieu-de-retélécharger) sans lever le contrôle du droit | Sections sur la validation |
| [MDN, visibilité de la page](https://developer.mozilla.org/en-US/docs/Web/API/Page_Visibility_API) | Une page sait si son onglet est caché | Moyen pour la pratique C3, plus tard | Introduction |
| [Lighthouse](https://developer.chrome.com/docs/lighthouse/overview) | Audits de performance et d'accessibilité | Gardé en secours | Présentation |

## Ce que ce relevé a changé

1. **Priorité déplacée.** Les facteurs publiés montrent que le transfert pèse peu en CO₂. La compression reste utile, mais
   passe après la machine et le matériel ancien.
2. **EcoIndex n'est pas un objectif.** Il ne voit presque pas une Landing trois fois plus lourde.
3. **Le cache et le contrôle d'accès sont compatibles** : le serveur peut vérifier le droit puis répondre sans renvoyer
   l'image.

## À ouvrir ensuite

| Sujet | Pourquoi |
|---|---|
| Directive européenne sur les allégations environnementales, et sa transposition en France | Savoir ce qu'on a le droit d'écrire au public. Demande aussi l'avis du juriste |
| Normes ISO 14040 et 14044, recommandation UIT-T L.1410 | Situer les limites du screening |
| Méthode de l'ADEME pour les fournisseurs d'accès à internet | Vérifier les facteurs du réseau à la source |
| Pages environnementales des hébergeurs candidats | Choisir avec P6 |

## Tenir la veille

Rythme proposé : une heure par mois, et une relecture avant chaque campagne de mesure. Ajouter un relevé daté, sans effacer
les anciens. Une source n'entre que si elle a été ouverte. Une note sans effet sur le projet dit « aucun effet ».
