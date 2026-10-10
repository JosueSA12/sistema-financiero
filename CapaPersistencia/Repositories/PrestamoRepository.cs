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
            => await _context.Prestamos.FirstOrDefaultAsync(p => p.PrestamoId == id);

        public async Task<Prestamo?> ObtenerConCuotasAsync(int id)
            => await _context.Prestamos
                .Include(p => p.Cuotas)
                .FirstOrDefaultAsync(p => p.PrestamoId == id);

        public async Task<IEnumerable<Prestamo>> ObtenerPorClienteAsync(int clienteId)
        {
            // Usar stored procedure spPrestamosConsultarPorCliente
            var prestamos = new List<Prestamo>();
            using var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "spPrestamosConsultarPorCliente";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            var p = cmd.CreateParameter(); p.ParameterName = "@PrestamoClienteId"; p.Value = clienteId; cmd.Parameters.Add(p);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var pr = new Prestamo
                {
                    PrestamoId = reader.GetInt32(reader.GetOrdinal("PrestamoId")),
                    PrestamoClienteId = reader.GetInt32(reader.GetOrdinal("PrestamoClienteId")),
                    PrestamoTipo = (CapaDominio.Enums.TipoPrestamo)reader.GetInt32(reader.GetOrdinal("PrestamoTipo")),
                    PrestamoMonto = reader.GetDecimal(reader.GetOrdinal("PrestamoMonto")),
                    PrestamoPlazoMeses = reader.GetInt32(reader.GetOrdinal("PrestamoPlazoMeses")),
                    PrestamoTea = reader.GetDecimal(reader.GetOrdinal("PrestamoTea")),
                    PrestamoModalidadPago = (CapaDominio.Enums.ModalidadPago)reader.GetInt32(reader.GetOrdinal("PrestamoModalidadPago")),
                    PrestamoFechaDesembolso = reader.GetDateTime(reader.GetOrdinal("PrestamoFechaDesembolso")),
                    PrestamoMoneda = (CapaDominio.Enums.Moneda)reader.GetInt32(reader.GetOrdinal("PrestamoMoneda")),
                    PrestamoSaldoPendiente = reader.GetDecimal(reader.GetOrdinal("PrestamoSaldoPendiente")),
                    PrestamoGarantia = reader.IsDBNull(reader.GetOrdinal("PrestamoGarantia")) ? null : reader.GetString(reader.GetOrdinal("PrestamoGarantia")),
                    PrestamoObservaciones = reader.IsDBNull(reader.GetOrdinal("PrestamoObservaciones")) ? null : reader.GetString(reader.GetOrdinal("PrestamoObservaciones")),
                    PrestamoDestinoCredito = reader.IsDBNull(reader.GetOrdinal("PrestamoDestinoCredito")) ? null : reader.GetString(reader.GetOrdinal("PrestamoDestinoCredito")),
                    PrestamoEstado = (CapaDominio.Enums.EstadoPrestamo)reader.GetInt32(reader.GetOrdinal("PrestamoEstado")),
                    PrestamoFechaRegistro = reader.GetDateTime(reader.GetOrdinal("PrestamoFechaRegistro"))
                };
                prestamos.Add(pr);
            }

            return prestamos;
        }

        public async Task<int> CrearAsync(Prestamo prestamo)
        {
            // Usar stored procedure spPrestamosGuardar
            using var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "spPrestamosGuardar";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            var pCliente = cmd.CreateParameter(); pCliente.ParameterName = "@PrestamoClienteId"; pCliente.Value = prestamo.PrestamoClienteId; cmd.Parameters.Add(pCliente);
            var pTipo = cmd.CreateParameter(); pTipo.ParameterName = "@PrestamoTipo"; pTipo.Value = (int)prestamo.PrestamoTipo; cmd.Parameters.Add(pTipo);
            var pMonto = cmd.CreateParameter(); pMonto.ParameterName = "@PrestamoMonto"; pMonto.Value = prestamo.PrestamoMonto; cmd.Parameters.Add(pMonto);
            var pPlazo = cmd.CreateParameter(); pPlazo.ParameterName = "@PrestamoPlazoMeses"; pPlazo.Value = prestamo.PrestamoPlazoMeses; cmd.Parameters.Add(pPlazo);
            var pTea = cmd.CreateParameter(); pTea.ParameterName = "@PrestamoTea"; pTea.Value = prestamo.PrestamoTea; cmd.Parameters.Add(pTea);
            var pModalidad = cmd.CreateParameter(); pModalidad.ParameterName = "@PrestamoModalidadPago"; pModalidad.Value = (int)prestamo.PrestamoModalidadPago; cmd.Parameters.Add(pModalidad);
            var pFecha = cmd.CreateParameter(); pFecha.ParameterName = "@PrestamoFechaDesembolso"; pFecha.Value = prestamo.PrestamoFechaDesembolso; cmd.Parameters.Add(pFecha);
            var pMoneda = cmd.CreateParameter(); pMoneda.ParameterName = "@PrestamoMoneda"; pMoneda.Value = (int)prestamo.PrestamoMoneda; cmd.Parameters.Add(pMoneda);
            var pGarantia = cmd.CreateParameter(); pGarantia.ParameterName = "@PrestamoGarantia"; pGarantia.Value = (object?)prestamo.PrestamoGarantia ?? System.DBNull.Value; cmd.Parameters.Add(pGarantia);
            var pObserv = cmd.CreateParameter(); pObserv.ParameterName = "@PrestamoObservaciones"; pObserv.Value = (object?)prestamo.PrestamoObservaciones ?? System.DBNull.Value; cmd.Parameters.Add(pObserv);
            var pDestino = cmd.CreateParameter(); pDestino.ParameterName = "@PrestamoDestinoCredito"; pDestino.Value = (object?)prestamo.PrestamoDestinoCredito ?? System.DBNull.Value; cmd.Parameters.Add(pDestino);

            var pOutput = cmd.CreateParameter(); pOutput.ParameterName = "@PrestamoId"; pOutput.DbType = System.Data.DbType.Int32; pOutput.Direction = System.Data.ParameterDirection.Output; cmd.Parameters.Add(pOutput);

            await cmd.ExecuteNonQueryAsync();

            return (int)(pOutput.Value ?? 0);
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