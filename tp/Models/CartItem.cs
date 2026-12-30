namespace tp.Models;

// Ligne du panier affichée : construite à partir du cookie (id + quantité)
// et des infos du film lues en base (titre, prix, image).
// Ce n'est PAS une table : elle n'existe que le temps d'afficher la page.
public class CartItem
{
    public int MovieId { get; set; }                     // id du film
    public string Title { get; set; } = string.Empty;    // titre (lu en base)
    public decimal Price { get; set; }                   // prix actuel (lu en base)
    public string? ImageUrl { get; set; }                // affiche (lue en base)
    public int Quantity { get; set; }                    // quantité (lue dans le cookie)

    public decimal Total => Price * Quantity;            // total de la ligne (calculé)
}
