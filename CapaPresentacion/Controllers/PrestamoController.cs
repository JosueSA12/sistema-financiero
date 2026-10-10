using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CapaAplicacion.DTOs;
using CapaAplicacion.Services;

namespace CapaPresentacion.Controllers
{
    public class PrestamoController : Controller
    {
        private readonly PrestamoAppService _prestamoAppService;
        private readonly CronogramaAppService _cronogramaAppService;

        public PrestamoController(PrestamoAppService prestamoAppService, CronogramaAppService cronogramaAppService)
        {
            _prestamoAppService = prestamoAppService;
            _cronogramaAppService = cronogramaAppService;
        }

        // GET: Mostrar formulario de registro
        public IActionResult Crear()
        {
            return View();
        }

        // POST: Registrar préstamo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(PrestamoCrearDTO dto)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 2; // Simulación

            var prestamoId = await _prestamoAppService.RegistrarAsync(dto, usuarioId);
            if (prestamoId > 0)
            {
                TempData["Success"] = "Préstamo registrado correctamente";
                return RedirectToAction("Index", "Home");
            }

            TempData["Error"] = "No fue posible registrar el préstamo";
            return View(dto);
        }

        // POST: Generar cronograma (AJAX)
        [HttpPost]
        public async Task<IActionResult> GenerarCronograma(int prestamoId)
        {
            var (exito, mensaje, cronograma) = await _cronogramaAppService.GenerarCronogramaAsync(prestamoId);
            if (!exito)
                return BadRequest(new { success = false, message = mensaje });

            return Json(new { success = true, cronograma });
        }
    }
}
