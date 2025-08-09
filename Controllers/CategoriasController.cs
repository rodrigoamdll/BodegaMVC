using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BodegaMVC.Models;

namespace BodegaMVC.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly BodegaDbContext _context;

        public CategoriasController(BodegaDbContext context)
        {
            _context = context;
        }

        // GET: Categorias
        public async Task<IActionResult> Index()
        {
            var categorias = await _context.Categorias.ToListAsync();
            return View(categorias);
        }
    }
}
