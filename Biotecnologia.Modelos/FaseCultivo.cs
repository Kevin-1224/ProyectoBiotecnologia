using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class FaseCultivo
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre de la fase es obligatorio")]
        [StringLength(50)]
        public string NombreFase { get; set; } = string.Empty;

        // Navigation
        public List<LoteCultivo>? LotesCultivo { get; set; }
    }
}


