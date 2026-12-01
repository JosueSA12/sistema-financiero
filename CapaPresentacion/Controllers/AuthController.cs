
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CapaAplicacion.Services;

namespace CapaPresentacion.Controllers
{
    public class AuthController : Controller
    {
        private readonly UsuarioAppService _usuarioAppService;

        public AuthController(UsuarioAppService usuarioAppService)
        {
            _usuarioAppService = usuarioAppService;
        }

        // Mostrar pantalla de inicio de sesión
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Validar credenciales contra la tabla Usuarios (V2 - CP12)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string usuario, string password)
        {
            var sesion = await _usuarioAppService.IniciarSesionAsync(usuario, password);

            if (sesion == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos, o el usuario está inactivo.";
                return View();
            }

            HttpContext.Session.SetInt32("UsuarioId", sesion.UsuarioId);
            HttpContext.Session.SetString("UsuarioRol", sesion.UsuarioRol);
            HttpContext.Session.SetString("Usuario", sesion.UsuarioNombre);

            return Redirect("/Clientes/Index");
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
