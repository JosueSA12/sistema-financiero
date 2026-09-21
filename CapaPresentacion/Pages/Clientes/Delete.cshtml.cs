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
            Cliente = await _clienteAppService.GetClienteByIdAsync(id);
            if (Cliente == null)
                return RedirectToPage("/Cliente/Index");

            Id = id;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 2; // Simulación
            var resultado = await _clienteAppService.DesactivarClienteAsync(Id, usuarioId);
            if (resultado.Exito)
                TempData["Success"] = resultado.Mensaje;
            else
                TempData["Error"] = resultado.Mensaje;

            return RedirectToPage("/Cliente/Index");
        }
    }
}
