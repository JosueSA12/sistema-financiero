using CapaDominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDominio.Interfaces
{
    public interface IClienteRepository
    {
        // CA-01: Listar clientes activos
        Task<IEnumerable<Cliente>> GetClientesActivosAsync();

        // CA-02: Registrar cliente
        Task<int> RegistrarClienteAsync(Cliente cliente);

        // CA-03: Validar documento duplicado
        Task<bool> ValidarDocumentoAsync(string numeroDocumento, int? idExcluir = null);

        // CA-04: Modificar cliente
        Task<bool> ModificarClienteAsync(Cliente cliente);

        // CA-06: Desactivar cliente
        Task<(bool Exito, string Mensaje)> DesactivarClienteAsync(int clienteId, int usuarioId);

        // RN-06: Verificar préstamos activos
        Task<bool> TienePrestamosActivosAsync(int clienteId);

        // Extras
        Task<Cliente?> GetClienteByIdAsync(int id);
        Task<Cliente?> GetClienteByDocumentoAsync(string numeroDocumento);
    }
}
