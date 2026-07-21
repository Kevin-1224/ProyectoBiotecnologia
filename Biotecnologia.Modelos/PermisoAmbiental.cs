using System;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class PermisoAmbiental
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "La planta madre es obligatoria")]
        public string IdPlantaMadre { get; set; }

        [Required(ErrorMessage = "El nÃºmero de resoluciÃ³n es obligatorio")]
        [StringLength(100)]
        public string NumeroResolucion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La URL del archivo PDF es obligatoria")]
        public string UrlArchivoPdf { get; set; } = string.Empty;

        [Required]
        public DateTime FechaEmision { get; set; } = DateTime.UtcNow;

        // Navigation
        public PlantaMadre? PlantaMadre { get; set; }
    }
}


