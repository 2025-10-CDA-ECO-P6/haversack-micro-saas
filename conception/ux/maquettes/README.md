# Maquettes

Les 25 écrans du MVP en basse fidélité. Ouvrir [le hub](hub.html) dans un navigateur pour passer d'un écran à l'autre. Une
maquette charge React et ses polices depuis Internet : il faut être en ligne.

Le tableau des écrans, avec leur maquette, leur public, leurs cas d'utilisation et leur feature, est dans
[l'interface](../../../docs/reference/interface.md#écrans).

**La page `ecrans.md` de la feature fait foi.** La maquette se corrige dans le même changement qu'elle. Un écart qui reste
se note dans la page de la feature, pas ici.

## Modifier une maquette

`support.js` est un fichier généré, partagé par toutes : ne pas le modifier. Ne pas exporter l'outil de
design par-dessus ce dossier : ses exports décalent les noms. Vérifier chaque export par son contenu, puis
le renommer et faire pointer son script vers `../../support.js`.
