using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tp.Models;
using tp.Services;

namespace tp.Pages.Cart;

// Page panier (/Cart) : affiche le panier et modifie les quantités.
public class IndexModel : PageModel
{
    private readonly tpContext _context;   // nécessaire pour relire les films en base

    public IndexModel(tpContext context)
    {
        _context = context;
    }

    public List<CartItem> Items { get; private set; } = new();   // lignes du panier
    public int Count => Items.Sum(i => i.Quantity);              // nombre d'articles
    public decimal Total => Items.Sum(i => i.Total);             // montant total

    // GET /Cart : lit le cookie + les films en base.
    public async Task OnGetAsync()
    {
        Items = await CartService.GetCartAsync(HttpContext, _context);
    }

    // Boutons de la page (asp-page-handler="Increase" etc.). Chacun modifie le cookie puis recharge la page.
    public IActionResult OnPostIncrease(int id)   // bouton +
    {
        CartService.Increase(HttpContext, id);
        return RedirectToPage();   // Post -> Redirect -> Get
    }

    public IActionResult OnPostDecrease(int id)   // bouton - (à 0 la ligne disparaît)
    {
        CartService.Decrease(HttpContext, id);
        return RedirectToPage();
    }

    public IActionResult OnPostRemove(int id)     // bouton poubelle
    {
        CartService.Remove(HttpContext, id);
        return RedirectToPage();
    }

    public IActionResult OnPostClear()            // bouton "Vider le panier"
    {
        CartService.Clear(HttpContext);
        return RedirectToPage();
    }
}
