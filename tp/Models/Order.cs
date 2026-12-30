namespace tp.Models;

// États d'une commande (voir le diagramme d'état).
public enum OrderStatus
{
    Creee,      // créée par le contrôleur Checkout, pas encore confirmée
    Confirmee,  // enregistrée et confirmée au client
    Expediee,   // envoyée par l'admin
    Livree,     // reçue par le client (état final)
    Annulee     // annulée (état final)
}

// Une commande n'existe PAS au départ : elle est créée par le contrôleur Checkout
// (Order.Create) au moment où le client valide son panier.
// = une ligne de la table "Orders".
public class Order
{
    public int Id { get; set; }                                   // clé primaire
    public string Number { get; set; } = string.Empty;            // numéro lisible : CMD-20261222-A1B2C3
    public string CustomerName { get; set; } = string.Empty;      // nom saisi par le client
    public string CustomerEmail { get; set; } = string.Empty;     // email saisi par le client
    public DateTime CreatedAt { get; set; }                       // date de création

    // État actuel. "private set" : on ne peut le changer QUE par Confirm / Ship / Deliver / Cancel.
    public OrderStatus Status { get; private set; } = OrderStatus.Creee;

    public decimal Total { get; set; }                            // montant total

    public List<OrderLine> Lines { get; set; } = new();           // lignes de la commande (relation 1 -> plusieurs)

    // Fabrique : crée la commande à partir du panier (état initial = Creee).
    public static Order Create(Customer customer, List<CartItem> cart)
    {
        if (!cart.Any())   // sécurité : pas de commande avec un panier vide
            throw new InvalidOperationException("Impossible de créer une commande avec un panier vide.");

        return new Order
        {
            Number = $"CMD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",   // date + 6 caractères aléatoires
            CustomerName = customer.FullName,
            CustomerEmail = customer.Email,
            CreatedAt = DateTime.UtcNow,
            Total = cart.Sum(i => i.Total),                // somme des lignes du panier
            Lines = cart.Select(i => new OrderLine         // chaque ligne du panier devient une ligne de commande
            {
                MovieId = i.MovieId,
                Title = i.Title,                           // titre COPIÉ
                UnitPrice = i.Price,                       // prix COPIÉ (au moment de l'achat)
                Quantity = i.Quantity
            }).ToList()
        };
    }

    // ---- Transitions autorisées (machine à états) ----
    // MoveTo(nouvel état, états de départ autorisés)
    public void Confirm() => MoveTo(OrderStatus.Confirmee, OrderStatus.Creee);                        // Créée -> Confirmée
    public void Ship() => MoveTo(OrderStatus.Expediee, OrderStatus.Confirmee);                        // Confirmée -> Expédiée
    public void Deliver() => MoveTo(OrderStatus.Livree, OrderStatus.Expediee);                        // Expédiée -> Livrée
    public void Cancel() => MoveTo(OrderStatus.Annulee, OrderStatus.Creee, OrderStatus.Confirmee);    // Créée ou Confirmée -> Annulée

    // Utilisés par la page admin pour afficher ou cacher les boutons.
    public bool CanShip => Status == OrderStatus.Confirmee;
    public bool CanDeliver => Status == OrderStatus.Expediee;
    public bool CanCancel => Status is OrderStatus.Creee or OrderStatus.Confirmee;

    // Change l'état seulement si l'état actuel fait partie des états autorisés, sinon exception.
    private void MoveTo(OrderStatus target, params OrderStatus[] allowedFrom)
    {
        if (!allowedFrom.Contains(Status))
            throw new InvalidOperationException($"Transition interdite : {Status} -> {target}.");
        Status = target;
    }
}

// Ligne de commande : on COPIE le titre et le prix au moment de l'achat
// (si le prix du film change plus tard, la commande ne change pas).
// = une ligne de la table "OrderLines".
public class OrderLine
{
    public int Id { get; set; }                          // clé primaire
    public int OrderId { get; set; }                     // clé étrangère : la commande à laquelle appartient la ligne
    public int MovieId { get; set; }                     // film acheté
    public string Title { get; set; } = string.Empty;    // titre au moment de l'achat
    public decimal UnitPrice { get; set; }               // prix unitaire au moment de l'achat
    public int Quantity { get; set; }                    // quantité

    public decimal LineTotal => UnitPrice * Quantity;    // calculé (pas stocké en base)
}
