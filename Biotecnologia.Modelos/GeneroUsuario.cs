using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class GeneroUsuario : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del gÃ©nero es obligatorio")]
        [StringLength(50)]
        public string NombreGenero { get; set; } = string.Empty;

        public bool BorradoLogico { get; set; } = false;

        public List<Usuario>? Usuarios { get; set; }
    }
}


