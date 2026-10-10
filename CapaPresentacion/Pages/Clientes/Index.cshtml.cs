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

        public async Task OnGetAsync()
        {
            Clientes = await _clienteAppService.GetClientesActivosAsync();
        }

        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 2; // Simulación
            var resultado = await _clienteAppService.DesactivarClienteAsync(id, usuarioId);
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
