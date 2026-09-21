using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CapaAplicacion.DTOs;
using CapaAplicacion.Services;

namespace CapaPresentacion.Controllers
{
    public class ClienteController : Controller
    {
        private readonly ClienteAppService _clienteAppService;

        public ClienteController(ClienteAppService clienteAppService)
        {
            _clienteAppService = clienteAppService;
        }

        // =============================================
        // CA-01: Listar clientes activos
        // =============================================
        public async Task<IActionResult> Index()
        {
            var clientes = await _clienteAppService.GetClientesActivosAsync();
            return View(clientes);
        }

        // =============================================
        // CA-02: Registrar cliente (GET)
        // =============================================
        public IActionResult Crear()
        {
            return View(new ClienteCrearDTO());
        }

        // CA-02: Registrar cliente (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ClienteCrearDTO dto)
        {
            // RN-07: Verificar autenticación (simulada)
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 2; // Simulación
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol") ?? "Analista";

            if (usuarioId == 0)
            {
                TempData["Error"] = "Debe iniciar sesión para registrar clientes";
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                return View("Crear", dto);
            }

            var resultado = await _clienteAppService.RegistrarClienteAsync(dto);

            if (resultado.Exito)
            {
                TempData["Success"] = resultado.Mensaje;
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = resultado.Mensaje;
            return View("Crear", dto);
        }

        // =============================================
        // CA-04: Modificar cliente (GET)
        // =============================================
        public async Task<IActionResult> Editar(int id)
        {
            var cliente = await _clienteAppService.GetClienteByIdAsync(id);
            if (cliente == null)
            {
                TempData["Error"] = "Cliente no encontrado";
                return RedirectToAction(nameof(Index));
            }

            // Mapear a DTO
            var dto = new ClienteCrearDTO
            {
                ClienteTipoDocumento = cliente.ClienteTipoDocumento,
                ClienteNumeroDocumento = cliente.ClienteNumeroDocumento,
                ClienteNombres = cliente.ClienteNombres,
                ClienteApellidos = cliente.ClienteApellidos,
                ClienteFechaNacimiento = cliente.ClienteFechaNacimiento,
                ClienteEstadoCivil = cliente.ClienteEstadoCivil,
                ClienteDireccion = cliente.ClienteDireccion,
                ClienteTelefono = cliente.ClienteTelefono,
                ClienteCorreo = cliente.ClienteCorreo,
                ClienteCondicionLaboral = cliente.ClienteCondicionLaboral,
                ClienteNivelIngresos = cliente.ClienteNivelIngresos,
                ClienteDatosConyuge = cliente.ClienteDatosConyuge,
                ClienteReferencias = cliente.ClienteReferencias,
                ClienteObservaciones = cliente.ClienteObservaciones
            };

            ViewBag.ClienteId = id;
            // Devolver la vista en español "Editar"
            return View("Editar", dto);
        }

        // CA-04: Modificar cliente (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ClienteCrearDTO dto)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 2; // Simulación

            if (!ModelState.IsValid)
            {
                ViewBag.ClienteId = id;
                return View("Editar", dto);
            }

            var resultado = await _clienteAppService.ModificarClienteAsync(dto, id, usuarioId);

            if (resultado.Exito)
            {
                TempData["Success"] = resultado.Mensaje;
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = resultado.Mensaje;
            ViewBag.ClienteId = id;
            return View("Editar", dto);
        }

        // =============================================
        // CA-06: Desactivar cliente (POST)
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 2; // Simulación

            var resultado = await _clienteAppService.DesactivarClienteAsync(id, usuarioId);

            if (resultado.Exito)
            {
                TempData["Success"] = resultado.Mensaje;
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index));
        }

        // =============================================
        // CA-03: Validar documento (AJAX)
        // =============================================
        [HttpGet]
        public async Task<IActionResult> ValidarDocumento(string numeroDocumento, int? id = null)
        {
            var existe = await _clienteAppService.ValidarDocumentoUnicoAsync(numeroDocumento, id);
            return Json(new { valido = !existe });
        }

        // =============================================
        // Extra: Obtener detalles del cliente (AJAX)
        // =============================================
        [HttpGet]
        public async Task<IActionResult> ObtenerDetalles(int id)
        {
            var cliente = await _clienteAppService.GetClienteByIdAsync(id);
            if (cliente == null)
            {
                return Json(new { success = false, message = "Cliente no encontrado" });
            }

            return Json(new { success = true, cliente });
        }
    }
}