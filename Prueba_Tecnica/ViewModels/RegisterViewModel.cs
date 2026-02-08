using System.ComponentModel.DataAnnotations;

namespace Prueba_Tecnica.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;
        [Required(ErrorMessage ="El correo es obligatorio")]
        [EmailAddress(ErrorMessage ="El formato no es el correcto")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage ="La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
