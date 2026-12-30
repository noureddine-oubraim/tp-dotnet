using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace tp.Pages.Admin;

// Tableau de bord de l'admin : statistiques sur le catalogue.
public class DashboardModel : PageModel
{
    private readonly tpContext _context;   // accès à la base

    public DashboardModel(tpContext context)   // tpContext est fourni automatiquement (injection de dépendances)
    {
        _context = context;
    }

    // Une ligne du tableau "statistiques par genre" (record = petite classe en lecture seule).
    public record GenreStat(string Genre, int Count, decimal AveragePrice);

    public int MovieCount { get; private set; }        // nombre de films
    public int GenreCount { get; private set; }        // nombre de genres
    public decimal AveragePrice { get; private set; }  // prix moyen
    public decimal CatalogValue { get; private set; }  // somme des prix
    public List<GenreStat> Stats { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var movies = await _context.Movie.AsNoTracking().ToListAsync();   // tous les films (AsNoTracking : lecture seule, plus rapide)

        MovieCount = movies.Count;
        if (MovieCount == 0) return;   // catalogue vide : rien à calculer

        AveragePrice = Math.Round(movies.Average(m => m.Price), 2);   // moyenne arrondie à 2 décimales
        CatalogValue = movies.Sum(m => m.Price);

        Stats = movies
            .GroupBy(m => m.Genre)                                                              // regroupe par genre
            .Select(g => new GenreStat(g.Key, g.Count(), Math.Round(g.Average(m => m.Price), 2))) // nb de films + prix moyen par genre
            .OrderByDescending(s => s.Count)                                                    // genres les plus fournis d'abord
            .ThenBy(s => s.Genre)                                                               // puis ordre alphabétique
            .ToList();

        GenreCount = Stats.Count;
    }
}
