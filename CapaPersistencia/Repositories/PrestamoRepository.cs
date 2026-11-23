using CapaDominio.Entidades;
using CapaDominio.Enums;
using CapaDominio.Interfaces;
using CapaPersistencia.Context;
using Microsoft.EntityFrameworkCore;

namespace CapaPersistencia.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly FinancieroDbContext _context;

        public PrestamoRepository(FinancieroDbContext context)
        {
            _context = context;
        }

        public async Task<Prestamo?> ObtenerPorIdAsync(int id)
            => await _context.Prestamos
                .Include(p => p.PrestamoCliente)
                .FirstOrDefaultAsync(p => p.PrestamoId == id);

        public async Task<Prestamo?> ObtenerConCuotasAsync(int id)
            => await _context.Prestamos
                .Include(p => p.Cuotas)
                .FirstOrDefaultAsync(p => p.PrestamoId == id);

        public async Task<IEnumerable<Prestamo>> ObtenerPorClienteAsync(int clienteId)
        {
            return await _context.Prestamos
                .Include(p => p.PrestamoCliente)
                .Include(p => p.Cuotas)
                .Where(p => p.PrestamoClienteId == clienteId)
                .OrderByDescending(p => p.PrestamoId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Prestamo>> BuscarAsync(string? numeroDocumento, int? prestamoId)
        {
            var query = _context.Prestamos
                .Include(p => p.PrestamoCliente)
                .Include(p => p.Cuotas)
                .AsQueryable();

            if (prestamoId.HasValue)
                query = query.Where(p => p.PrestamoId == prestamoId.Value);
            else if (!string.IsNullOrWhiteSpace(numeroDocumento))
                query = query.Where(p => p.PrestamoCliente.ClienteNumeroDocumento == numeroDocumento.Trim());

            return await query
                .OrderByDescending(p => p.PrestamoEstado == EstadoPrestamo.Vigente && p.Cuotas.Count == 0)
                .ThenByDescending(p => p.PrestamoId)
                .ToListAsync();
        }

        public async Task<int> CrearAsync(Prestamo prestamo)
        {
            await _context.Prestamos.AddAsync(prestamo);
            await _context.SaveChangesAsync();
            return prestamo.PrestamoId;
        }

        public async Task ActualizarAsync(Prestamo prestamo)
        {
            _context.Prestamos.Update(prestamo);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ClienteTienePrestamosMorososAsync(int clienteId)
        {
            return await _context.Prestamos.AnyAsync(p =>
                p.PrestamoClienteId == clienteId &&
                (p.PrestamoEstado == EstadoPrestamo.Moroso ||
                 p.PrestamoEstado == EstadoPrestamo.Incumplido));
        }
    }
}