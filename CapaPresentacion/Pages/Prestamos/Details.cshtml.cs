using CapaAplicacion.DTOs;
using CapaAplicacion.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CapaPresentacion.Pages.Prestamos;

public class DetailsModel : PageModel
{
    private readonly PrestamoAppService _prestamoAppService;
    private readonly CronogramaAppService _cronogramaAppService;

    public DetailsModel(PrestamoAppService prestamoAppService, CronogramaAppService cronogramaAppService)
    {
        _prestamoAppService = prestamoAppService;
        _cronogramaAppService = cronogramaAppService;
    }

    public PrestamoDTO? Prestamo { get; set; }
    public bool TieneCronograma { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Prestamo = await _prestamoAppService.ObtenerAsync(id);
        if (Prestamo == null)
            return NotFound();

        var resultado = await _cronogramaAppService.ObtenerCronogramaAsync(id);
        TieneCronograma = resultado.Exito && resultado.Cronograma?.CronogramaCuotas.Count > 0;
        return Page();
    }
}
