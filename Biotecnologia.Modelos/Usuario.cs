using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Usuario : ISoftDelete
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los nombres son obligatorios")]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        public string Apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de email invÃ¡lido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseÃ±a es obligatoria")]
        public string ContrasenaHash { get; set; } = string.Empty; // Store hashed

        public int IntentosFallidos { get; set; } = 0;

        public bool? CuentaBloqueada { get; set; } = false;

        [Required(ErrorMessage = "El rol es obligatorio")]
        public string IdRol { get; set; }

        [Required(ErrorMessage = "El tipo de identificaciÃ³n es obligatorio")]
        public string IdTipoIdentificacion { get; set; }

        [Required(ErrorMessage = "El nÃºmero de identificaciÃ³n es obligatorio")]
        public string NumeroIdentificacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El gÃ©nero es obligatorio")]
        public string IdGenero { get; set; }

        public bool BorradoLogico { get; set; } = false;

        // Navigation
        public Rol? Rol { get; set; }
        public TipoIdentificacion? TipoIdentificacion { get; set; }
        public GeneroUsuario? Genero { get; set; }

        // Navigation: Colecciones
        public List<ProyectoUsuario>? ProyectosUsuarios { get; set; }
        public List<MonitoreoFitosanitario>? Monitoreos { get; set; }
        public List<Documento>? Documentos { get; set; }
        public List<ReservaEquipo>? Reservas { get; set; }
        public List<TareaOperativa>? TareasOperativas { get; set; }
    }
}


