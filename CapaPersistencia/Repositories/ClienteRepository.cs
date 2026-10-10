using CapaDominio.Entidades;
using CapaDominio.Interfaces;
using CapaPersistencia.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CapaPersistencia.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly FinancieroDbContext _context;

        public ClienteRepository(FinancieroDbContext context)
        {
            _context = context;
        }

        // CA-01: Listar clientes activos
        public async Task<IEnumerable<Cliente>> GetClientesActivosAsync()
        {
            return await _context.Clientes
                .Where(c => c.ClienteEstaActivo)
                .OrderByDescending(c => c.ClienteId) 
                .ToListAsync();
        }

        // CA-02: Registrar cliente
        public async Task<int> RegistrarClienteAsync(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
            return cliente.ClienteId;
        }

        // CA-03: Validar documento duplicado
        public async Task<bool> ValidarDocumentoAsync(string numeroDocumento, int? idExcluir = null)
        {
            var query = _context.Clientes
                .Where(c => c.ClienteNumeroDocumento == numeroDocumento);

            if (idExcluir.HasValue)
                query = query.Where(c => c.ClienteId != idExcluir.Value);

            return await query.AnyAsync();
        }

        // CA-04: Modificar cliente
        public async Task<bool> ModificarClienteAsync(Cliente cliente)
        {
            var clienteDb = await _context.Clientes.FindAsync(cliente.ClienteId);
            if (clienteDb == null) return false;

            clienteDb.ClienteTipoDocumento = cliente.ClienteTipoDocumento;
            clienteDb.ClienteNumeroDocumento = cliente.ClienteNumeroDocumento;
            clienteDb.ClienteNombres = cliente.ClienteNombres;
            clienteDb.ClienteApellidos = cliente.ClienteApellidos;
            clienteDb.ClienteFechaNacimiento = cliente.ClienteFechaNacimiento;
            clienteDb.ClienteEstadoCivil = cliente.ClienteEstadoCivil;
            clienteDb.ClienteDireccion = cliente.ClienteDireccion;
            clienteDb.ClienteTelefono = cliente.ClienteTelefono;
            clienteDb.ClienteCorreo = cliente.ClienteCorreo;
            clienteDb.ClienteCondicionLaboral = cliente.ClienteCondicionLaboral;
            clienteDb.ClienteNivelIngresos = cliente.ClienteNivelIngresos;
            clienteDb.ClienteDatosConyuge = cliente.ClienteDatosConyuge;
            clienteDb.ClienteReferencias = cliente.ClienteReferencias;
            clienteDb.ClienteObservaciones = cliente.ClienteObservaciones;
            clienteDb.ClienteFechaModificacion = DateTime.Now;
            clienteDb.ClienteUsuarioModificacion = cliente.ClienteUsuarioModificacion;

            return await _context.SaveChangesAsync() > 0;
        }

        // CA-06: Desactivar cliente
        public async Task<(bool Exito, string Mensaje)> DesactivarClienteAsync(int clienteId, int usuarioId)
        {
            var cliente = await _context.Clientes.FindAsync(clienteId);
            if (cliente == null)
                return (false, "Cliente no encontrado");

            // Verificar préstamos activos (RN-06)
            if (await TienePrestamosActivosAsync(clienteId))
                return (false, "No se puede desactivar: el cliente tiene préstamos activos");

            cliente.ClienteEstaActivo = false;
            cliente.ClienteFechaModificacion = DateTime.Now;
            cliente.ClienteUsuarioModificacion = usuarioId;

            await _context.SaveChangesAsync();
            return (true, "Cliente desactivado correctamente");
        }

        // RN-06: Verificar préstamos activos
        public async Task<bool> TienePrestamosActivosAsync(int clienteId)
        {
            return await _context.Prestamos
                .AnyAsync(p => p.PrestamoClienteId == clienteId && p.PrestamoEstado == CapaDominio.Enums.EstadoPrestamo.Vigente);
        }

        //Obtener cliente por ID
        public async Task<Cliente?> GetClienteByIdAsync(int id)
        {
            return await _context.Clientes
                .Include(c => c.UsuarioModificador)
                .FirstOrDefaultAsync(c => c.ClienteId == id);
        }

        //Obtener cliente por documento
        public async Task<Cliente?> GetClienteByDocumentoAsync(string numeroDocumento)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.ClienteNumeroDocumento == numeroDocumento);
        }
    }
}