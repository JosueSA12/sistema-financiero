using Microsoft.AspNetCore.Mvc.RazorPages;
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
    }
}
