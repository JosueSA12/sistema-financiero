using CapaDominio.Entidades;
using CapaAplicacion.DTOs;

namespace CapaAplicacion.Mappers
{
    public static class ClienteMapper
    {
        public static ClienteDTO ToDTO(this Cliente cliente)
        {
            return new ClienteDTO
            {
                ClienteId = cliente.ClienteId,
                ClienteTipoDocumento = cliente.ClienteTipoDocumento,
                ClienteNumeroDocumento = cliente.ClienteNumeroDocumento,
                ClienteNombres = cliente.ClienteNombres,
                ClienteApellidos = cliente.ClienteApellidos,
                ClienteFechaNacimiento = cliente.ClienteFechaNacimiento,
                ClienteEdad = CalcularEdad(cliente.ClienteFechaNacimiento),
                ClienteEstadoCivil = cliente.ClienteEstadoCivil,
                ClienteDireccion = cliente.ClienteDireccion,
                ClienteTelefono = cliente.ClienteTelefono,
                ClienteCorreo = cliente.ClienteCorreo,
                ClienteCondicionLaboral = cliente.ClienteCondicionLaboral,
                ClienteNivelIngresos = cliente.ClienteNivelIngresos,
                ClienteDatosConyuge = cliente.ClienteDatosConyuge,
                ClienteReferencias = cliente.ClienteReferencias,
                ClienteObservaciones = cliente.ClienteObservaciones,
                ClienteEstaActivo = cliente.ClienteEstaActivo,
                ClienteFechaRegistro = cliente.ClienteFechaRegistro,
                ClienteFechaModificacion = cliente.ClienteFechaModificacion,
                UsuarioModificadorNombre = cliente.UsuarioModificador?.UsuarioNombre
            };
        }

        public static Cliente ToEntity(this ClienteCrearDTO dto)
        {
            return new Cliente
            {
                ClienteTipoDocumento = dto.ClienteTipoDocumento,
                ClienteNumeroDocumento = dto.ClienteNumeroDocumento,
                ClienteNombres = dto.ClienteNombres,
                ClienteApellidos = dto.ClienteApellidos,
                ClienteFechaNacimiento = dto.ClienteFechaNacimiento,
                ClienteEstadoCivil = dto.ClienteEstadoCivil,
                ClienteDireccion = dto.ClienteDireccion,
                ClienteTelefono = dto.ClienteTelefono,
                ClienteCorreo = dto.ClienteCorreo,
                ClienteCondicionLaboral = dto.ClienteCondicionLaboral,
                ClienteNivelIngresos = dto.ClienteNivelIngresos,
                ClienteDatosConyuge = dto.ClienteDatosConyuge,
                ClienteReferencias = dto.ClienteReferencias,
                ClienteObservaciones = dto.ClienteObservaciones
            };
        }

        // ============================================
        // HELPER: Calcular edad desde fecha de nacimiento
        // ============================================
        private static int CalcularEdad(DateTime fechaNacimiento)
        {
            var hoy = DateTime.Today;
            var edad = hoy.Year - fechaNacimiento.Year;
            if (fechaNacimiento.Date > hoy.AddYears(-edad)) edad--;
            return edad;
        }
    }
}