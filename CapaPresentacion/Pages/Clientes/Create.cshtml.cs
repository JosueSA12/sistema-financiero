using CapaDominio.Entidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using CapaAplicacion.Services;
using CapaAplicacion.DTOs;

namespace CapaPresentacion.Pages.Clientes
{
    public class CreateModel : PageModel
    {
        private readonly ClienteAppService _clienteAppService;

        public CreateModel(ClienteAppService clienteAppService)
        {
            _clienteAppService = clienteAppService;
        }

        [BindProperty]
        public ClienteCrearDTO Cliente { get; set; } = new ClienteCrearDTO();

        public IActionResult OnGet()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");

            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (!Usuario.PuedeGestionarClientes(usuarioRol))
            {
                TempData["Error"] = "No tienes permisos para registrar clientes.";
                return RedirectToPage("/Clientes/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");

            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (!Usuario.PuedeGestionarClientes(usuarioRol))
            {
                TempData["Error"] = "No tienes permisos para registrar clientes.";
                return RedirectToPage("/Clientes/Index");
            }

            if (!ModelState.IsValid)
                return Page();

            var resultado = await _clienteAppService.RegistrarClienteAsync(Cliente);

            if (resultado.Exito)
            {
                TempData["Success"] = resultado.Mensaje;
                return RedirectToPage("/Clientes/Index");
            }

            TempData["Error"] = resultado.Mensaje;
            return Page();
        }
    }
}
