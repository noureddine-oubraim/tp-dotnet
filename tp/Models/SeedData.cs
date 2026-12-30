using Microsoft.EntityFrameworkCore;

namespace tp.Models;

// Prépare la base au démarrage (appelé dans Program.cs).
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<tpContext>();   // récupère la base via l'injection de dépendances

        // Applique automatiquement les migrations (création / mise à jour des tables).
        await context.Database.MigrateAsync();

        if (await context.Movie.AnyAsync())
            return;   // la table contient déjà des films : on ne fait rien

        // Base vide : on ajoute 4 films de départ.
        context.Movie.AddRange(
            new Movie { Title = "When Harry Met Sally", ReleaseDate = DateTime.Parse("1989-2-12"), Genre = "Romantic Comedy", Price = 7.99M, Rating = "R" },
            new Movie { Title = "Ghostbusters ", ReleaseDate = DateTime.Parse("1984-3-13"), Genre = "Comedy", Price = 8.99M, Rating = "G" },
            new Movie { Title = "Ghostbusters 2", ReleaseDate = DateTime.Parse("1986-2-23"), Genre = "Comedy", Price = 9.99M, Rating = "G" },
            new Movie { Title = "Rio Bravo", ReleaseDate = DateTime.Parse("1959-4-15"), Genre = "Western", Price = 3.99M, Rating = "R" }
        );
        await context.SaveChangesAsync();   // INSERT en base
    }
}
