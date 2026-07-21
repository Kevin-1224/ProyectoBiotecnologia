using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class TipoPlanta
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del tipo de planta es obligatorio")]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        // Navigation: Un tipo de planta tiene muchas especies
        public List<Especie>? Especies { get; set; }
    }
}


