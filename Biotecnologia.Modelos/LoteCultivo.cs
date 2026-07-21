using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class LoteCultivo
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "La planta madre es obligatoria")]
        public string IdPlantaMadre { get; set; }

        public string? IdLotePadre { get; set; }

        [Required(ErrorMessage = "El cÃ³digo de trazabilidad es obligatorio")]
        [StringLength(50)]
        public string CodigoTrazabilidad { get; set; } = string.Empty;

        [Required]
        public int NumeroRepique { get; set; }

        public int CantidadMuestrasInicial { get; set; } = 1;

        [Required]
        public DateTime FechaSiembra { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "El medio de cultivo es obligatorio")]
        public string IdMedioCultivo { get; set; }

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


