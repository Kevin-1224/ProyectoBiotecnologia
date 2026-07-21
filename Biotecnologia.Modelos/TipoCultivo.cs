using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class TipoCultivo
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del tipo de cultivo es obligatorio")]
        [StringLength(50)]
        public string NombreTipo { get; set; } = string.Empty;

        // Navigation
        public List<LoteCultivo>? LotesCultivo { get; set; }
    }
}


