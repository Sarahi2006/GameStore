using Appweb2.Data;
using Appweb2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Appweb2.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // ─── PÁGINA PRINCIPAL ─────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var juegos = await _context.VideoJuegos
                .OrderByDescending(j => j.FechaAgregado)
                .Take(12)
                .ToListAsync();

            return View(juegos);
        }

        // ─── CATEGORÍAS ───────────────────────────────────────────────────
        public async Task<IActionResult> Categorias(string? categoria)
        {
            var categorias = await _context.VideoJuegos
                .Select(j => j.categoria)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.Categorias = categorias;
            ViewBag.CategoriaActiva = categoria;

            List<VideoJuegos> juegos = new();
            if (!string.IsNullOrEmpty(categoria))
            {
                juegos = await _context.VideoJuegos
                    .Where(j => j.categoria == categoria)
                    .OrderByDescending(j => j.FechaAgregado)
                    .ToListAsync();
            }

            return View(juegos);
        }

        // ─── NUEVOS JUEGOS (últimos 15) ────────────────────────────────────
        public async Task<IActionResult> NuevosJuegos()
        {
            var juegos = await _context.VideoJuegos
                .OrderByDescending(j => j.FechaAgregado)
                .Take(15)
                .ToListAsync();

            return View(juegos);
        }

        // ─── PROMOCIONES ──────────────────────────────────────────────────
        public async Task<IActionResult> Promociones()
        {
            var juegos = await _context.VideoJuegos
                .Where(j => j.EsPromocion)
                .OrderByDescending(j => j.FechaAgregado)
                .ToListAsync();

            return View(juegos);
        }

        public IActionResult Privacy() => View();
        public IActionResult Contact() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
