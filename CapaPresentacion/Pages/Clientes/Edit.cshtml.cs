using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using CapaAplicacion.Services;
using CapaAplicacion.DTOs;

namespace CapaPresentacion.Pages.Clientes
{
    public class EditModel : PageModel
    {
        private readonly ClienteAppService _clienteAppService;

        public EditModel(ClienteAppService clienteAppService)
        {
            _clienteAppService = clienteAppService;
        }

        [BindProperty]
        public ClienteCrearDTO Cliente { get; set; } = new ClienteCrearDTO();

        [BindProperty(SupportsGet = true)]
        public int ClienteId { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var dto = await _clienteAppService.GetClienteByIdAsync(id);
            if (dto == null)
                return RedirectToPage("/Clientes/Index");

            // Mapear a ClienteCrearDTO
            Cliente = new ClienteCrearDTO
            {
                ClienteTipoDocumento = dto.ClienteTipoDocumento,
                ClienteNumeroDocumento = dto.ClienteNumeroDocumento,
                ClienteNombres = dto.ClienteNombres,
                ClienteApellidos = dto.ClienteApellidos,
                ClienteFechaNacimiento = dto.ClienteFechaNacimiento,
                ClienteEstadoCivil = dto.ClienteEstadoCivil,
                ClienteDireccion = dto.ClienteDireccion,
                ClienteTelefono = dto.ClienteTelefono,
                ClienteCorreo = dto.ClienteCorreo,
                ClienteCondicionLaboral = dto.ClienteCondicionLaboral,
                ClienteNivelIngresos = dto.ClienteNivelIngresos,
                ClienteDatosConyuge = dto.ClienteDatosConyuge,
                ClienteReferencias = dto.ClienteReferencias,
                ClienteObservaciones = dto.ClienteObservaciones
            };

            ClienteId = id;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 2; // Simulación

            if (!ModelState.IsValid)
                return Page();

            var resultado = await _clienteAppService.ModificarClienteAsync(Cliente, ClienteId, usuarioId);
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
