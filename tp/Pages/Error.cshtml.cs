using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace tp.Pages
{
    // Page d'erreur affichée en production quand une exception n'est pas gérée (voir UseExceptionHandler dans Program.cs).
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]   // jamais mise en cache
    [IgnoreAntiforgeryToken]                                                                // pas de vérification du jeton anti-falsification
    public class ErrorModel : PageModel
    {
        public string? RequestId { get; set; }   // identifiant de la requête (utile pour retrouver l'erreur dans les logs)

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public void OnGet()
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        }
    }

}
