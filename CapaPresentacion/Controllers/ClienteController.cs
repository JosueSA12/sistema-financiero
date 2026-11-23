using CapaDominio.Entidades;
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
            // Redirigir a la Razor Page equivalente
            return Redirect("/Clientes/Index");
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
            // RN-07: Verificar autenticación (V2 - CP12: ya no se simula el usuario)
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                TempData["Error"] = "Debe iniciar sesión para registrar clientes";
                return RedirectToAction("Login", "Auth");
            }

            // Redirigir al Razor Page de creación 
            return Redirect("/Clientes/Create");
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
                return Redirect("/Clientes/Index");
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
           
            return Redirect($"/Clientes/Edit/{id}");
        }

        // CA-04: Modificar cliente (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ClienteCrearDTO dto)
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
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            var usuarioRol = HttpContext.Session.GetString("UsuarioRol");

            if (usuarioId == null)
                return RedirectToAction("Login", "Auth");

            if (!Usuario.PuedeGestionarClientes(usuarioRol))
            {
                TempData["Error"] = "No tienes permisos para desactivar clientes.";
                return Redirect("/Clientes/Index");
            }

            var resultado = await _clienteAppService.DesactivarClienteAsync(id, usuarioId.Value);

            if (resultado.Exito)
                TempData["Success"] = resultado.Mensaje;
            else
                TempData["Error"] = resultado.Mensaje;

            return Redirect("/Clientes/Index");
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