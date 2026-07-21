using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Especie : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El gÃ©nero es obligatorio")]
        public string GeneroId { get; set; }

        [Required(ErrorMessage = "El nombre cientÃ­fico es obligatorio")]
        [StringLength(100)]
        public string NombreCientifico { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre comÃºn es obligatorio")]
        [StringLength(100)]
        public string NombreComun { get; set; } = string.Empty;

        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        public bool BorradoLogico { get; set; } = false;

        public Genero? Genero { get; set; }
        
        // Navigation para la Planta Madre (integraciÃ³n con lo nuevo)
        public List<PlantaMadre>? PlantasMadres { get; set; }
    }
}


