using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    /// <summary>
    /// Representa un lote de cultivo in vitro, que puede ser origen o derivado (repique) de otro lote.
    /// </summary>
    public class LoteCultivo
    {
        /// <summary>
        /// Identificador único del lote de cultivo.
        /// </summary>
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Identificador de la planta madre de la que se originó el cultivo.
        /// </summary>
        [Required(ErrorMessage = "La planta madre es obligatoria")]
        public string IdPlantaMadre { get; set; }

        public string? IdLotePadre { get; set; }

        /// <summary>
        /// Código utilizado para rastrear el lote a lo largo de su ciclo de vida.
        /// </summary>
        [Required(ErrorMessage = "El código de trazabilidad es obligatorio")]
        [StringLength(50)]
        public string CodigoTrazabilidad { get; set; } = string.Empty;

        /// <summary>
        /// Número de veces que este material ha sido subcultivado (repicado).
        /// </summary>
        [Required]
        public int NumeroRepique { get; set; }

        /// <summary>
        /// Cantidad de frascos o recipientes iniciales en el lote.
        /// </summary>
        public int CantidadMuestrasInicial { get; set; } = 1;

        /// <summary>
        /// Fecha en que se realizó la siembra o repique.
        /// </summary>
        [Required]
        public DateTime FechaSiembra { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Identificador del medio de cultivo utilizado.
        /// </summary>
        [Required(ErrorMessage = "El medio de cultivo es obligatorio")]
        public string IdMedioCultivo { get; set; }

        /// <summary>
        /// Identificador del proyecto al cual pertenece este lote.
        /// </summary>
        [Required(ErrorMessage = "El proyecto es obligatorio")]
        public string IdProyecto { get; set; }

        [Required(ErrorMessage = "La ubicaciÃ³n fÃ­sica es obligatoria")]
        public string IdUbicacionFisica { get; set; }

        [Required(ErrorMessage = "La fase de cultivo es obligatoria")]
        public string IdFaseCultivo { get; set; }

        [Required(ErrorMessage = "El tipo de cultivo es obligatorio")]
        public string IdTipoCultivo { get; set; }

        public string? UsuarioId { get; set; }

        // Navigation
        public PlantaMadre? PlantaMadre { get; set; }
        public LoteCultivo? LotePadre { get; set; }
        public MedioCultivo? MedioCultivo { get; set; }
        public Proyecto? Proyecto { get; set; }
        public UbicacionFisica? UbicacionFisica { get; set; }
        public FaseCultivo? FaseCultivo { get; set; }
        public TipoCultivo? TipoCultivo { get; set; }
        public Usuario? Usuario { get; set; }

        // Navigation: Un lote tiene sublotes hijos
        public List<LoteCultivo>? SubLotes { get; set; }
        public List<MonitoreoFitosanitario>? Monitoreos { get; set; }
        public List<Documento>? Documentos { get; set; }
        public List<Muestra>? Muestras { get; set; }
    }
}


