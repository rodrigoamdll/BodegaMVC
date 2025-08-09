using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BodegaMVC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace BodegaMVC.Controllers
{
    public class MovimientosController : Controller
    {
        private readonly BodegaDbContext _context;

        public MovimientosController(BodegaDbContext context)
        {
            _context = context;
        }

        // GET: Movimientos
        public async Task<IActionResult> Index()
        {
            var movimientos = _context.Movimientos
                .Include(m => m.Producto)
                .OrderByDescending(m => m.Fecha);

            return View(await movimientos.ToListAsync());
        }

        // GET: Movimientos/Create
        public IActionResult Create()
        {
            ViewData["ProductoId"] = new SelectList(_context.Productos.OrderBy(p => p.Nombre), "Id", "Nombre");
            return View();
        }

        // POST: Movimientos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductoId,Fecha,Cantidad,Tipo")] Movimiento movimiento)
        {
            if (movimiento.Cantidad <= 0)
            {
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a cero.");
            }

            var producto = await _context.Productos.FindAsync(movimiento.ProductoId);
            if (producto == null)
            {
                return NotFound();
            }

            if (movimiento.Tipo != "Entrada" && movimiento.Tipo != "Salida")
            {
                ModelState.AddModelError("Tipo", "El tipo debe ser 'Entrada' o 'Salida'.");
            }

            if (movimiento.Tipo == "Salida" && movimiento.Cantidad > producto.Existencia)
            {
                ModelState.AddModelError("Cantidad", $"No hay existencia suficiente para esta salida. Existencia actual: {producto.Existencia}.");
            }

            if (ModelState.IsValid)
            {
                if (movimiento.Tipo == "Entrada")
                {
                    producto.Existencia += movimiento.Cantidad;
                }
                else 
                {
                    producto.Existencia -= movimiento.Cantidad;
                }

                _context.Movimientos.Add(movimiento);
                _context.Productos.Update(producto);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["ProductoId"] = new SelectList(_context.Productos.OrderBy(p => p.Nombre), "Id", "Nombre", movimiento.ProductoId);
            return View(movimiento);
        }

    }
}
