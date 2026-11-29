using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo electrónico inválido")]
        public string correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string clave { get; set; } = string.Empty;
    }
}
