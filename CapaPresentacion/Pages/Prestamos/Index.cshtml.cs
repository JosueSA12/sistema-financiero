using CapaDominio.Entidades;
using CapaAplicacion.DTOs;
using CapaAplicacion.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CapaPresentacion.Pages.Prestamos;

public class IndexModel : PageModel
{
    private readonly ClienteAppService _clienteAppService;
    private readonly PrestamoAppService _prestamoAppService;

    public IndexModel(ClienteAppService clienteAppService, PrestamoAppService prestamoAppService)
    {
        _clienteAppService = clienteAppService;
        _prestamoAppService = prestamoAppService;
    }

    [BindProperty(SupportsGet = true)]
    public string ClienteDni { get; set; } = string.Empty;

    public ClienteDTO? Cliente { get; set; }
    public IEnumerable<PrestamoDTO> Prestamos { get; set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        var usuarioRol = HttpContext.Session.GetString("UsuarioRol");

        if (usuarioId == null)
            return RedirectToAction("Login", "Auth");

        if (!Usuario.PuedeGestionarClientes(usuarioRol))
        {
            TempData["Error"] = "No tienes permisos para acceder a la gestión de préstamos.";
            return RedirectToPage("/Clientes/Index");
        }

        if (string.IsNullOrWhiteSpace(ClienteDni))
        {
            Prestamos = await _prestamoAppService.BuscarAsync(null, null);
            return Page();
        }

        await CargarPorDniAsync(ClienteDni);
        return Page();
    }

    public async Task<IActionResult> OnGetBuscarClienteAsync(string dni)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        var usuarioRol = HttpContext.Session.GetString("UsuarioRol");

        if (usuarioId == null)
            return new UnauthorizedObjectResult(new
            {
                encontrado = false,
                mensaje = "Debes iniciar sesión."
            });

        if (!Usuario.PuedeGestionarClientes(usuarioRol))
            return StatusCode(403, new { encontrado = false, mensaje = "No tienes permisos." });

        var cliente = await _clienteAppService.GetClienteByDocumentoAsync(dni.Trim());

        if (cliente == null)
            return new JsonResult(new { encontrado = false, mensaje = "No existe un cliente con ese DNI." });

        var prestamos = cliente.ClienteEstaActivo
            ? await _prestamoAppService.ObtenerPorClienteAsync(cliente.ClienteId)
            : [];

        return new JsonResult(new
        {
            encontrado = true,
            activo = cliente.ClienteEstaActivo,
            mensaje = cliente.ClienteEstaActivo ? string.Empty : "El cliente se encuentra inactivo.",
            cliente = new
            {
                nombres = cliente.ClienteNombres,
                apellidos = cliente.ClienteApellidos,
                dni = cliente.ClienteNumeroDocumento,
                correo = cliente.ClienteCorreo,
                telefono = cliente.ClienteTelefono
            },
            prestamos
        });
    }

    private async Task CargarPorDniAsync(string dni)
    {
        if (string.IsNullOrWhiteSpace(dni))
            return;

        Cliente = await _clienteAppService.GetClienteByDocumentoAsync(dni.Trim());
        if (Cliente?.ClienteEstaActivo == true)
            Prestamos = await _prestamoAppService.ObtenerPorClienteAsync(Cliente.ClienteId);
    }
}
