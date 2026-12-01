using CapaPresentacion.Seguridad;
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
        private const string MensajeSinPermiso = "No tienes permisos para registrar clientes.";

        private readonly ClienteAppService _clienteAppService;

        public CreateModel(ClienteAppService clienteAppService)
        {
            _clienteAppService = clienteAppService;
        }

        [BindProperty]
        public ClienteCrearDTO Cliente { get; set; } = new ClienteCrearDTO();

        public IActionResult OnGet()
        {
            var acceso = ControlAcceso.ExigirAnalista(this, MensajeSinPermiso);
            if (acceso != null)
                return acceso;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var acceso = ControlAcceso.ExigirAnalista(this, MensajeSinPermiso);
            if (acceso != null)
                return acceso;

            if (!ModelState.IsValid)
                return Page();

            var resultado = await _clienteAppService.RegistrarClienteAsync(Cliente);

            if (resultado.Exito)
            {
                TempData[ClavesTempData.Exito] = resultado.Mensaje;
                return RedirectToPage(Rutas.ListadoClientes);
            }

            TempData[ClavesTempData.Error] = resultado.Mensaje;
            return Page();
        }
    }
}
