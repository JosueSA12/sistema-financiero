using CapaDominio.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using CapaAplicacion.Services;
using CapaAplicacion.DTOs;

namespace CapaPresentacion.Pages.Clientes
{
    public class DeleteModel : PageModel
    {
        private readonly ClienteAppService _clienteAppService;

        public DeleteModel(ClienteAppService clienteAppService)
        {
            _clienteAppService = clienteAppService;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public ClienteDTO? Cliente { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");

            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (!Usuario.PuedeGestionarClientes(usuarioRol))
            {
                TempData["Error"] = "No tienes permisos para desactivar clientes.";
                return RedirectToPage("/Clientes/Index");
            }

            Cliente = await _clienteAppService.GetClienteByIdAsync(id);

            if (Cliente == null)
            {
                TempData["Error"] = "Cliente no encontrado.";
                return RedirectToPage("/Clientes/Index");
            }

            Id = id;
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
                TempData["Error"] = "No tienes permisos para desactivar clientes.";
                return RedirectToPage("/Clientes/Index");
            }

            var resultado = await _clienteAppService.DesactivarClienteAsync(
                Id, usuarioId.Value);

            if (resultado.Exito)
                TempData["Success"] = resultado.Mensaje;
            else
                TempData["Error"] = resultado.Mensaje;

            return RedirectToPage("/Clientes/Index");
        }
    }
}
