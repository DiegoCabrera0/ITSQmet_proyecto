using System.ComponentModel.DataAnnotations;

namespace ITSQMet_Educativo.Models
{
    public class EstudianteRegistroViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Cedula { get; set; } = string.Empty;

        [Required]
        public string Carrera { get; set; } = string.Empty;

        [Required]
        public string CodigoProfesor { get; set; } = string.Empty;
    }
}
