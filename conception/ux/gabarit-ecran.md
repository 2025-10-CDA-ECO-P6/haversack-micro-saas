# Gabarit de fiche d'écran

La forme d'une section de `ecrans.md`, dans le dossier d'une feature. Une fiche décrit ce que
l'utilisateur voit et peut faire ; la maquette montre à quoi cela ressemble.

## La règle

Tout se décrit par un comportement observable. Cacher un terme technique ne doit pas vider la phrase de
son sens.

| À éviter | À écrire |
|---|---|
| « bouton primary, état disabled » | « action principale, inactive si aucun titre n'est saisi » |
| « modal de confirmation » | « surface de confirmation qui bloque toute autre interaction » |
| « toast de succès » | « notification non bloquante signalant la réussite » |
| « stocké en localStorage » | « données conservées sur l'appareil » |

Un terme du produit s'écrit comme dans le glossaire. Une région de l'écran s'écrit comme dans
`docs/reference/interface.md`.

## Structure

````markdown
## <Nom de l'écran>

<Une phrase : qui utilise l'écran, et ce qu'il y accomplit.>

Maquette : <lien>. Couvre : <UC, US, NFR, AR>. Espaces : <CAMPAIGN, ONE_SHOT, PERSONAL>.

| Zone | Rôle | Présence | Vue par |
|---|---|---|---|
| <nom> | <une phrase> | <toujours visible, par défaut, configurable> | <MJ, joueur, tous> |

**Actions**

- <verbe et condition> → <résultat observable, et l'écran où l'on se trouve ensuite> (<UC ou AR>)

**États**

- Vide : <…>
- Chargé : <…>
- Erreur : <…>

**Accessibilité** : <changements annoncés sans action ; ordre de lecture à distance>.
````

N'écrire que les zones et les états propres à l'écran : les bandeaux, la recherche, l'accès au compte et les
garanties d'accessibilité communes sont décrits une fois, dans `docs/reference/interface.md`. Sa carte de navigation dit
aussi comment on arrive à chaque écran.

## Sections à ajouter au besoin

| Section | Quand | Elle dit |
|---|---|---|
| Modes | L'écran a plusieurs modes (configuration, `LIVE`, `CLOSED`) | Ce qui déclenche le mode, et ce qui y est actif, désactivé ou absent |
| Partage | Une action change ce que les joueurs voient | Ce que montre l'indicateur de partage, et la différence entre partager et épingler |
| Mode local | L'écran est côté MJ et une fonction exige un compte | La fonction désactivée, et le texte de l'invite |
| Après le MVP | L'écran touche une fonction repoussée | L'élément et son rang |

Une section qui ne s'applique pas n'apparaît pas : pas de « sans objet ».

## Absent ou désactivé

- **Absent** : la fonction n'existe pas ici. Un espace personnel n'a pas de vue session (AR-14).
- **Désactivé** : la fonction existe, mais pas dans cet état. Dire ce qui la réactive.

## Repoussé ou non décidé

- **Après le MVP** : c'est décidé, la [matrice](../vision/matrice-de-priorites.md) donne le rang.
- **À décider** : personne n'a tranché. Le dire dans la fiche, et ouvrir une issue ou une question
  d'entretien.

NFR-ACC-04, la lecture à distance, ne vaut que pendant une session. Ne pas la citer sur un écran de
préparation.
