using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tp.Models;
using tp.Services;

namespace tp.Pages.Admin;

// Gestion des commandes par l'admin : fait avancer la commande dans son diagramme d'état
// (Confirmée -> Expédiée -> Livrée, ou Annulée).
public class OrdersModel : PageModel
{
    private readonly OrderService _orders;   // service des commandes (injecté)

    public OrdersModel(OrderService orders)
    {
        _orders = orders;
    }

    public List<Order> Orders { get; private set; } = new();   // commandes affichées dans le tableau

    [TempData]                                  // message gardé pendant la redirection
    public string? Message { get; set; }

    // GET /Admin/Orders : charge toutes les commandes.
    public async Task OnGetAsync()
    {
        Orders = await _orders.GetAllAsync();
    }

    // Boutons de la page (asp-page-handler="Ship" / "Deliver" / "Cancel") : chacun applique une transition.
    public Task<IActionResult> OnPostShipAsync(int id) => ChangeAsync(id, o => o.Ship());         // -> Expédiée
    public Task<IActionResult> OnPostDeliverAsync(int id) => ChangeAsync(id, o => o.Deliver());   // -> Livrée
    public Task<IActionResult> OnPostCancelAsync(int id) => ChangeAsync(id, o => o.Cancel());     // -> Annulée

    // Code commun aux 3 boutons : applique la transition puis recharge la page.
    private async Task<IActionResult> ChangeAsync(int id, Action<Order> transition)
    {
        try
        {
            await _orders.ChangeStatusAsync(id, transition);
        }
        catch (InvalidOperationException ex)
        {
            Message = ex.Message; // transition interdite (ex : Livrée -> Annulée) : on affiche l'erreur
        }
        return RedirectToPage();   // Post -> Redirect -> Get (pas de double envoi si F5)
    }
}
