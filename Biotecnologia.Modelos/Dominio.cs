using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Dominio : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del dominio es obligatorio")]
        [StringLength(100)]
        public string NombreDominio { get; set; } = string.Empty;

        public bool BorradoLogico { get; set; } = false;

        public List<Reino>? Reinos { get; set; }
    }
}


