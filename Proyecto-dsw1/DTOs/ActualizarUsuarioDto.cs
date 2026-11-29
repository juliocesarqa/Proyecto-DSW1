using System.ComponentModel.DataAnnotations;

namespace Proyecto_dsw1.DTOs
{
    public class ActualizarUsuarioDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres")]
        [Display(Name = "Nombre completo")]
        public string nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo electrónico inválido")]
        [StringLength(50, ErrorMessage = "El correo no puede superar los 50 caracteres")]
        [Display(Name = "Correo electrónico")]
        public string correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El documento de identidad es obligatorio")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "El documento debe tener entre 8 y 15 caracteres")]
        [Display(Name = "Documento de identidad (DNI/CE)")]
        public string documentoIdentidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime fechaNacimiento { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio")]
        [Display(Name = "Rol del usuario")]
        public int RolId { get; set; }

        // Opcional: si se deja vacío se mantiene la contraseña actual
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña (opcional)")]
        public string? clave { get; set; }
    }
}
