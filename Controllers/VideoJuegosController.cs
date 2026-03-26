using Appweb2.Models;
using Appweb2.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace appWeb2.Controllers
{
    public class VideoJuegosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public VideoJuegosController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ─── LISTA ADMIN ──────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var juegos = await _context.VideoJuegos
                .OrderByDescending(j => j.FechaAgregado)
                .ToListAsync();
            return View(juegos);
        }

        // ─── CREAR ────────────────────────────────────────────────────────
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VideoJuegos juego, IFormFile? imagenFile)
        {
            if (!ModelState.IsValid)
                return View(juego);

            if (imagenFile != null && imagenFile.Length > 0)
            {
                var carpeta = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(carpeta);
                var nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(imagenFile.FileName);
                var rutaCompleta  = Path.Combine(carpeta, nombreArchivo);
                using var stream  = new FileStream(rutaCompleta, FileMode.Create);
                await imagenFile.CopyToAsync(stream);
                juego.ImagenUrl = "/images/" + nombreArchivo;
            }

            juego.FechaAgregado = DateTime.Now;

            _context.VideoJuegos.Add(juego);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ─── EDITAR ───────────────────────────────────────────────────────
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var juego = await _context.VideoJuegos.FindAsync(id);
            if (juego == null) return NotFound();
            return View(juego);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VideoJuegos juego, IFormFile? imagenFile)
        {
            if (id != juego.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (imagenFile != null && imagenFile.Length > 0)
                {
                    if (!string.IsNullOrEmpty(juego.ImagenUrl))
                    {
                        var rutaAnterior = Path.Combine(_env.WebRootPath, juego.ImagenUrl.TrimStart('/'));
                        if (System.IO.File.Exists(rutaAnterior))
                            System.IO.File.Delete(rutaAnterior);
                    }
                    var carpeta = Path.Combine(_env.WebRootPath, "images");
                    Directory.CreateDirectory(carpeta);
                    var nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(imagenFile.FileName);
                    var rutaCompleta  = Path.Combine(carpeta, nombreArchivo);
                    using var stream  = new FileStream(rutaCompleta, FileMode.Create);
                    await imagenFile.CopyToAsync(stream);
                    juego.ImagenUrl = "/images/" + nombreArchivo;
                }

                try
                {
                    _context.Update(juego);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.VideoJuegos.Any(e => e.Id == juego.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(juego);
        }

        // ─── ELIMINAR ─────────────────────────────────────────────────────
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var juego = await _context.VideoJuegos.FirstOrDefaultAsync(m => m.Id == id);
            if (juego == null) return NotFound();
            return View(juego);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var juego = await _context.VideoJuegos.FindAsync(id);
            if (juego != null)
            {
                if (!string.IsNullOrEmpty(juego.ImagenUrl))
                {
                    var ruta = Path.Combine(_env.WebRootPath, juego.ImagenUrl.TrimStart('/'));
                    if (System.IO.File.Exists(ruta))
                        System.IO.File.Delete(ruta);
                }
                _context.VideoJuegos.Remove(juego);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ─── DETALLES ─────────────────────────────────────────────────────
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var juego = await _context.VideoJuegos.FirstOrDefaultAsync(m => m.Id == id);
            if (juego == null) return NotFound();
            return View(juego);
        }
    }
}
