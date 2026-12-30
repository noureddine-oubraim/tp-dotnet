using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tp.Models;
using tp.Services;

namespace tp.Pages.Admin;

// Admin : importe des films depuis OMDb à partir d'une liste de titres.
public class ImportModel : PageModel
{
    private readonly tpContext _context;   // accès à la base
    private readonly OmdbService _omdb;    // appels à l'API OMDb

    public ImportModel(tpContext context, OmdbService omdb)
    {
        _context = context;
        _omdb = omdb;
    }

    // Texte saisi : un titre par ligne
    [BindProperty]
    public string Titles { get; set; } = string.Empty;

    // Résultat affiché pour chaque titre (importé / déjà présent / introuvable)
    public List<string> Results { get; set; } = new();

    // GET : affiche le formulaire.
    public void OnGet()
    {
    }

    // POST : importe chaque titre.
    public async Task<IActionResult> OnPostAsync()
    {
        var titles = Titles
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)   // découpe ligne par ligne, enlève les vides et les espaces
            .Distinct();                                                                           // sans doublons

        foreach (string title in titles)
        {
            OmdbMovie? data = await _omdb.GetMovieAsync(title);   // demande le film à OMDb

            if (data == null)   // OMDb ne le connaît pas
            {
                Results.Add($"❌ « {title} » : introuvable sur OMDb");
            }
            else if (await _context.Movie.AnyAsync(m => m.Title == data.Title))   // déjà en base
            {
                Results.Add($"➖ « {data.Title} » : déjà dans le catalogue");
            }
            else   // nouveau film : on l'ajoute
            {
                _context.Movie.Add(OmdbService.ToMovie(data));   // conversion OmdbMovie -> Movie
                await _context.SaveChangesAsync();
                Results.Add($"✅ « {data.Title} » : importé");
            }
        }

        return Page();   // réaffiche la page avec les résultats
    }
}
