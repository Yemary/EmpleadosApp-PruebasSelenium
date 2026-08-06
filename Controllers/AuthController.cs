using EmpleadosApp.Data;
using EmpleadosApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace EmpleadosApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Error"] = "Por favor completa todos los campos.";
                return View(model);
            }

            using var sha256 = SHA256.Create();
            var hash = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(model.Password)));

            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.NombreUsuario == model.NombreUsuario && u.PasswordHash == hash);

            if (usuario == null)
            {
                ViewData["Error"] = "Usuario o contraseña incorrectos.";
                return View(model);
            }

            HttpContext.Session.SetString("UsuarioActivo", model.NombreUsuario);
            return RedirectToAction("Index", "Empleados");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}