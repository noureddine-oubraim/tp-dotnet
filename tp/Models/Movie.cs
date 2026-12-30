using System.ComponentModel.DataAnnotations;          // attributs de validation et d'affichage
using System.ComponentModel.DataAnnotations.Schema;   // [Column] : type de la colonne en base

namespace tp.Models;

// Un film du catalogue = une ligne de la table "Movie" en base.
public class Movie
{
    public int Id { get; set; }   // clé primaire (générée automatiquement par la base)

    [StringLength(60, MinimumLength = 3)]   // titre entre 3 et 60 caractères
    [Required]                              // obligatoire
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Release Date")]   // libellé affiché
    [DataType(DataType.Date)]          // affiché comme une date (sans l'heure)
    [Required]
    public DateTime ReleaseDate { get; set; }

    [Range(1, 100)]                          // prix entre 1 et 100
    [DataType(DataType.Currency)]            // affiché comme un montant ($)
    [Column(TypeName = "decimal(18, 2)")]    // en base : nombre décimal avec 2 chiffres après la virgule
    public decimal Price { get; set; }

    [RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$")]   // commence par une majuscule, puis lettres et espaces
    [Required]
    [StringLength(30)]
    public string Genre { get; set; } = string.Empty;

    [RegularExpression(@"^[A-Z]+[a-zA-Z0-9""'\s-]*$")]   // ex : "PG-13", "R", "G"
    [StringLength(5)]
    [Required]
    public string Rating { get; set; } = string.Empty;   // classification (âge)

    [Display(Name = "Image")]
    [Url]                                   // doit être une URL valide
    public string? ImageUrl { get; set; }   // affiche du film (facultative : "?" = peut être null)
}
