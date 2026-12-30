using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tp.Models;
using tp.Services;

namespace tp.Pages.Checkout;

// CONTRÔLEUR de la commande : c'est lui qui CRÉE la commande (elle n'existe pas avant).
// Le client n'a pas de compte : il donne son nom et son email ici.
public class IndexModel : PageModel
{
    private readonly tpContext _context;            // pour lire le panier (films en base)
    private readonly OrderService _orders;          // création de la commande
    private readonly EmailService _emailService;    // emails de confirmation
    private readonly ILogger<IndexModel> _logger;   // journal (logs) des erreurs

    public IndexModel(tpContext context, OrderService orders, EmailService emailService, ILogger<IndexModel> logger)   // tout est injecté
    {
        _context = context;
        _orders = orders;
        _emailService = emailService;
        _logger = logger;
    }

    [BindProperty]                                     // rempli avec le formulaire (nom + email)
    public Customer Customer { get; set; } = new();

    public List<CartItem> Items { get; private set; } = new();   // récapitulatif du panier
    public decimal Total => Items.Sum(i => i.Total);             // montant à payer

    // GET /Checkout : affiche le formulaire + le récapitulatif.
    public async Task<IActionResult> OnGetAsync()
    {
        Items = await CartService.GetCartAsync(HttpContext, _context);
        if (!Items.Any())   // panier vide : rien à commander
        {
            return RedirectToPage("/Cart/Index");
        }

        return Page();
    }

    // POST /Checkout : le client a cliqué sur "Confirmer".
    public async Task<IActionResult> OnPostAsync()
    {
        Items = await CartService.GetCartAsync(HttpContext, _context);   // relit le panier (prix à jour)
        if (!Items.Any())
        {
            return RedirectToPage("/Cart/Index");
        }

        if (!ModelState.IsValid)   // nom ou email invalide (règles de Customer.cs)
        {
            return Page();         // réaffiche le formulaire avec les erreurs
        }

        // 1) Création + enregistrement de la commande (Creee -> Confirmee).
        Order order = await _orders.PlaceOrderAsync(Customer, Items);

        // 2) Emails (client + admin). Si l'envoi échoue, la commande reste valide.
        try
        {
            await _emailService.SendOrderEmailsAsync(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Envoi des emails de la commande {OrderNumber} échoué", order.Number);   // trace dans les logs
            TempData["EmailError"] = ex.InnerException != null ? $"{ex.Message} ({ex.InnerException.Message})" : ex.Message;   // affiché sur la page de confirmation
        }

        // Infos transmises à la page de confirmation (TempData = le temps d'une redirection).
        TempData["OrderNumber"] = order.Number;
        TempData["OrderTotal"] = order.Total.ToString("C");
        TempData["CustomerEmail"] = order.CustomerEmail;

        // 3) Le panier est transformé en commande -> on le vide.
        CartService.Clear(HttpContext);

        return RedirectToPage("./Confirmation");   // Post -> Redirect -> Get
    }
}
