using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class TipoIdentificacion
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del tipo de identificaciÃ³n es obligatorio")]
        [StringLength(50)]
        public string NombreTipo { get; set; } = string.Empty;

        // Navigation: Un tipo de identificaciÃ³n tiene muchos usuarios
        public List<Usuario>? Usuarios { get; set; }
    }
}


