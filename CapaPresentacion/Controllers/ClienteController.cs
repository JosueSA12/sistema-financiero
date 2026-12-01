using CapaPresentacion.Seguridad;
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
        public IActionResult Index()
        {
            // Redirigir a la Razor Page equivalente
            return Redirect(Rutas.ListadoClientes);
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
        public IActionResult Crear(ClienteCrearDTO dto)
        {
            // RN-07: Verificar autenticación
            if (HttpContext.Session.ObtenerUsuarioId() == null)
            {
                TempData[ClavesTempData.Error] = "Debe iniciar sesión para registrar clientes";
                return RedirectToAction("Login", "Auth");
            }

            // Redirigir al Razor Page de creación 
            return Redirect("/Clientes/Create");
        }

        // =============================================
        // CA-04: Modificar cliente (GET)
        // =============================================
        // V3 - Eliminar código muerto: antes se armaba un ClienteCrearDTO y un ViewBag
        // que nunca se usaban, porque el método siempre redirige a la Razor Page.
        public async Task<IActionResult> Editar(int id)
        {
            var cliente = await _clienteAppService.GetClienteByIdAsync(id);
            if (cliente == null)
            {
                TempData[ClavesTempData.Error] = "Cliente no encontrado";
                return Redirect(Rutas.ListadoClientes);
            }

            return Redirect($"/Clientes/Edit/{id}");
        }

        // CA-04: Modificar cliente (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, ClienteCrearDTO dto)
        {
            return Redirect($"/Clientes/Edit/{id}");
        }

        // =============================================
        // CA-06: Desactivar cliente (POST)
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuarioId = HttpContext.Session.ObtenerUsuarioId();
            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (!HttpContext.Session.PuedeGestionarClientes())
            {
                TempData[ClavesTempData.Error] = "No tienes permisos para desactivar clientes.";
                return Redirect(Rutas.ListadoClientes);
            }

            var resultado = await _clienteAppService.DesactivarClienteAsync(id, usuarioId.Value);

            TempData[resultado.Exito ? ClavesTempData.Exito : ClavesTempData.Error] = resultado.Mensaje;
            return Redirect(Rutas.ListadoClientes);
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