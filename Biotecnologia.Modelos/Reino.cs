using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Reino : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El dominio es obligatorio")]
        public string DominioId { get; set; }

        [Required(ErrorMessage = "El nombre del reino es obligatorio")]
        [StringLength(100)]
        public string NombreReino { get; set; } = string.Empty;

        public bool BorradoLogico { get; set; } = false;

        public Dominio? Dominio { get; set; }
        public List<Filo>? Filos { get; set; }
    }
}


