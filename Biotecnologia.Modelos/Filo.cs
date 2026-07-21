using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Filo : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El reino es obligatorio")]
        public string ReinoId { get; set; }

        [Required(ErrorMessage = "El nombre del filo es obligatorio")]
        [StringLength(100)]
        public string NombreFilo { get; set; } = string.Empty;

        public bool BorradoLogico { get; set; } = false;

        public Reino? Reino { get; set; }
        public List<Clase>? Clases { get; set; }
    }
}


