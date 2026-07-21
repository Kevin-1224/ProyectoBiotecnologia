using System;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class ReservaEquipo
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El equipo es obligatorio")]
        public string IdEquipo { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string IdUsuario { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20)]
        public string Estado { get; set; } = "Pendiente";

        [Required(ErrorMessage = "El correo del estudiante es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
        public string CorreoEstudiante { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del estudiante es obligatorio")]
        public string NombreEstudiante { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido del estudiante es obligatorio")]
        public string ApellidoEstudiante { get; set; } = string.Empty;

        // Navigation
        public Equipo? Equipo { get; set; }
        public Usuario? Usuario { get; set; }
    }
}


