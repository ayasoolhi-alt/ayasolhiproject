
using System.ComponentModel.DataAnnotations;

namespace AyaSolhi_MVC.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Veuillez saisir votre nom complet.")]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez saisir votre nom d'utilisateur.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez saisir votre email.")]
        [EmailAddress(ErrorMessage = "Email invalide.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez saisir votre mot de passe.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez confirmer votre mot de passe.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
