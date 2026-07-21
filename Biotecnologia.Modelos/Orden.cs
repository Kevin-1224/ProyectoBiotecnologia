using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Orden : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "La clase es obligatoria")]
        public string ClaseId { get; set; }

        [Required(ErrorMessage = "El nombre del orden es obligatorio")]
        [StringLength(100)]
        public string NombreOrden { get; set; } = string.Empty;

        public bool BorradoLogico { get; set; } = false;

        public Clase? Clase { get; set; }
        public List<Familia>? Familias { get; set; }
    }
}


