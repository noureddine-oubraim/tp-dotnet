using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tp.Models;
using tp.Services;

namespace tp.Pages.MoviePages;

// Admin : ajout d'un film.
public class CreateModel : PageModel
{
    private readonly tpContext _context;   // accès à la base
    private readonly OmdbService _omdb;    // pour trouver l'affiche automatiquement

    public CreateModel(tpContext context, OmdbService omdb)
    {
        _context = context;
        _omdb = omdb;
    }

    // GET : affiche le formulaire vide.
    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]                                  // rempli avec les champs du formulaire
    public Movie Movie { get; set; } = default!;

    // POST : enregistre le nouveau film.
    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)   // règles de Movie.cs non respectées
        {
            return Page();         // réaffiche le formulaire avec les erreurs
        }

        if (string.IsNullOrWhiteSpace(Movie.ImageUrl))   // pas d'image saisie
        {
            Movie.ImageUrl = await _omdb.GetPosterAsync(Movie.Title);   // on cherche l'affiche sur OMDb
        }

        _context.Movie.Add(Movie);           // prépare l'INSERT
        await _context.SaveChangesAsync();   // exécute l'INSERT

        return RedirectToPage("./Index");    // retour à la liste
    }
}
