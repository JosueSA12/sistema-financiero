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
        public async Task<bool> GuardarCuotasSiNoExisteAsync(int prestamoId, IEnumerable<CuotaPrestamo> cuotas)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                if (await _context.CuotasPrestamo.AnyAsync(c => c.PrestamoId == prestamoId))
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                foreach (var cuota in cuotas)
                {
                    cuota.PrestamoId = prestamoId;
                    await _context.CuotasPrestamo.AddAsync(cuota);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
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