
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace CapaPresentacion.Controllers
{
    public class AuthController : Controller
    {
        // Mostrar pantalla de inicio de sesión
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Validar credenciales
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string usuario, string password)
        {
            if (usuario == "admin" && password == "admin123")
            {
                HttpContext.Session.SetInt32("UsuarioId", 1);
                HttpContext.Session.SetString("UsuarioRol", "Administrador");
                HttpContext.Session.SetString("Usuario", "admin");

                return Redirect("/Clientes/Index");
            }

            if (usuario == "cliente" && password == "cliente123")
            {
                HttpContext.Session.SetInt32("UsuarioId", 2);
                HttpContext.Session.SetString("UsuarioRol", "Cliente");
                HttpContext.Session.SetString("Usuario", "cliente");

                return Redirect("/Clientes/Index");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos.";
            return View();
        }

        // Cerrar sesión
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Auth");
        }
    }
}
