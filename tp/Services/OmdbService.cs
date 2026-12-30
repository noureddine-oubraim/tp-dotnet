using System.Globalization;   // CultureInfo : lire les dates au format anglais
using tp.Models;

namespace tp.Services;

// Appels à l'API OMDb (https://www.omdbapi.com) : récupère les infos et l'affiche d'un film à partir de son titre.
public class OmdbService
{
    private readonly HttpClient _http;     // client HTTP fourni par AddHttpClient (Program.cs)
    private readonly string _apiKey;       // clé de l'API (dans appsettings.json)

    public OmdbService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["Omdb:ApiKey"]!;   // lit "Omdb:ApiKey" dans la configuration
    }

    // Cherche un film par son titre. Renvoie null s'il n'existe pas.
    public async Task<OmdbMovie?> GetMovieAsync(string title)
    {
        string url = $"https://www.omdbapi.com/?t={Uri.EscapeDataString(title)}&apikey={_apiKey}";   // EscapeDataString : encode les espaces / accents
        OmdbMovie? data = await _http.GetFromJsonAsync<OmdbMovie>(url);                             // appel GET + conversion JSON -> OmdbMovie

        return data != null && data.Response == "True" ? data : null;   // "True" = film trouvé
    }

    // Utilisé par Create / Edit quand le champ Image est vide : renvoie l'URL de l'affiche.
    public async Task<string?> GetPosterAsync(string title)
    {
        OmdbMovie? data = await GetMovieAsync(title);
        return data == null || data.Poster == "N/A" ? null : data.Poster;   // "N/A" = pas d'affiche
    }

    // Transforme la réponse OMDb en Movie, en respectant les règles de validation de Movie.cs.
    public static Movie ToMovie(OmdbMovie data)
    {
        // Date de sortie : si elle est illisible, on met la date du jour.
        DateTime releaseDate = DateTime.TryParse(data.Released, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : DateTime.Today;

        return new Movie
        {
            Title = data.Title.Length > 60 ? data.Title[..60] : data.Title,               // coupé à 60 caractères (limite de Movie)
            ReleaseDate = releaseDate,
            Genre = data.Genre.Split(',')[0].Replace("-", " ").Trim(),                     // "Action, Sci-Fi" -> "Action"
            Rating = data.Rated == "N/A" || data.Rated.Length > 5 ? "NR" : data.Rated,     // "NR" = non classé
            Price = releaseDate.Year >= 2015 ? 14.99M : releaseDate.Year >= 2000 ? 11.99M : 7.99M,   // prix selon l'année
            ImageUrl = data.Poster == "N/A" ? null : data.Poster
        };
    }
}
