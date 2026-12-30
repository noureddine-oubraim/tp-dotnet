namespace tp.Models;

// Forme de la réponse JSON de l'API OMDb (mêmes noms que dans le JSON, pour la désérialisation automatique).
public class OmdbMovie
{
    public string Title { get; set; } = "";     // titre du film
    public string Released { get; set; } = "";  // date de sortie (texte, ex : "16 Jul 2010")
    public string Genre { get; set; } = "";     // genres séparés par des virgules (ex : "Action, Sci-Fi")
    public string Rated { get; set; } = "";     // classification (ex : "PG-13")
    public string Poster { get; set; } = "";    // URL de l'affiche ("N/A" si absente)
    public string Response { get; set; } = "";  // "True" si le film a été trouvé, "False" sinon
    public string? Error { get; set; }          // message d'erreur d'OMDb (si Response = "False")
}
