using System.ComponentModel.DataAnnotations;

namespace Prueba_Tecnica.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="El correo es obligatorio")]
        [EmailAddress(ErrorMessage ="El correo es incorrecto")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage ="La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
