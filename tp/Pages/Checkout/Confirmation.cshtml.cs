using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace tp.Pages.Checkout;

// Page affichée après la commande : "Merci, votre commande n° ... est confirmée".
public class ConfirmationModel : PageModel
{
    // Infos affichées sur la page (remplies depuis TempData).
    public string? OrderNumber { get; private set; }     // numéro de la commande
    public string? OrderTotal { get; private set; }      // montant total
    public string? CustomerEmail { get; private set; }   // email du client
    public string? EmailError { get; private set; }      // message si l'envoi de l'email a échoué

    public IActionResult OnGet()
    {
        // TempData = données gardées le temps d'UNE redirection (envoyées par Checkout/Index).
        EmailError = TempData["EmailError"] as string;
        OrderNumber = TempData["OrderNumber"] as string;
        OrderTotal = TempData["OrderTotal"] as string;
        CustomerEmail = TempData["CustomerEmail"] as string;

        // Accès direct sans commande (ou page actualisée) -> retour à l'accueil.
        return OrderNumber == null ? RedirectToPage("/Index") : Page();
    }
}
