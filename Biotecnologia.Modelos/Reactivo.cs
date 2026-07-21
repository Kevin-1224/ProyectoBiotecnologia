using System;
using System.ComponentModel.DataAnnotations;

namespace Zoologico.Modelos
{
    public class Reactivo
    {
        [Key]
        [Required(ErrorMessage = "El ID es obligatorio")]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public decimal StockActual { get; set; }

        [Required(ErrorMessage = "La unidad de medida es obligatoria")]
        [StringLength(20)]
        public string UnidadMedida { get; set; } = string.Empty;

        [Required]
        public decimal StockMinimo { get; set; }

        [Required]
        public DateTime FechaCaducidad { get; set; }

        [Required(ErrorMessage = "El proveedor/comprador es obligatorio")]
        [StringLength(150)]
        public string ProveedorComprador { get; set; } = string.Empty;
    }
}


