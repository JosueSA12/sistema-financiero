using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using CapaAplicacion.Services;
using CapaAplicacion.DTOs;

namespace CapaPresentacion.Pages.Clientes
{
    public class IndexModel : PageModel
    {
        private readonly ClienteAppService _clienteAppService;

        public IndexModel(ClienteAppService clienteAppService)
        {
            _clienteAppService = clienteAppService;
        }

        public IEnumerable<ClienteDTO> Clientes { get; set; } = new List<ClienteDTO>();
        public string? Usuario => HttpContext.Session.GetString("Usuario");

        public string? UsuarioRol => HttpContext.Session.GetString("UsuarioRol");

        public async Task<IActionResult> OnGetAsync()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            Clientes = await _clienteAppService.GetClientesActivosAsync();

            return Page();
        }


        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");

            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (!CapaDominio.Entidades.Usuario.PuedeGestionarClientes(usuarioRol))
            {
                TempData["Error"] = "No tienes permisos para desactivar clientes.";
                return RedirectToPage();
            }

            var resultado = await _clienteAppService.DesactivarClienteAsync(
                id, usuarioId.Value);

            if (resultado.Exito)
            {
                TempData["Success"] = resultado.Mensaje;
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }

            return RedirectToPage();
        }
    }
}
