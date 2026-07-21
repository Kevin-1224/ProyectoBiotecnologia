using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Familia : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El orden es obligatorio")]
        public string OrdenId { get; set; }

        [Required(ErrorMessage = "El nombre de la familia es obligatorio")]
        [StringLength(100)]
        public string NombreFamilia { get; set; } = string.Empty;

        public bool BorradoLogico { get; set; } = false;

        public Orden? Orden { get; set; }
        public List<Genero>? Generos { get; set; }
    }
}


