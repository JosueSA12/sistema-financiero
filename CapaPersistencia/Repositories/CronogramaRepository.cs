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
            using var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "spCronogramasEliminarPorPrestamo";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            var p = cmd.CreateParameter(); p.ParameterName = "@CuotaPrestamoPrestamoId"; p.Value = prestamoId; cmd.Parameters.Add(p);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task GuardarCuotasAsync(int prestamoId, IEnumerable<CuotaPrestamo> cuotas)
        {
            using var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();
            foreach (var cuota in cuotas)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "spCronogramasGuardar";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                var pPrestamo = cmd.CreateParameter(); pPrestamo.ParameterName = "@CuotaPrestamoPrestamoId"; pPrestamo.Value = prestamoId; cmd.Parameters.Add(pPrestamo);
                var pNumero = cmd.CreateParameter(); pNumero.ParameterName = "@CuotaPrestamoNumero"; pNumero.Value = cuota.NumeroCuota; cmd.Parameters.Add(pNumero);
                var pFecha = cmd.CreateParameter(); pFecha.ParameterName = "@CuotaPrestamoFechaVencimiento"; pFecha.Value = cuota.FechaVencimiento; cmd.Parameters.Add(pFecha);
                var pSaldoAnt = cmd.CreateParameter(); pSaldoAnt.ParameterName = "@CuotaPrestamoSaldoAnterior"; pSaldoAnt.Value = cuota.SaldoAnterior; cmd.Parameters.Add(pSaldoAnt);
                var pInteres = cmd.CreateParameter(); pInteres.ParameterName = "@CuotaPrestamoInteres"; pInteres.Value = cuota.Interes; cmd.Parameters.Add(pInteres);
                var pAmort = cmd.CreateParameter(); pAmort.ParameterName = "@CuotaPrestamoAmortizacion"; pAmort.Value = cuota.Amortizacion; cmd.Parameters.Add(pAmort);
                var pCuota = cmd.CreateParameter(); pCuota.ParameterName = "@CuotaPrestamoCuota"; pCuota.Value = cuota.Cuota; cmd.Parameters.Add(pCuota);
                var pSaldoPend = cmd.CreateParameter(); pSaldoPend.ParameterName = "@CuotaPrestamoSaldoPendiente"; pSaldoPend.Value = cuota.SaldoPendiente; cmd.Parameters.Add(pSaldoPend);

                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<IEnumerable<CuotaPrestamo>> ObtenerPorPrestamoAsync(int prestamoId)
        {
            var cuotas = new List<CuotaPrestamo>();
            using var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "spCronogramasConsultarPorPrestamo";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            var p = cmd.CreateParameter(); p.ParameterName = "@CuotaPrestamoPrestamoId"; p.Value = prestamoId; cmd.Parameters.Add(p);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var c = new CuotaPrestamo
                {
                    CuotaPrestamoId = reader.GetInt32(reader.GetOrdinal("CuotaPrestamoId")),
                    PrestamoId = reader.GetInt32(reader.GetOrdinal("CuotaPrestamoPrestamoId")),
                    NumeroCuota = reader.GetInt32(reader.GetOrdinal("CuotaPrestamoNumero")),
                    FechaVencimiento = reader.GetDateTime(reader.GetOrdinal("CuotaPrestamoFechaVencimiento")),
                    SaldoAnterior = reader.GetDecimal(reader.GetOrdinal("CuotaPrestamoSaldoAnterior")),
                    Interes = reader.GetDecimal(reader.GetOrdinal("CuotaPrestamoInteres")),
                    Amortizacion = reader.GetDecimal(reader.GetOrdinal("CuotaPrestamoAmortizacion")),
                    Cuota = reader.GetDecimal(reader.GetOrdinal("CuotaPrestamoCuota")),
                    SaldoPendiente = reader.GetDecimal(reader.GetOrdinal("CuotaPrestamoSaldoPendiente"))
                };
                cuotas.Add(c);
            }

            return cuotas;
        }
    }
}