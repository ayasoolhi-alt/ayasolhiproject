
using System.ComponentModel.DataAnnotations;

namespace AyaSolhi_MVC.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Veuillez saisir votre email ou nom d'utilisateur.")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez saisir votre mot de passe.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
