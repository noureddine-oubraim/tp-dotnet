using System.Text.Json;                  // JsonSerializer : objet <-> texte JSON
using Microsoft.EntityFrameworkCore;     // ToListAsync
using tp.Models;

namespace tp.Services;

// PANIER PERSISTANT : stocké dans un COOKIE du navigateur pendant 30 jours
// (avant : dans la Session, perdue après 30 min ou au redémarrage du serveur).
// Le client peut fermer le navigateur ou éteindre le PC : il retrouve son panier.
// Contenu du cookie (JSON) : { "MovieId": quantité }   ex : {"11":2,"16":1}
// static : pas besoin de créer d'objet, on appelle directement CartService.Add(...)
public static class CartService
{
    private const string CartCookie = "RpMovie.Cart";   // nom du cookie
    private const int LifetimeDays = 30;                // durée de vie du cookie
    public const int MaxQuantity = 99;                  // quantité max par film

    // Lit le cookie -> dictionnaire { idFilm : quantité }
    private static Dictionary<int, int> GetLines(HttpContext http)
    {
        // Si le panier a déjà été modifié pendant cette requête, on relit la nouvelle valeur
        // (HttpContext.Items), sinon on lit le cookie envoyé par le navigateur.
        string? json = http.Items[CartCookie] as string ?? http.Request.Cookies[CartCookie];
        if (string.IsNullOrEmpty(json))
            return new Dictionary<int, int>();   // pas de cookie : panier vide

        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new();   // texte JSON -> dictionnaire
        }
        catch (JsonException)
        {
            return new Dictionary<int, int>(); // cookie abîmé -> panier vide
        }
    }

    // Écrit le cookie avec une date d'expiration (= cookie PERSISTANT).
    private static void SaveLines(HttpContext http, Dictionary<int, int> lines)
    {
        var cleaned = lines.Where(l => l.Value > 0)                       // quantité 0 -> ligne supprimée
                           .ToDictionary(l => l.Key, l => Math.Min(l.Value, MaxQuantity));   // max 99

        string json = JsonSerializer.Serialize(cleaned);   // dictionnaire -> texte JSON
        http.Items[CartCookie] = json;                     // garde la nouvelle valeur pour la suite de la requête
        http.Response.Cookies.Append(CartCookie, json, new CookieOptions   // envoie le cookie au navigateur
        {
            Expires = DateTimeOffset.UtcNow.AddDays(LifetimeDays),        // sans Expires : effacé à la fermeture
            HttpOnly = true,                                              // illisible par le JavaScript (sécurité)
            IsEssential = true                                            // nécessaire au fonctionnement du site
        });
    }

    // Lignes du panier avec les infos des films (titre, prix à jour) lues en base.
    public static async Task<List<CartItem>> GetCartAsync(HttpContext http, tpContext context)
    {
        var lines = GetLines(http);                    // { id : quantité } depuis le cookie
        var ids = lines.Keys.ToList();                 // les ids des films du panier
        var movies = await context.Movie.Where(m => ids.Contains(m.Id)).ToListAsync();   // SELECT ... WHERE Id IN (...)

        return movies.Select(m => new CartItem         // film + quantité -> ligne de panier
        {
            MovieId = m.Id,
            Title = m.Title,
            Price = m.Price,                           // prix toujours à jour (le client ne peut pas le modifier)
            ImageUrl = m.ImageUrl,
            Quantity = lines[m.Id]
        }).OrderBy(i => i.Title).ToList();             // trié par titre
    }

    // Ajoute 1 exemplaire du film (crée la ligne si besoin).
    public static void Add(HttpContext http, int movieId)
    {
        var lines = GetLines(http);
        lines[movieId] = lines.GetValueOrDefault(movieId) + 1;   // 0 si absent, puis +1
        SaveLines(http, lines);
    }

    // Bouton "+" du panier.
    public static void Increase(HttpContext http, int movieId)
    {
        var lines = GetLines(http);
        if (lines.ContainsKey(movieId))
            lines[movieId]++;
        SaveLines(http, lines);
    }

    // Bouton "-" du panier.
    public static void Decrease(HttpContext http, int movieId)
    {
        var lines = GetLines(http);
        if (lines.ContainsKey(movieId))
            lines[movieId]--;                                             // à 0, la ligne disparaît (SaveLines)
        SaveLines(http, lines);
    }

    // Bouton "poubelle" : retire le film du panier.
    public static void Remove(HttpContext http, int movieId)
    {
        var lines = GetLines(http);
        lines.Remove(movieId);
        SaveLines(http, lines);
    }

    // Vide le panier (bouton "Vider" ou après la commande) : supprime le cookie.
    public static void Clear(HttpContext http)
    {
        http.Items[CartCookie] = "";
        http.Response.Cookies.Delete(CartCookie);
    }

    // Nombre total d'articles (badge du menu).
    public static int Count(HttpContext http)
    {
        return GetLines(http).Values.Sum();
    }
}
