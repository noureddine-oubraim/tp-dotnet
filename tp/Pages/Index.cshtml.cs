using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;   // SelectList : liste déroulante des genres
using Microsoft.EntityFrameworkCore;
using tp.Models;
using tp.Services;

namespace tp.Pages
{
    // Page unique du client : dernières sorties + tous les films (recherche / genre) + ajout au panier.
    // PageModel = le "contrôleur" de la page Index.cshtml.
    public class IndexModel : PageModel
    {
        private readonly tpContext _context;   // accès à la base

        public IndexModel(tpContext context)   // injecté automatiquement
        {
            _context = context;
        }

        public IList<Movie> LatestMovies { get; set; } = new List<Movie>();   // les 4 dernières sorties
        public IList<Movie> Movies { get; set; } = new List<Movie>();         // tous les films (filtrés)
        public SelectList? Genres { get; set; }                               // liste déroulante des genres

        [BindProperty(SupportsGet = true)]          // rempli depuis l'URL (?SearchString=...)
        public string? SearchString { get; set; }   // texte recherché

        [BindProperty(SupportsGet = true)]          // rempli depuis l'URL (?MovieGenre=...)
        public string? MovieGenre { get; set; }     // genre choisi

        // Vrai si une recherche ou un genre est actif (on cache alors les "dernières sorties").
        public bool IsFiltered => !string.IsNullOrWhiteSpace(SearchString) || !string.IsNullOrWhiteSpace(MovieGenre);

        [TempData]                               // message gardé le temps d'une redirection
        public string? Message { get; set; }     // ex : « Inception » ajouté au panier.

        // GET / : prépare les données affichées.
        public async Task OnGetAsync()
        {
            var genres = await _context.Movie.Select(m => m.Genre).Distinct().OrderBy(g => g).ToListAsync();   // genres sans doublons, triés
            Genres = new SelectList(genres);

            var movies = from m in _context.Movie select m;   // requête de base (pas encore exécutée)
            if (!string.IsNullOrEmpty(SearchString))
            {
                movies = movies.Where(m => m.Title.Contains(SearchString));   // filtre par titre
            }
            if (!string.IsNullOrEmpty(MovieGenre))
            {
                movies = movies.Where(m => m.Genre == MovieGenre);             // filtre par genre
            }
            Movies = await movies.OrderBy(m => m.Title).ToListAsync();         // exécute la requête (SQL envoyé ici)

            if (!IsFiltered)
            {
                LatestMovies = await _context.Movie.OrderByDescending(m => m.ReleaseDate).Take(4).ToListAsync();   // 4 plus récents
            }
        }

        // Bouton « Ajouter au panier » : +1 (la quantité se règle ensuite dans le panier).
        // Appelé par asp-page-handler="AddToCart" -> POST /?id=5&handler=AddToCart
        public async Task<IActionResult> OnPostAddToCartAsync(int id)
        {
            var movie = await _context.Movie.FindAsync(id);   // vérifie que le film existe
            if (movie == null)
            {
                return NotFound();   // 404
            }

            CartService.Add(HttpContext, id);                  // +1 dans le cookie du panier
            Message = $"« {movie.Title} » ajouté au panier.";  // message de confirmation
            return RedirectToPage(new { SearchString, MovieGenre });   // Post -> Redirect -> Get, en gardant les filtres
        }
    }
}
