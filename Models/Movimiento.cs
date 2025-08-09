using System.ComponentModel.DataAnnotations;

namespace BodegaMVC.Models
{
    public class Movimiento
    {
        public int Id { get; set; }

        [Required]
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        [StringLength(10)]
        public string Tipo { get; set; } // "Entrada" o "Salida"
    }
}
