using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tp.Models;
using tp.Services;

namespace tp.Pages.MoviePages;

// Admin : modification d'un film.
public class EditModel : PageModel
{
    private readonly tpContext _context;
    private readonly OmdbService _omdb;

    public EditModel(tpContext context, OmdbService omdb)
    {
        _context = context;
        _omdb = omdb;
    }

    [BindProperty]                                  // rempli avec le formulaire au POST
    public Movie Movie { get; set; } = default!;

    // GET : charge le film pour pré-remplir le formulaire.
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null)
        {
            return NotFound();
        }
        Movie = movie;
        return Page();
    }

    // POST : enregistre les modifications.
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)   // données invalides : on réaffiche
        {
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Movie.ImageUrl))   // image vide : on cherche l'affiche sur OMDb
        {
            Movie.ImageUrl = await _omdb.GetPosterAsync(Movie.Title);
        }

        _context.Attach(Movie).State = EntityState.Modified;   // indique à EF que ce film existe et a été modifié (-> UPDATE)

        try
        {
            await _context.SaveChangesAsync();   // exécute l'UPDATE
        }
        catch (DbUpdateConcurrencyException)     // le film a été supprimé/modifié entre-temps
        {
            if (!MovieExists(Movie.Id))
            {
                return NotFound();   // il n'existe plus
            }
            else
            {
                throw;               // autre problème : on relance l'erreur
            }
        }

        return RedirectToPage("./Index");
    }

    // Vrai si un film avec cet id existe en base.
    private bool MovieExists(int id)
    {
        return _context.Movie.Any(e => e.Id == id);
    }
}
