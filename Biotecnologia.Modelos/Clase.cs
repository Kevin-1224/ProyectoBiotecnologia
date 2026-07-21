using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Clase : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El filo es obligatorio")]
        public string FiloId { get; set; }

        [Required(ErrorMessage = "El nombre de la clase es obligatorio")]
        [StringLength(100)]
        public string NombreClase { get; set; } = string.Empty;

        public bool BorradoLogico { get; set; } = false;

        public Filo? Filo { get; set; }
        public List<Orden>? Ordenes { get; set; }
    }
}


