using Microsoft.AspNetCore.Mvc;
using CapaAplicacion.DTOs;
using CapaAplicacion.Services;

namespace CapaPresentacion.Controllers
{
    public class PrestamoController : Controller
    {
        private readonly PrestamoAppService _prestamoAppService;
        private readonly CronogramaAppService _cronogramaAppService;
        private readonly UsuarioAppService _usuarioAppService;

        public PrestamoController(
            PrestamoAppService prestamoAppService,
            CronogramaAppService cronogramaAppService,
            UsuarioAppService usuarioAppService)
        {
            _prestamoAppService = prestamoAppService;
            _cronogramaAppService = cronogramaAppService;
            _usuarioAppService = usuarioAppService;
        }

        // GET: Mostrar formulario de registro
        public IActionResult Crear()
        {
            return View();
        }

        // POST: Registrar préstamo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(PrestamoCrearDto dto)
        {
            var usuarioId = await _usuarioAppService.ObtenerAnalistaActivoAsync() ?? 0;

            var resultado = await _prestamoAppService.RegistrarAsync(dto, usuarioId);
            if (resultado.Exito)
            {
                TempData["Success"] = resultado.Mensaje;
                return Redirect($"/Prestamos/Details/{resultado.PrestamoId}");
            }

            TempData["Error"] = resultado.Mensaje;
            return View(dto);
        }

        // POST: Generar cronograma (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarCronograma(int prestamoId)
        {
            var (exito, mensaje, cronograma) = await _cronogramaAppService.GenerarCronogramaAsync(prestamoId);
            if (!exito)
                return BadRequest(new { success = false, message = mensaje });

            return Json(new { success = true, cronograma });
        }
    }
}
