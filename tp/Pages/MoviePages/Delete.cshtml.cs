using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tp.Models;

namespace tp.Pages.MoviePages;

// Admin : suppression d'un film (page de confirmation puis suppression).
public class DeleteModel : PageModel
{
    private readonly tpContext _context;

    public DeleteModel(tpContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Movie Movie { get; set; } = default!;   // film à supprimer (affiché pour confirmation)

    // GET : affiche "Voulez-vous vraiment supprimer ce film ?"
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
        else
        {
            Movie = movie;
        }

        return Page();
    }

    // POST : supprime réellement le film.
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _context.Movie.FindAsync(id);   // FindAsync : recherche par clé primaire
        if (movie != null)
        {
            Movie = movie;
            _context.Movie.Remove(Movie);        // prépare le DELETE
            await _context.SaveChangesAsync();   // exécute le DELETE
        }

        return RedirectToPage("./Index");
    }
}
