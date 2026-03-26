
using Appweb2.Data;
using Appweb2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace Appweb2.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // 🔐 LOGIN
        // =========================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Login model)
        {
            if (string.IsNullOrEmpty(model.Correo) || string.IsNullOrEmpty(model.Password))
            {
                ViewBag.Error = "Todos los campos son obligatorios";
                return View();
            }

            var user = _context.Usuarios.FirstOrDefault(u => u.correo == model.Correo);
            if (user == null)
            {
                ViewBag.Error = "Usuario no encontrado";
                return View();
            }

            // 🔐 Generar hash con salt guardado
            var hash = SHA256.Create()
                .ComputeHash(Encoding.UTF8.GetBytes(user.salt + model.Password));

            // ✅ Comparar hashes
            if (hash.SequenceEqual(user.Password))
            {
                HttpContext.Session.SetString("Usuario", user.nombre);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Contraseña incorrecta";
            return View();
        }

        // =========================
        // 📝 REGISTRO
        // =========================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Usuario model, string passwordTexto)
        {
            // Verificar si ya existe
            var existe = _context.Usuarios.Any(u => u.correo == model.correo);
            if (existe)
            {
                ViewBag.Error = "El correo ya está registrado";
                return View(model);
            }

            // 🔐 Generar salt
            var salt = Guid.NewGuid().ToString();

            // 🔐 Generar hash
            var hash = SHA256.Create()
                .ComputeHash(Encoding.UTF8.GetBytes(salt + passwordTexto));

            model.Password = hash;
            model.salt = salt;
            model.FechaRegistro = DateTime.Now;

            _context.Usuarios.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }
        // =========================
        // 🚪 LOGOUT
        // =========================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}