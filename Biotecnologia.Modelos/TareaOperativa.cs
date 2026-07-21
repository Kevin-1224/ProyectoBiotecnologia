using System;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class TareaOperativa
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string IdUsuario { get; set; }

        [Required(ErrorMessage = "El tipo de tarea es obligatorio")]
        [StringLength(100)]
        public string TipoTarea { get; set; } = string.Empty;

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20)]
        public string Estado { get; set; } = "Pendiente";

        [Required]
        public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;

        public DateTime? FechaCompletada { get; set; }

        // Navigation
        public Usuario? Usuario { get; set; }
    }
}


