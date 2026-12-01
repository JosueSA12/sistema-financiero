using CapaPresentacion.Seguridad;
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

        public IEnumerable<ClienteDto> Clientes { get; set; } = new List<ClienteDto>();
        public string? Usuario => HttpContext.Session.GetString(SesionUsuario.ClaveNombre);

        public string? UsuarioRol => HttpContext.Session.ObtenerRol();

        public async Task<IActionResult> OnGetAsync()
        {
            var acceso = ControlAcceso.ExigirSesion(this);
            if (acceso != null)
                return acceso;

            Clientes = await _clienteAppService.GetClientesActivosAsync();

            return Page();
        }


        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            var acceso = ControlAcceso.ExigirAnalista(this, "No tienes permisos para desactivar clientes.");
            if (acceso != null)
                return acceso;

            var resultado = await _clienteAppService.DesactivarClienteAsync(
                id, HttpContext.Session.ObtenerUsuarioId()!.Value);

            if (resultado.Exito)
            {
                TempData[ClavesTempData.Exito] = resultado.Mensaje;
            }
            else
            {
                TempData[ClavesTempData.Error] = resultado.Mensaje;
            }

            return RedirectToPage();
        }
    }
}
