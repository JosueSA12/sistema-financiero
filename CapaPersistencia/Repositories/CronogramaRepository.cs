using CapaDominio.Entidades;
using CapaDominio.Interfaces;
using CapaPersistencia.Context;
using Microsoft.EntityFrameworkCore;

namespace CapaPersistencia.Repositories
{
    public class CronogramaRepository : ICronogramaRepository
    {
        private readonly FinancieroDbContext _context;

        public CronogramaRepository(FinancieroDbContext context)
        {
            _context = context;
        }
        public async Task EliminarCuotasAsync(int prestamoId)
        {
            var cuotas = await _context.CuotasPrestamo
                .Where(c => c.PrestamoId == prestamoId)
                .ToListAsync();
            _context.CuotasPrestamo.RemoveRange(cuotas);
            await _context.SaveChangesAsync();
        }

        public async Task GuardarCuotasAsync(int prestamoId, IEnumerable<CuotaPrestamo> cuotas)
        {
            foreach (var cuota in cuotas)
            {
                cuota.PrestamoId = prestamoId;
                await _context.CuotasPrestamo.AddAsync(cuota);
            }
            await _context.SaveChangesAsync();
        }

        public async Task ReemplazarCuotasAsync(int prestamoId, IEnumerable<CuotaPrestamo> cuotas)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existentes = await _context.CuotasPrestamo
                    .Where(c => c.PrestamoId == prestamoId)
                    .ToListAsync();
                _context.CuotasPrestamo.RemoveRange(existentes);

                foreach (var cuota in cuotas)
                {
                    cuota.PrestamoId = prestamoId;
                    await _context.CuotasPrestamo.AddAsync(cuota);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<CuotaPrestamo>> ObtenerPorPrestamoAsync(int prestamoId)
        {
            var cuotas = new List<CuotaPrestamo>();
            return await _context.CuotasPrestamo
                .Where(c => c.PrestamoId == prestamoId)
                .OrderBy(c => c.NumeroCuota)
                .ToListAsync();
        }
    }
}