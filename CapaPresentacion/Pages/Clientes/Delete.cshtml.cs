using CapaPresentacion.Seguridad;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using CapaAplicacion.Services;
using CapaAplicacion.DTOs;

namespace CapaPresentacion.Pages.Clientes
{
    public class DeleteModel : PageModel
    {
        private const string MensajeSinPermiso = "No tienes permisos para desactivar clientes.";

        private readonly ClienteAppService _clienteAppService;

        public DeleteModel(ClienteAppService clienteAppService)
        {
            _clienteAppService = clienteAppService;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public ClienteDto? Cliente { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var acceso = ControlAcceso.ExigirAnalista(this, MensajeSinPermiso);
            if (acceso != null)
                return acceso;

            Cliente = await _clienteAppService.GetClienteByIdAsync(id);

            if (Cliente == null)
            {
                TempData[ClavesTempData.Error] = "Cliente no encontrado.";
                return RedirectToPage(Rutas.ListadoClientes);
            }

            Id = id;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var acceso = ControlAcceso.ExigirAnalista(this, MensajeSinPermiso);
            if (acceso != null)
                return acceso;

            var resultado = await _clienteAppService.DesactivarClienteAsync(
                Id, HttpContext.Session.ObtenerUsuarioId()!.Value);

            if (resultado.Exito)
                TempData[ClavesTempData.Exito] = resultado.Mensaje;
            else
                TempData[ClavesTempData.Error] = resultado.Mensaje;

            return RedirectToPage(Rutas.ListadoClientes);
        }
    }
}
