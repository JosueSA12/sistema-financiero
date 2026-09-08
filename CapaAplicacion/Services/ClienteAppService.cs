using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CapaAplicacion.DTOs;
using CapaAplicacion.Mappers;
using CapaAplicacion.Validators;
using CapaServicios.Interfaces;

namespace CapaAplicacion.Services
{
    public class ClienteAppService
    {
        private readonly IClienteService _clienteService;
        private readonly ClienteCreateValidator _validator;

        public ClienteAppService(IClienteService clienteService)
        {
            _clienteService = clienteService;
            _validator = new ClienteCreateValidator();
        }

        // CA-01: Listar clientes activos
        public async Task<IEnumerable<ClienteDTO>> GetClientesActivosAsync()
        {
            var clientes = await _clienteService.GetClientesActivosAsync();
            return clientes.Select(c => c.ToDTO());
        }

        // CA-02: Registrar cliente
        public async Task<(bool Exito, string Mensaje, ClienteDTO? Cliente)> RegistrarClienteAsync(
            ClienteCrearDTO dto)
        {
            // Validar con FluentValidation
            var validationResult = await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errores = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                return (false, errores, null);
            }

            var cliente = dto.ToEntity();
            var resultado = await _clienteService.RegistrarClienteAsync(cliente);

            if (resultado.Exito)
            {
                var clienteCreado = await _clienteService.GetClienteByIdAsync(resultado.ClienteId);
                return (true, resultado.Mensaje, clienteCreado?.ToDTO());
            }

            return (false, resultado.Mensaje, null);
        }

        // CA-03: Validar documento duplicado
        public async Task<bool> ValidarDocumentoUnicoAsync(string numeroDocumento, int? idExcluir = null)
        {
            return await _clienteService.ValidarDocumentoUnicoAsync(numeroDocumento, idExcluir);
        }

        // CA-04: Modificar cliente
        public async Task<(bool Exito, string Mensaje, ClienteDTO? Cliente)> ModificarClienteAsync(
            ClienteCrearDTO dto, int clienteId, int usuarioId)
        {
            // Validar con FluentValidation
            var validationResult = await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errores = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                return (false, errores, null);
            }

            var cliente = dto.ToEntity();
            cliente.ClienteId = clienteId;

            var resultado = await _clienteService.ModificarClienteAsync(cliente, usuarioId);

            if (resultado.Exito)
            {
                var clienteModificado = await _clienteService.GetClienteByIdAsync(clienteId);
                return (true, resultado.Mensaje, clienteModificado?.ToDTO());
            }

            return (false, resultado.Mensaje, null);
        }

        // CA-06: Desactivar cliente
        public async Task<(bool Exito, string Mensaje)> DesactivarClienteAsync(int clienteId, int usuarioId)
        {
            return await _clienteService.DesactivarClienteAsync(clienteId, usuarioId);
        }

        // Extra: Obtener cliente por ID
        public async Task<ClienteDTO?> GetClienteByIdAsync(int id)
        {
            var cliente = await _clienteService.GetClienteByIdAsync(id);
            return cliente?.ToDTO();
        }

        // Extra: Obtener cliente por documento
        public async Task<ClienteDTO?> GetClienteByDocumentoAsync(string numeroDocumento)
        {
            var cliente = await _clienteService.GetClienteByDocumentoAsync(numeroDocumento);
            return cliente?.ToDTO();
        }

        // RN-06: Verificar préstamos activos
        public async Task<bool> TienePrestamosActivosAsync(int clienteId)
        {
            return await _clienteService.TienePrestamosActivosAsync(clienteId);
        }
    }
}