using System.ComponentModel.DataAnnotations;   // attributs de validation ([Required], [EmailAddress]...)

namespace tp.Models;

// Informations saisies par le client au moment de valider le panier (pas de compte : juste nom + email).
// Ce n'est pas une table : ces infos sont copiées dans la commande (Order).
public class Customer
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]                                            // champ obligatoire
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Le nom doit faire entre 2 et 60 caractères.")] // longueur 2 à 60
    [Display(Name = "Nom complet")]                                                                 // libellé affiché dans le formulaire
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]   // champ obligatoire
    [EmailAddress(ErrorMessage = "Adresse email invalide.")] // doit avoir le format d'un email
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
}
