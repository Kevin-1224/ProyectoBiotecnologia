using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Proyecto
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del proyecto es obligatorio")]
        [StringLength(150)]
        public string NombreProyecto { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripciÃ³n es obligatoria")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo de proyecto es obligatorio")]
        [StringLength(50)]
        public string TipoProyecto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20)]
        public string Estado { get; set; } = "Activo";

        [Required]
        public DateTime FechaInicio { get; set; } = DateTime.UtcNow;

        public DateTime? FechaFin { get; set; }

        // Navigation
        [Required(ErrorMessage = "La planta madre es obligatoria")]
        public string IdPlantaMadre { get; set; }

        public List<ProyectoUsuario>? ProyectosUsuarios { get; set; }
        public PlantaMadre? PlantaMadre { get; set; }
        public List<LoteCultivo>? LotesCultivo { get; set; }
        public List<Documento>? Documentos { get; set; }
    }
}


