using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Genero : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "La familia es obligatoria")]
        public string FamiliaId { get; set; }

        [Required(ErrorMessage = "El nombre del gÃ©nero es obligatorio")]
        [StringLength(100)]
        public string NombreGenero { get; set; } = string.Empty;

        public bool BorradoLogico { get; set; } = false;

        public Familia? Familia { get; set; }
        public List<Especie>? Especies { get; set; }
    }
}


