using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CapaDominio.Entidades;

namespace CapaServicios.Interfaces
{
    public interface IClienteService
    {
        // CA-01: Listar clientes activos
        Task<IEnumerable<Cliente>> GetClientesActivosAsync();

        // CA-02: Registrar cliente
        Task<(bool Exito, string Mensaje, int ClienteId)> RegistrarClienteAsync(Cliente cliente);

        // CA-03: Validar documento duplicado
        Task<bool> ValidarDocumentoUnicoAsync(string numeroDocumento, int? idExcluir = null);

        // CA-04: Modificar cliente
        Task<(bool Exito, string Mensaje)> ModificarClienteAsync(Cliente cliente, int usuarioId);

        // CA-06: Desactivar cliente
        Task<(bool Exito, string Mensaje)> DesactivarClienteAsync(int clienteId, int usuarioId);

        // RN-06: Verificar préstamos activos
        Task<bool> TienePrestamosActivosAsync(int clienteId);

        // Extras
        Task<Cliente?> GetClienteByIdAsync(int id);
        Task<Cliente?> GetClienteByDocumentoAsync(string numeroDocumento);
        bool ValidarCamposObligatorios(Cliente cliente);
        bool ValidarTipoDocumento(string tipoDocumento);
    }
}