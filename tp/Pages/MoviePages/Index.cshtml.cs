using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;   // SelectList : liste déroulante
namespace tp.Pages.MoviePages;

// Admin : liste des films (avec recherche par titre et filtre par genre). Point de départ du CRUD.
public class IndexModel : PageModel
{
    private readonly tpContext _context;   // accès à la base

    public IndexModel(tpContext context)   // injecté automatiquement
    {
        _context = context;
    }

    public IList<Movie> Movie { get; set; } = default!;   // films affichés dans le tableau

    [BindProperty(SupportsGet = true)]          // rempli depuis l'URL (?SearchString=...)
    public string? SearchString { get; set; }   // texte recherché

    public SelectList? Genres { get; set; }     // contenu de la liste déroulante des genres

    [BindProperty(SupportsGet = true)]          // rempli depuis l'URL (?MovieGenre=...)
    public string? MovieGenre { get; set; }     // genre choisi

    public async Task OnGetAsync()
    {
        // Requête LINQ : tous les genres triés (pas encore exécutée).
        IQueryable<string> genreQuery = from m in _context.Movie
                                        orderby m.Genre
                                        select m.Genre;

        // Requête de base : tous les films (pas encore exécutée).
        var movies = from m in _context.Movie
                     select m;

        if (!string.IsNullOrEmpty(SearchString))   // filtre par titre si une recherche est saisie
        {
            movies = movies.Where(s => s.Title.Contains(SearchString));
        }

        if (!string.IsNullOrEmpty(MovieGenre))     // filtre par genre si un genre est choisi
        {
            movies = movies.Where(x => x.Genre == MovieGenre);
        }

        Genres = new SelectList(await genreQuery.Distinct().ToListAsync());   // exécute la requête des genres (sans doublons)
        Movie = await movies.ToListAsync();                                    // exécute la requête des films (SQL envoyé ici)
    }
}
