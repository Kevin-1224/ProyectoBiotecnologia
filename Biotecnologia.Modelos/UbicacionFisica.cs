using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class UbicacionFisica
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del cuerpo es obligatorio")]
        [StringLength(20)]
        public string NombreCuerpo { get; set; } = string.Empty;

        [Required]
        public int NumeroPiso { get; set; }

        [Required(ErrorMessage = "El estado de la ubicaciÃ³n es obligatorio")]
        [StringLength(20)]
        public string EstadoUbicacion { get; set; } = "Disponible";

        // Navigation
        public List<LoteCultivo>? LotesCultivo { get; set; }
    }
}


