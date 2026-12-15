---
type: decision
title: 1001. Passer au compte est un import
description: Pourquoi un espace local rejoint le compte une seule fois, en entier et dans un seul sens, au lieu d'être synchronisé.
status: Accepted
---

# 1001. Passer au compte est un import

Status: Accepted

## Context

Un MJ qui crée un compte veut y retrouver ce qu'il a préparé sans compte. Le contenu vient d'un navigateur : le serveur
ne peut pas lui faire confiance, ni prouver à qui il appartient. Une coupure peut tomber au pire moment, entre
l'enregistrement et la réponse. Personne ne doit perdre sa campagne.

## Decision

- Chaque espace passe **une fois, en entier, du navigateur vers le serveur**. Il n'y a ni retour, ni fusion.
- Une requête porte un seul espace. Tout est enregistré, ou rien.
- Le contenu est revalidé comme s'il venait d'un inconnu. Le propriétaire est toujours le compte connecté.
- Le format est celui de l'export, avec un numéro de version obligatoire.
- La copie locale n'est effacée qu'après un succès confirmé. Le serveur garde une empreinte de chaque import, pour
  reconnaître une reprise et ne rien effacer de plus récent.

Rien n'est codé. Les [scénarios du mode local](../features/local-mode/acceptation.md) diront si la décision est tenue,
dont la reprise après une coupure et le refus sans écriture.

## Alternatives considered

- **Synchroniser en continu.** L'app marcherait hors ligne avec un compte, mais il faudrait un journal de modifications et
  une façon de régler chaque conflit. C'est un produit en soi.
- **Tout importer en une fois.** Un seul défaut bloquerait les autres espaces, et la requête serait plus lourde.
- **Importer document par document.** Une coupure laisserait un espace à moitié rempli, avec des liens vers rien.
- **Demander une preuve que le contenu appartient au MJ.** Impossible : le navigateur ne partage aucun secret avec le
  serveur. Une confirmation à l'écran répond au risque réel, celui d'un ordinateur partagé.

## Consequences

- Aucun conflit à résoudre, et aucun état intermédiaire à réparer.
- Le même format sert deux usages : un changement du format touche l'export et l'import.
- Les anciennes versions publiées du format doivent rester lisibles.
- Une fois en ligne, l'espace demande le réseau. Garder une saisie pendant une coupure est un autre sujet
  (NFR-OFF-04, dans [les exigences](../reference/exigences.md)).

## Revisit when

Des MJ demandent à préparer hors ligne **avec** leur compte, et l'abandon du mode local pour cette raison est mesuré.
