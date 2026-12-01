using CapaAplicacion.DTOs;
using CapaAplicacion.Services;
using CapaAplicacion.Validators;
using CapaDominio.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CapaPresentacion.Pages.Prestamos;

public class CreateModel : PageModel
{
    private readonly ClienteAppService _clienteAppService;
    private readonly PrestamoAppService _prestamoAppService;
    private readonly UsuarioAppService _usuarioAppService;
    private readonly PrestamoCrearValidator _validator;

    public CreateModel(
        ClienteAppService clienteAppService,
        PrestamoAppService prestamoAppService,
        UsuarioAppService usuarioAppService,
        PrestamoCrearValidator validator)
    {
        _clienteAppService = clienteAppService;
        _prestamoAppService = prestamoAppService;
        _usuarioAppService = usuarioAppService;
        _validator = validator;
    }

    [BindProperty]
    public PrestamoCrearDto Prestamo { get; set; } = new();

    [BindProperty]
    public string ClienteDni { get; set; } = string.Empty;

    public IEnumerable<TipoPrestamo> TiposPrestamo => Enum.GetValues<TipoPrestamo>();
    public IEnumerable<ModalidadPago> ModalidadesPago => [ModalidadPago.Mensual];
    public IEnumerable<Moneda> Monedas => Enum.GetValues<Moneda>();

    public async Task OnGetAsync(int? clienteId)
    {
        Prestamo.PrestamoFechaDesembolso = DateTime.Today;

        if (clienteId.HasValue && clienteId.Value > 0)
        {
            var cliente = await _clienteAppService.GetClienteByIdAsync(clienteId.Value);
            if (cliente?.ClienteEstaActivo == true)
            {
                Prestamo.PrestamoClienteId = cliente.ClienteId;
                ClienteDni = cliente.ClienteNumeroDocumento;
            }
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Prestamo.PrestamoClienteId <= 0 && !string.IsNullOrWhiteSpace(ClienteDni))
        {
            var cliente = await _clienteAppService.GetClienteByDocumentoAsync(ClienteDni.Trim());
            if (cliente == null)
            {
                ModelState.AddModelError(string.Empty, "No existe un cliente con el DNI ingresado.");
            }
            else if (!cliente.ClienteEstaActivo)
            {
                ModelState.AddModelError(string.Empty, "El cliente se encuentra inactivo.");
            }
            else
            {
                Prestamo.PrestamoClienteId = cliente.ClienteId;
            }
        }

        var validacion = await _validator.ValidateAsync(Prestamo);
        foreach (var error in validacion.Errors)
            ModelState.AddModelError(string.Empty, error.ErrorMessage);

        if (!ModelState.IsValid)
            return Page();

        var usuarioId = await _usuarioAppService.ObtenerAnalistaActivoAsync();
        if (!usuarioId.HasValue)
        {
            ModelState.AddModelError(string.Empty, "No existe un usuario Analista activo en la base de datos.");
            return Page();
        }

        var resultado = await _prestamoAppService.RegistrarAsync(Prestamo, usuarioId.Value);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return Page();
        }

        TempData["Success"] = resultado.Mensaje;
        return RedirectToPage("/Prestamos/Details", new { id = resultado.PrestamoId });
    }

    public async Task<IActionResult> OnGetBuscarClienteAsync(string dni)
    {
        if (string.IsNullOrWhiteSpace(dni))
            return new JsonResult(new { encontrado = false, mensaje = "Ingrese el DNI del cliente." });

        var cliente = await _clienteAppService.GetClienteByDocumentoAsync(dni.Trim());
        if (cliente == null)
            return new JsonResult(new { encontrado = false, mensaje = "No existe un cliente con ese DNI." });

        return new JsonResult(new
        {
            encontrado = true,
            activo = cliente.ClienteEstaActivo,
            mensaje = cliente.ClienteEstaActivo ? string.Empty : "El cliente se encuentra inactivo.",
            cliente = new
            {
                id = cliente.ClienteId,
                dni = cliente.ClienteNumeroDocumento,
                nombres = cliente.ClienteNombres,
                apellidos = cliente.ClienteApellidos,
                correo = cliente.ClienteCorreo,
                telefono = cliente.ClienteTelefono
            }
        });
    }

}
