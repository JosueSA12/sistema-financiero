using CapaDominio.Entidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CapaPresentacion.Seguridad
{
    // =============================================
    // V3 - Reemplazar literal por constante (SonarQube S1192):
    // "Error" y "/Clientes/Index" se repetían 4 veces en cada archivo.
    // =============================================
    public static class ClavesTempData
    {
        public const string Error = "Error";
        public const string Exito = "Success";
    }

    public static class Rutas
    {
        public const string ListadoClientes = "/Clientes/Index";
    }

    // V3: claves de la sesión en un solo lugar (antes eran textos sueltos en 8 archivos)
    public static class SesionUsuario
    {
        public const string ClaveUsuarioId = "UsuarioId";
        public const string ClaveRol = "UsuarioRol";
        public const string ClaveNombre = "Usuario";

        public static int? ObtenerUsuarioId(this ISession sesion) => sesion.GetInt32(ClaveUsuarioId);

        public static string? ObtenerRol(this ISession sesion) => sesion.GetString(ClaveRol);

        public static bool PuedeGestionarClientes(this ISession sesion)
            => Usuario.PuedeGestionarClientes(sesion.ObtenerRol());

        public static void Iniciar(this ISession sesion, int usuarioId, string nombre, string rol)
        {
            sesion.SetInt32(ClaveUsuarioId, usuarioId);
            sesion.SetString(ClaveRol, rol);
            sesion.SetString(ClaveNombre, nombre);
        }
    }

    // =============================================
    // V3 - Extraer método (DRY): la misma revisión de sesión y rol estaba
    // copiada en 9 métodos de 6 archivos. Ahora vive en un solo lugar.
    // Devuelve null si el usuario puede continuar; si no, la redirección a aplicar.
    // =============================================
    public static class ControlAcceso
    {
        // RN-07: solo usuarios autenticados
        public static IActionResult? ExigirSesion(PageModel pagina)
        {
            return pagina.HttpContext.Session.ObtenerUsuarioId() == null
                ? pagina.RedirectToAction("Login", "Auth")
                : null;
        }

        // RN-07: solo un Analista de Crédito autenticado gestiona clientes y préstamos
        public static IActionResult? ExigirAnalista(PageModel pagina, string mensajeSinPermiso)
        {
            var sinSesion = ExigirSesion(pagina);
            if (sinSesion != null)
                return sinSesion;

            if (pagina.HttpContext.Session.PuedeGestionarClientes())
                return null;

            pagina.TempData[ClavesTempData.Error] = mensajeSinPermiso;
            return pagina.RedirectToPage(Rutas.ListadoClientes);
        }
    }
}
