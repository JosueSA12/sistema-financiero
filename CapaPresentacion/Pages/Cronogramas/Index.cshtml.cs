using CapaAplicacion.DTOs;
using CapaAplicacion.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CapaPresentacion.Pages.Cronogramas;

public class IndexModel : PageModel
{
    private readonly PrestamoAppService _prestamoAppService;
    private readonly CronogramaAppService _cronogramaAppService;

    public IndexModel(PrestamoAppService prestamoAppService, CronogramaAppService cronogramaAppService)
    {
        _prestamoAppService = prestamoAppService;
        _cronogramaAppService = cronogramaAppService;
    }

    [BindProperty(SupportsGet = true)]
    public string Documento { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public int? CodigoPrestamo { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? PrestamoId { get; set; }

    public IEnumerable<PrestamoDTO> Prestamos { get; private set; } = [];
    public IEnumerable<PrestamoDTO> PrestamosPendientes => Prestamos
        .Where(p => p.PrestamoEstado == CapaDominio.Enums.EstadoPrestamo.Vigente && !p.CronogramaGenerado);
    public IEnumerable<PrestamoDTO> PrestamosGenerados => Prestamos.Where(p => p.CronogramaGenerado);
    public PrestamoDTO? PrestamoSeleccionado { get; private set; }
    public CronogramaDTO? Cronograma { get; private set; }
    public bool EsAccesoDirecto => PrestamoId.HasValue
        && !CodigoPrestamo.HasValue
        && string.IsNullOrWhiteSpace(Documento);

    public async Task OnGetAsync()
    {
        if (EsAccesoDirecto)
        {
            PrestamoSeleccionado = (await _prestamoAppService.BuscarAsync(null, PrestamoId)).FirstOrDefault();
            if (PrestamoSeleccionado != null)
                await CargarCronogramaAsync(PrestamoSeleccionado.PrestamoId);
            return;
        }

        Prestamos = await _prestamoAppService.BuscarAsync(
            string.IsNullOrWhiteSpace(Documento) ? null : Documento,
            CodigoPrestamo);

        if (PrestamoId.HasValue)
        {
            PrestamoSeleccionado = Prestamos.FirstOrDefault(p => p.PrestamoId == PrestamoId);
            if (PrestamoSeleccionado != null)
                await CargarCronogramaAsync(PrestamoSeleccionado.PrestamoId);
        }
    }

    public async Task<IActionResult> OnPostGenerarAsync(int prestamoId)
    {
        PrestamoId = prestamoId;
        PrestamoSeleccionado = (await _prestamoAppService.BuscarAsync(null, prestamoId)).FirstOrDefault();
        if (PrestamoSeleccionado == null)
            return NotFound();

        var resultado = await _cronogramaAppService.GenerarCronogramaAsync(prestamoId);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            Cronograma = (await _cronogramaAppService.ObtenerCronogramaAsync(prestamoId)).Cronograma;
            return Page();
        }

        TempData["Success"] = resultado.Mensaje;
        Cronograma = resultado.Cronograma;
        PrestamoSeleccionado.CronogramaGenerado = true;
        Prestamos = [PrestamoSeleccionado];
        return Page();
    }

    private async Task CargarCronogramaAsync(int prestamoId)
    {
        var resultado = await _cronogramaAppService.ObtenerCronogramaAsync(prestamoId);
        if (resultado.Exito && resultado.Cronograma?.CronogramaCuotas.Count > 0)
            Cronograma = resultado.Cronograma;
    }
}
