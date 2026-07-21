using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class MedioCultivo
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Las siglas son obligatorias")]
        [StringLength(10)]
        public string Siglas { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripciÃ³n es obligatoria")]
        [StringLength(100)]
        public string Descripcion { get; set; } = string.Empty;

        // Navigation
        public List<LoteCultivo>? LotesCultivo { get; set; }
    }
}


