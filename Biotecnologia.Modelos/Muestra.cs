using System;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Muestra
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required]
        public string LoteCultivoId { get; set; }

        [Required]
        [StringLength(50)]
        public string CodigoMuestra { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string EstadoBiologico { get; set; } = "IntroducciÃ³n";

        [Required]
        [StringLength(50)]
        public string EstadoSalud { get; set; } = "Sano";

        public string UrlFotografia { get; set; } = string.Empty;
        
        public string Observaciones { get; set; } = string.Empty;

        public DateTime UltimaModificacion { get; set; } = DateTime.UtcNow;

        // Sustrato / Medio de cultivo
        [StringLength(50)]
        public string TipoSustrato { get; set; } = "Gel Agar";

        public DateTime? UltimoCambioSustrato { get; set; }

        // Propiedad calculada (no mapeada a BD)
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public int DiasDesdeUltimoCambioSustrato =>
            UltimoCambioSustrato.HasValue
                ? (int)(DateTime.UtcNow - UltimoCambioSustrato.Value).TotalDays
                : 9999;

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string EstadoSustrato =>
            DiasDesdeUltimoCambioSustrato >= 14 ? "Vencido" :
            DiasDesdeUltimoCambioSustrato >= 7  ? "Proximo" : "OK";

        // NavegaciÃ³n
        public LoteCultivo? LoteCultivo { get; set; }
    }
}


