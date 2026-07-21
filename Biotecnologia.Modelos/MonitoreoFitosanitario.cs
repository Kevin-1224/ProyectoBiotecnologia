using System;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class MonitoreoFitosanitario
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El lote de cultivo es obligatorio")]
        public string IdLoteCultivo { get; set; }

        [Required]
        public DateTime FechaEvaluacion { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "El nivel de fenolizaciÃ³n es obligatorio")]
        [StringLength(20)]
        public string NivelFenolizacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nivel de contaminaciÃ³n es obligatorio")]
        [StringLength(20)]
        public string NivelContaminacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Las observaciones son obligatorias")]
        public string Observaciones { get; set; } = string.Empty;

        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string IdUsuario { get; set; }

        // Navigation
        public LoteCultivo? LoteCultivo { get; set; }
        public Usuario? Usuario { get; set; }
    }
}


