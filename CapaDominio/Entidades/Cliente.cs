using System;
using System.Collections.Generic;

namespace CapaDominio.Entidades
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public string ClienteTipoDocumento { get; set; } = string.Empty;
        public string ClienteNumeroDocumento { get; set; } = string.Empty;
        public string ClienteNombres { get; set; } = string.Empty;
        public string ClienteApellidos { get; set; } = string.Empty;
        public DateTime ClienteFechaNacimiento { get; set; }
        public string ClienteEstadoCivil { get; set; } = string.Empty;
        public string ClienteDireccion { get; set; } = string.Empty;
        public string ClienteTelefono { get; set; } = string.Empty;
        public string ClienteCorreo { get; set; } = string.Empty;
        public string ClienteCondicionLaboral { get; set; } = string.Empty;
        public decimal ClienteNivelIngresos { get; set; }
        public string? ClienteDatosConyuge { get; set; }
        public string? ClienteReferencias { get; set; }
        public string? ClienteObservaciones { get; set; }
        public bool ClienteEstaActivo { get; set; } = true;
        public DateTime ClienteFechaRegistro { get; set; }
        public DateTime? ClienteFechaModificacion { get; set; }
        public int? ClienteUsuarioModificacion { get; set; }

        // Relaciones
        public virtual Usuario? UsuarioModificador { get; set; }
        public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

        // =============================================
        // V3 - Mover método (GRASP Experto en Información):
        // Cliente tiene sus propios datos, por eso valida si están completos.
        // =============================================

        // RN-01: documentos de identidad permitidos (antes era un arreglo literal dentro del servicio)
        public static readonly IReadOnlyList<string> TiposDocumentoValidos =
            new[] { "DNI", "Pasaporte", "CarnetExtranjeria" };

        public static bool EsTipoDocumentoValido(string tipoDocumento)
        {
            foreach (var tipo in TiposDocumentoValidos)
            {
                if (tipo.Equals(tipoDocumento, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // RN-03: campos obligatorios del cliente
        public bool TieneCamposObligatoriosCompletos()
        {
            return TodosTienenTexto(
                       ClienteTipoDocumento, ClienteNumeroDocumento, ClienteNombres, ClienteApellidos,
                       ClienteEstadoCivil, ClienteDireccion, ClienteTelefono, ClienteCorreo,
                       ClienteCondicionLaboral)
                && ClienteFechaNacimiento != default
                && ClienteNivelIngresos > 0;
        }

        // V3 - Extraer método: reemplaza 9 condiciones "!string.IsNullOrWhiteSpace(...)" encadenadas
        private static bool TodosTienenTexto(params string[] valores)
        {
            foreach (var valor in valores)
            {
                if (string.IsNullOrWhiteSpace(valor))
                    return false;
            }
            return true;
        }
    }
}
