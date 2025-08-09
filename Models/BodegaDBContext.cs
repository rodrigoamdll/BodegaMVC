using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BodegaMVC.Models
{
    public class BodegaDbContext : DbContext
    {
        public BodegaDbContext(DbContextOptions<BodegaDbContext> options) : base(options) { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
    }
}
