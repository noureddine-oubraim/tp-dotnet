using Microsoft.EntityFrameworkCore;   // Entity Framework Core (ORM : classes C# <-> tables SQL)
using tp.Models;

// DbContext = la connexion à la base de données.
// Tables : le catalogue (Movie) et les commandes (Orders / OrderLines).
// Le panier n'est PAS en base : il est stocké dans un cookie (voir CartService).
public class tpContext(DbContextOptions<tpContext> options) : DbContext(options)   // options (chaîne de connexion) fournies par Program.cs
{
    public DbSet<Movie> Movie { get; set; } = default!;           // table des films
    public DbSet<Order> Orders { get; set; } = default!;          // table des commandes
    public DbSet<OrderLine> OrderLines { get; set; } = default!;  // table des lignes de commande

    // Configuration fine des tables (en plus des attributs dans les modèles).
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Order>().HasIndex(o => o.Number).IsUnique();                                 // pas deux commandes avec le même numéro
        builder.Entity<Order>().Property(o => o.Status).HasConversion<string>().HasMaxLength(20);   // l'état est stocké en texte ("Confirmee"...) et non en nombre
        builder.Entity<Order>().Property(o => o.Number).HasMaxLength(30);                           // numéro : 30 caractères max

        builder.Entity<Order>().Property(o => o.Total).HasColumnType("decimal(18,2)");             // montants avec 2 décimales
        builder.Entity<OrderLine>().Property(l => l.UnitPrice).HasColumnType("decimal(18,2)");
    }
}
