using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace BodegaMVC.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new BodegaDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<BodegaDbContext>>());

            // Evitar insertar datos si ya existen
            if (context.Categorias.Any() && context.Proveedores.Any() && context.Productos.Any())
            {
                return; // Datos ya existen
            }

            var categorias = new Categoria[]
            {
                new Categoria { Nombre = "Bebidas" },
                new Categoria { Nombre = "Lácteos" },
                new Categoria { Nombre = "Abarrotes" },
                new Categoria { Nombre = "Limpieza" },
                new Categoria { Nombre = "Enlatados" },
                new Categoria { Nombre = "Carnes" },
                new Categoria { Nombre = "Frutas" },
                new Categoria { Nombre = "Verduras" },
                new Categoria { Nombre = "Snacks" },
                new Categoria { Nombre = "Panadería" }
            };

            context.Categorias.AddRange(categorias);
            context.SaveChanges();

            var proveedores = new Proveedor[]
            {
                new Proveedor { NombreEmpresa = "Distribuidora Central", EmpleadoContacto = "Juan Pérez", Direccion = "Av. Siempre Viva 123", Telefono = "555-1234", Correo = "contacto@distribuidoracentral.com" },
                new Proveedor { NombreEmpresa = "Lácteos del Valle", EmpleadoContacto = "Ana López", Direccion = "Calle Las Flores 456", Telefono = "555-5678", Correo = "ventas@lacteosdelvalle.com" },
                new Proveedor { NombreEmpresa = "Supermercados La Plaza", EmpleadoContacto = "Carlos Méndez", Direccion = "Boulevard Principal 789", Telefono = "555-9012", Correo = "compras@laplaza.com" },
                new Proveedor { NombreEmpresa = "Limpieza Total S.A.", EmpleadoContacto = "María Torres", Direccion = "Calle Limpia 101", Telefono = "555-3456", Correo = "info@limpiezatotal.com" },
                new Proveedor { NombreEmpresa = "Enlatados El Buen Sabor", EmpleadoContacto = "Pedro Gómez", Direccion = "Zona Industrial 202", Telefono = "555-7890", Correo = "ventas@elbuen sabor.com" },
                new Proveedor { NombreEmpresa = "Carnes Selectas", EmpleadoContacto = "Luisa Martínez", Direccion = "Av. Carnicería 303", Telefono = "555-2345", Correo = "contacto@carnesselectas.com" },
                new Proveedor { NombreEmpresa = "Frutas Frescas", EmpleadoContacto = "Jorge Ramírez", Direccion = "Mercado Central", Telefono = "555-6789", Correo = "info@frutasfrescas.com" },
                new Proveedor { NombreEmpresa = "Verduras del Campo", EmpleadoContacto = "Sofía Hernández", Direccion = "Ruta Verde 404", Telefono = "555-0123", Correo = "ventas@verdurascampo.com" },
                new Proveedor { NombreEmpresa = "Snacks y Más", EmpleadoContacto = "Ricardo Flores", Direccion = "Av. Snack 505", Telefono = "555-4567", Correo = "contacto@snacksy más.com" },
                new Proveedor { NombreEmpresa = "Panadería Dulce Hogar", EmpleadoContacto = "Laura Sánchez", Direccion = "Calle Pan 606", Telefono = "555-8910", Correo = "ventas@dulcehogar.com" }
            };

            context.Proveedores.AddRange(proveedores);
            context.SaveChanges();

            // Ahora agregamos productos, asignando categoría y proveedor buscando los IDs ya guardados
            var productos = new Producto[]
            {
                new Producto { Nombre = "Coca Cola 1L", Descripcion = "Bebida gaseosa refrescante", CategoriaId = categorias.Single(c => c.Nombre == "Bebidas").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Distribuidora Central").Codigo, Precio = 12.50m, Existencia = 100 },
                new Producto { Nombre = "Leche Entera 1L", Descripcion = "Leche fresca entera", CategoriaId = categorias.Single(c => c.Nombre == "Lácteos").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Lácteos del Valle").Codigo, Precio = 18.00m, Existencia = 80 },
                new Producto { Nombre = "Arroz 1Kg", Descripcion = "Arroz blanco de calidad", CategoriaId = categorias.Single(c => c.Nombre == "Abarrotes").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Supermercados La Plaza").Codigo, Precio = 10.00m, Existencia = 200 },
                new Producto { Nombre = "Detergente Líquido 1L", Descripcion = "Detergente para ropa", CategoriaId = categorias.Single(c => c.Nombre == "Limpieza").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Limpieza Total S.A.").Codigo, Precio = 25.00m, Existencia = 60 },
                new Producto { Nombre = "Atún enlatado 200g", Descripcion = "Atún enlatado al natural", CategoriaId = categorias.Single(c => c.Nombre == "Enlatados").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Enlatados El Buen Sabor").Codigo, Precio = 15.00m, Existencia = 150 },
                new Producto { Nombre = "Carne de Res 1Kg", Descripcion = "Carne fresca de res", CategoriaId = categorias.Single(c => c.Nombre == "Carnes").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Carnes Selectas").Codigo, Precio = 100.00m, Existencia = 40 },
                new Producto { Nombre = "Manzana Roja 1Kg", Descripcion = "Manzana fresca y crujiente", CategoriaId = categorias.Single(c => c.Nombre == "Frutas").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Frutas Frescas").Codigo, Precio = 22.00m, Existencia = 70 },
                new Producto { Nombre = "Zanahoria 1Kg", Descripcion = "Zanahorias frescas", CategoriaId = categorias.Single(c => c.Nombre == "Verduras").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Verduras del Campo").Codigo, Precio = 12.00m, Existencia = 90 },
                new Producto { Nombre = "Papas Fritas 150g", Descripcion = "Snacks sabor queso", CategoriaId = categorias.Single(c => c.Nombre == "Snacks").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Snacks y Más").Codigo, Precio = 8.50m, Existencia = 120 },
                new Producto { Nombre = "Pan Francés", Descripcion = "Pan fresco diario", CategoriaId = categorias.Single(c => c.Nombre == "Panadería").Id, ProveedorId = proveedores.Single(p => p.NombreEmpresa == "Panadería Dulce Hogar").Codigo, Precio = 5.00m, Existencia = 100 }
            };

            context.Productos.AddRange(productos);
            context.SaveChanges();
        }
    }
}
