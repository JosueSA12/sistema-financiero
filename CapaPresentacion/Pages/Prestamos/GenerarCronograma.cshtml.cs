using CapaAplicacion.DTOs;
using CapaAplicacion.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CapaPresentacion.Pages.Prestamos;

public class GenerarCronogramaModel : PageModel
{
    private readonly PrestamoAppService _prestamoAppService;
    private readonly CronogramaAppService _cronogramaAppService;

    public GenerarCronogramaModel(
        PrestamoAppService prestamoAppService,
        CronogramaAppService cronogramaAppService)
    {
        _prestamoAppService = prestamoAppService;
        _cronogramaAppService = cronogramaAppService;
    }

    public int PrestamoId { get; set; }
    public PrestamoDto? Prestamo { get; set; }
    public CronogramaDto? Cronograma { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        PrestamoId = id;
        Prestamo = await _prestamoAppService.ObtenerAsync(id);
        if (Prestamo == null)
            return NotFound();

        var resultado = await _cronogramaAppService.ObtenerCronogramaAsync(id);
        if (resultado.Exito && resultado.Cronograma?.CronogramaCuotas.Count > 0)
            Cronograma = resultado.Cronograma;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        PrestamoId = id;
        Prestamo = await _prestamoAppService.ObtenerAsync(id);
        if (Prestamo == null)
            return NotFound();

        var resultado = await _cronogramaAppService.GenerarCronogramaAsync(id);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return Page();
        }

        TempData["Success"] = resultado.Mensaje;
        Cronograma = resultado.Cronograma;
        return Page();
    }
}
