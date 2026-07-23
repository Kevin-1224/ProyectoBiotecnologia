using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    /// <summary>
    /// Representa una planta madre dentro del sistema, utilizada como base para la propagación in vitro.
    /// </summary>
    public class PlantaMadre : ISoftDelete
    {
        /// <summary>
        /// Identificador único de la planta madre.
        /// </summary>
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Identificador de la especie a la que pertenece la planta madre.
        /// </summary>
        [Required(ErrorMessage = "La especie es obligatoria")]
        public string IdEspecie { get; set; }

        /// <summary>
        /// Código único asignado a la planta madre para su fácil identificación física.
        /// </summary>
        [Required(ErrorMessage = "El código asignado es obligatorio")]
        [StringLength(10)]
        public string CodigoAsignado { get; set; } = string.Empty;

        /// <summary>
        /// Fecha en que la planta madre fue introducida al laboratorio.
        /// </summary>
        [Required]
        public DateTime FechaIntroduccion { get; set; } = DateTime.UtcNow;

        public string? UrlFotografia { get; set; }

        [Required(ErrorMessage = "El estado fitosanitario es obligatorio")]
        [StringLength(50)]
        public string EstadoFitosanitario { get; set; } = "Sano";

        [StringLength(50)]
        public string? TipoExplante { get; set; }

        [StringLength(150)]
        public string? Origen { get; set; }

        public string? UsuarioId { get; set; }

        public bool BorradoLogico { get; set; } = false;

        // Navigation
        public Especie? Especie { get; set; }
        public Usuario? Usuario { get; set; }

        // Navigation: Colecciones
        public List<LoteCultivo>? LotesCultivo { get; set; }
        public List<PermisoAmbiental>? PermisosAmbientales { get; set; }
    }
}


