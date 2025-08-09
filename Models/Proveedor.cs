using System.ComponentModel.DataAnnotations;

namespace BodegaMVC.Models
{
    public class Proveedor
    {
        [Key]
        public int Codigo { get; set; }

        [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
        [StringLength(150)]
        public string NombreEmpresa { get; set; }

        [StringLength(100)]
        public string EmpleadoContacto { get; set; }

        [StringLength(250)]
        public string Direccion { get; set; }

        [Phone]
        public string Telefono { get; set; }

        [EmailAddress]
        public string Correo { get; set; }

        public ICollection<Producto>? Productos { get; set; }
    }
}
