using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using tp.Models;

namespace tp.Pages.MoviePages;

// Admin : affiche le détail d'un film.
public class DetailsModel : PageModel
{
    private readonly tpContext _context;
    public DetailsModel(tpContext context)
    {
        _context = context;
    }

    public Movie Movie { get; set; } = default!;   // film affiché

    // GET /MoviePages/Details?id=5
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)   // pas d'id dans l'URL
        {
            return NotFound();   // erreur 404
        }

        var movie = await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);   // cherche le film (null si absent)
        if (movie is null)
        {
            return NotFound();
        }
        else
        {
            Movie = movie;
        }

        return Page();   // affiche la page
    }
}
