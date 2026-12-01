using CapaPresentacion.Seguridad;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using CapaAplicacion.Services;
using CapaAplicacion.DTOs;

namespace CapaPresentacion.Pages.Clientes
{
    public class EditModel : PageModel
    {
        private const string MensajeSinPermiso = "No tienes permisos para modificar clientes.";

        private readonly ClienteAppService _clienteAppService;

        public EditModel(ClienteAppService clienteAppService)
        {
            _clienteAppService = clienteAppService;
        }

        [BindProperty]
        public ClienteCrearDto Cliente { get; set; } = new ClienteCrearDto();

        [BindProperty(SupportsGet = true)]
        public int ClienteId { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var acceso = ControlAcceso.ExigirAnalista(this, MensajeSinPermiso);
            if (acceso != null)
                return acceso;

            var dto = await _clienteAppService.GetClienteByIdAsync(id);

            if (dto == null)
            {
                TempData[ClavesTempData.Error] = "RN-05: El cliente no existe en el sistema";
                return RedirectToPage(Rutas.ListadoClientes);
            }

            Cliente = new ClienteCrearDto
            {
                ClienteTipoDocumento = dto.ClienteTipoDocumento,
                ClienteNumeroDocumento = dto.ClienteNumeroDocumento,
                ClienteNombres = dto.ClienteNombres,
                ClienteApellidos = dto.ClienteApellidos,
                ClienteFechaNacimiento = dto.ClienteFechaNacimiento,
                ClienteEstadoCivil = NormalizarEstadoCivil(dto.ClienteEstadoCivil),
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

        // V2 - CP05: los datos guardados pueden estar en femenino ("Soltera", "Casada"...)
        // y el combo solo tiene "Soltero", "Casado"... Se convierte al valor del combo
        // para que el estado civil no aparezca vacío al editar.
        private static string NormalizarEstadoCivil(string? estadoCivil)
        {
            var valor = (estadoCivil ?? string.Empty).Trim();
            return valor.ToLowerInvariant() switch
            {
                "soltera" or "soltero" or "soltero(a)" => "Soltero",
                "casada" or "casado" or "casado(a)" => "Casado",
                "viuda" or "viudo" or "viudo(a)" => "Viudo",
                "divorciada" or "divorciado" or "divorciado(a)" => "Divorciado",
                "conviviente" => "Conviviente",
                _ => valor
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var acceso = ControlAcceso.ExigirAnalista(this, MensajeSinPermiso);
            if (acceso != null)
                return acceso;

            if (!ModelState.IsValid)
                return Page();

            var resultado = await _clienteAppService.ModificarClienteAsync(
                Cliente, ClienteId, HttpContext.Session.ObtenerUsuarioId()!.Value);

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
