using System;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Documento
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tÃ­tulo es obligatorio")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripciÃ³n es obligatoria")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La categorÃ­a es obligatoria")]
        [StringLength(50)]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "La URL del archivo es obligatoria")]
        public string UrlArchivo { get; set; } = string.Empty;

        [Required]
        public DateTime FechaSubida { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string IdUsuario { get; set; }

        public string? IdLoteCultivo { get; set; }

        public string? IdProyecto { get; set; }

        // Navigation
        public Usuario? Usuario { get; set; }
        public LoteCultivo? LoteCultivo { get; set; }
        public Proyecto? Proyecto { get; set; }
    }
}


