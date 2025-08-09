using System.ComponentModel.DataAnnotations;

namespace BodegaMVC.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; }

        public ICollection<Producto>? Productos { get; set; }
    }
}
