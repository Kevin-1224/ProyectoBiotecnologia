using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class ProyectoUsuario
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El proyecto es obligatorio")]
        public string IdProyecto { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string IdUsuario { get; set; }

        [Required(ErrorMessage = "El rol en el proyecto es obligatorio")]
        [StringLength(50)]
        public string RolEnProyecto { get; set; } = string.Empty;

        // Navigation
        public Proyecto? Proyecto { get; set; }
        public Usuario? Usuario { get; set; }
    }
}


