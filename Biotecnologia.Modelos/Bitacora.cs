using System;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Bitacora
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        public string Usuario { get; set; } = "Sistema";

        public DateTime FechaHora { get; set; } = DateTime.UtcNow;

        [Required]
        public string Accion { get; set; } = string.Empty; // CreaciÃ³n, ModificaciÃ³n, TransiciÃ³n de Fase, EliminaciÃ³n LÃ³gica

        [Required]
        public string TablaAfectada { get; set; } = string.Empty;

        [Required]
        public string RegistroId { get; set; }

        public string Detalles { get; set; } = string.Empty;

        // RF-11: Explicit state transition tracking
        public string? EstadoAnterior { get; set; }
        public string? EstadoNuevo { get; set; }
    }
}


