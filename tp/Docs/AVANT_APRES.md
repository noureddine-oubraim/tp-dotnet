# Avant / Après (partie obligatoire)

- Version d'origine : `..\tp_AVANT_backup\`
- Version complète (avec Repository, Strategy, Benchmark — à remettre plus tard) : `..\tp_COMPLET_backup\`

| # | Demande du prof | AVANT | APRÈS |
|---|---|---|---|
| 1 | Panier persistant | Panier en **Session** (mémoire serveur, perdu après 30 min ou au redémarrage). | Panier dans un **cookie persistant** `RpMovie.Cart` (JSON `{"idFilm":quantité}`), expire dans **30 jours**, rien en base. Pas de compte : nom + email demandés à la validation. |
| 2 | Ajouter / modifier / supprimer la quantité | +1 / −1 / supprimer. | Bouton « Ajouter au panier » (+1) sur l'accueil ; dans le panier : − / + (à 0 la ligne disparaît), supprimer, vider. Max 99. |
| 3 | Retrouver le panier | Impossible (Session perdue). | Le client ferme le navigateur / éteint le PC → revient (< 30 jours) → **panier retrouvé**. Limite : autre navigateur = panier vide. |
| + | Commandes + diagramme d'état | Juste un numéro affiché + email. | `Order` / `OrderLine` en base. Le contrôleur `Checkout` **crée** la commande (`Order.Create`) → `Créée` → `Confirmée` ; l'admin : `Expédiée` → `Livrée`, ou `Annulée`. |

## Ce qui a changé dans le code
- `Services/CartService.cs` : toujours une classe **statique** comme avant, mais elle prend `HttpContext` (cookie) au lieu de `ISession`. Le cookie ne garde que l'id et la quantité ; titre et prix sont relus en base (`GetCartAsync`).
- Une seule page client : `Pages/Index` (dernières sorties + tous les films + ajout au panier).
- `Models/Order.cs`, `Services/OrderService.cs`, `Pages/Checkout/Index.cshtml.cs` (crée la commande), `Pages/Admin/Orders`.
- Migrations appliquées automatiquement au démarrage. Dernière : `..._RemovePromotion` (retire Subtotal / Discount / PromotionLabel de `Orders`).

## Diagrammes
`Docs/Diagrammes/PDF/` : classes (domaine, conception), 3 séquences (ajout panier, retrouver le panier, valider la commande), état de la commande.

## Plus tard (optionnel, déjà prêt dans `tp_COMPLET_backup`)
4. ProductRepository + CartService injecté (interface `ICartService`)
5. Pattern Strategy pour les promotions
6. Benchmark Entity Framework (`tp.Benchmarks`)
