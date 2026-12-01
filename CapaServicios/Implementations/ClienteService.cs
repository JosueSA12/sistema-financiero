using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CapaDominio.Entidades;
using CapaDominio.Interfaces;
using CapaServicios.Interfaces;

namespace CapaServicios.Implementations
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        // =============================================
        // CA-01: Listar clientes activos
        // =============================================
        public async Task<IEnumerable<Cliente>> GetClientesActivosAsync()
        {
            return await _clienteRepository.GetClientesActivosAsync();
        }

        // =============================================
        // CA-02: Registrar cliente
        // =============================================
        public async Task<(bool Exito, string Mensaje, int ClienteId)> RegistrarClienteAsync(Cliente cliente)
        {
            try
            {
                // RN-01: Validar tipo de documento
                if (!ValidarTipoDocumento(cliente.ClienteTipoDocumento))
                    return (false, "RN-01: Tipo de documento no válido. Debe ser DNI, Pasaporte o CarnetExtranjeria", 0);

                // RN-03: Validar campos obligatorios
                if (!ValidarCamposObligatorios(cliente))
                    return (false, "RN-03: Todos los campos obligatorios deben estar completos", 0);

                // RN-02: Validar documento único
                if (await ValidarDocumentoUnicoAsync(cliente.ClienteNumeroDocumento))
                    return (false, "RN-02: Ya existe un cliente con ese número de documento", 0);

                // Asignar valores por defecto
                cliente.ClienteEstaActivo = true;
                cliente.ClienteFechaRegistro = DateTime.Now;

                var clienteId = await _clienteRepository.RegistrarClienteAsync(cliente);
                return (true, "Cliente registrado correctamente", clienteId);
            }
            catch (Exception)
            {
                // CA-07: Error al guardar (V2 - CP14: mensaje claro, sin el detalle técnico)
                return (false, "No se pudo registrar el cliente. Intente nuevamente.", 0);
            }
        }

        // =============================================
        // CA-03: Validar documento duplicado
        // =============================================
        public async Task<bool> ValidarDocumentoUnicoAsync(string numeroDocumento, int? idExcluir = null)
        {
            return await _clienteRepository.ValidarDocumentoAsync(numeroDocumento, idExcluir);
        }

        // =============================================
        // CA-04: Modificar cliente
        // =============================================
        public async Task<(bool Exito, string Mensaje)> ModificarClienteAsync(Cliente cliente, int usuarioId)
        {
            try
            {
                // RN-05: Verificar que el cliente existe
                var clienteExistente = await _clienteRepository.GetClienteByIdAsync(cliente.ClienteId);
                if (clienteExistente == null)
                    return (false, "RN-05: El cliente no existe en el sistema");

                // RN-03: Validar campos obligatorios
                if (!ValidarCamposObligatorios(cliente))
                    return (false, "RN-03: Todos los campos obligatorios deben estar completos");

                // RN-02: Validar documento único 
                if (await ValidarDocumentoUnicoAsync(cliente.ClienteNumeroDocumento, cliente.ClienteId))
                    return (false, "RN-02: Ya existe otro cliente con ese número de documento");

                // Asignar usuario y fecha de modificación
                cliente.ClienteFechaModificacion = DateTime.Now;
                cliente.ClienteUsuarioModificacion = usuarioId;

                var ok = await _clienteRepository.ModificarClienteAsync(cliente);

                return ok
                    ? (true, "Cliente modificado correctamente")
                    : (false, "No se pudo modificar el cliente");
            }
            catch (Exception)
            {
                // CA-07: Error al guardar (V2 - CP15: mensaje claro, sin el detalle técnico)
                return (false, "No se pudo modificar el cliente. Intente nuevamente.");
            }
        }

        // =============================================
        // CA-06: Desactivar cliente
        // =============================================
        public async Task<(bool Exito, string Mensaje)> DesactivarClienteAsync(int clienteId, int usuarioId)
        {
            try
            {
                // Verificar cliente
                var cliente = await _clienteRepository.GetClienteByIdAsync(clienteId);
                if (cliente == null)
                    return (false, "Cliente no encontrado");

                // RN-06: Verificar préstamos activos
                if (await TienePrestamosActivosAsync(clienteId))
                    return (false, "No se puede desactivar: el cliente tiene préstamos activos");

                return await _clienteRepository.DesactivarClienteAsync(clienteId, usuarioId);
            }
            catch (Exception)
            {
                return (false, "No se pudo desactivar el cliente. Intente nuevamente.");
            }
        }

        // =============================================
        // RN-06: Verificar préstamos activos
        // =============================================
        public async Task<bool> TienePrestamosActivosAsync(int clienteId)
        {
            return await _clienteRepository.TienePrestamosActivosAsync(clienteId);
        }

        // =============================================
        // Obtener cliente por ID
        // =============================================
        public async Task<Cliente?> GetClienteByIdAsync(int id)
        {
            return await _clienteRepository.GetClienteByIdAsync(id);
        }

        // =============================================
        // Obtener cliente por documento
        // =============================================
        public async Task<Cliente?> GetClienteByDocumentoAsync(string numeroDocumento)
        {
            return await _clienteRepository.GetClienteByDocumentoAsync(numeroDocumento);
        }

        // =============================================
        // VALIDACIONES
        // =============================================
        public bool ValidarCamposObligatorios(Cliente cliente)
        {
            return !string.IsNullOrWhiteSpace(cliente.ClienteTipoDocumento)
                && !string.IsNullOrWhiteSpace(cliente.ClienteNumeroDocumento)
                && !string.IsNullOrWhiteSpace(cliente.ClienteNombres)
                && !string.IsNullOrWhiteSpace(cliente.ClienteApellidos)
                && cliente.ClienteFechaNacimiento != default
                && !string.IsNullOrWhiteSpace(cliente.ClienteEstadoCivil)
                && !string.IsNullOrWhiteSpace(cliente.ClienteDireccion)
                && !string.IsNullOrWhiteSpace(cliente.ClienteTelefono)
                && !string.IsNullOrWhiteSpace(cliente.ClienteCorreo)
                && !string.IsNullOrWhiteSpace(cliente.ClienteCondicionLaboral)
                && cliente.ClienteNivelIngresos > 0;
        }

        public bool ValidarTipoDocumento(string tipoDocumento)
        {
            var tiposValidos = new[] { "DNI", "Pasaporte", "CarnetExtranjeria" };
            return Array.Exists(tiposValidos, t => t.Equals(tipoDocumento, StringComparison.OrdinalIgnoreCase));
        }
    }
}
