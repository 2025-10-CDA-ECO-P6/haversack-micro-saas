# Decisions

Written by `dotnet cleanarch docs-index` from the frontmatter of each page:
edit the pages, then run it again.

- [Decisions](README.md) - Why an ADR is a last resort, when a choice still deserves one, how ADRs are numbered and superseded, and which decisions this project holds.
- [0001. The domain is not mapped by EF](0001-the-domain-is-not-mapped-by-ef.md) - Accepted. Why EF maps row records and never the domain types, and how an aggregate is persisted through rows, a mapper and a store.
- [0002. Events after commit, without an outbox](0002-events-after-commit-without-an-outbox.md) - Accepted. Why domain events are published in process after the commit, at most once, with no outbox and no retry.
- [0003. Use cases are Mediator messages, and ports are explicit](0003-use-cases-are-mediator-messages-and-ports-are-explicit.md) - Accepted. Why a use case is a Mediator message and its handler, and a feature's ports stay explicit interfaces.
- [0004. Ownership is in the query](0004-ownership-is-in-the-query.md) - Accepted. Why the owner is in every query's predicate, so another caller's record answers 404 exactly as a missing one.
- [1000. Sans compte, l'app marche sans serveur](1000-sans-compte-l-app-marche-sans-serveur.md) - Accepted. Pourquoi l'app sans compte fonctionne entièrement dans le navigateur, avec des contrôles simples, et laisse au serveur la vérification complète.
- [1001. Passer au compte est un import](1001-passer-au-compte-est-un-import.md) - Accepted. Pourquoi un espace local rejoint le compte une seule fois, en entier et dans un seul sens, au lieu d'être synchronisé.
- [1002. Tout contenu est un document](1002-tout-contenu-est-un-document.md) - Accepted. Pourquoi un scénario, une scène, un personnage ou une note sont un même objet, avec un type facultatif, et non des classes séparées.
- [1003. Un seul espace pour ranger](1003-un-seul-espace-pour-ranger.md) - Accepted. Pourquoi l'espace personnel, la campagne et le one-shot sont un même objet, l'espace, et pourquoi tout contenu en a un.
- [1004. L'accès passe par l'espace](1004-l-acces-passe-par-l-espace.md) - Accepted. Pourquoi le droit de lire une ressource vient de l'accès à son espace, décidé à un seul endroit, et pourquoi une image passe par son document.
- [1005. Le temps réel n'envoie qu'un signal](1005-le-temps-reel-n-envoie-qu-un-signal.md) - Accepted. Pourquoi le canal de la session dit seulement que la vue a changé, par SignalR et SSE, et s'ouvre avec un cookie.
- [1006. Un invité n'est pas un compte](1006-un-invite-n-est-pas-un-compte.md) - Accepted. Pourquoi une personne qui joue une seule fois est reconnue par un accès et un cookie à elle, sans compte caché.
- [1007. Angular pour les deux apps](1007-angular-pour-les-deux-apps.md) - Accepted. Pourquoi l'application et la page publique sont écrites avec Angular, et non avec Blazor ou deux technologies différentes.
