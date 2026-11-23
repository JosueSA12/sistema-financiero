using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CapaDominio.Entidades;
using CapaDominio.Enums;
using CapaDominio.Interfaces;
using CapaServicios.Interfaces;

namespace CapaServicios.Implementations
{
    public class PrestamoService : IPrestamoService
    {
        private readonly IPrestamoRepository _prestamoRepository;
        private readonly IClienteRepository _clienteRepository;

        // RN-04: límites de política crediticia
        private const decimal MONTO_MIN = 500m;
        private const decimal MONTO_MAX = 500000m;

        public PrestamoService(
            IPrestamoRepository prestamoRepository,
            IClienteRepository clienteRepository)
        {
            _prestamoRepository = prestamoRepository;
            _clienteRepository = clienteRepository;
        }

        // =============================================
        // CA-02: Registrar préstamo
        // =============================================
        public async Task<(bool Exito, string Mensaje, int PrestamoId)> RegistrarPrestamoAsync(Prestamo prestamo, int usuarioId)
        {
            try
            {
                if (usuarioId <= 0)
                    return (false, "RN-07: Debe iniciar sesión como Analista de Crédito", 0);

                // RN-01: cliente registrado y activo
                var cliente = await _clienteRepository.GetClienteByIdAsync(prestamo.PrestamoClienteId);
                if (cliente == null)
                    return (false, "RN-01: El cliente no existe en el sistema", 0);

                if (!cliente.ClienteEstaActivo)
                    return (false, "RN-01: El cliente no se encuentra activo", 0);

                // RN-06: no tener préstamos morosos/incumplidos
                if (await _prestamoRepository.ClienteTienePrestamosMorososAsync(prestamo.PrestamoClienteId))
                    return (false, "RN-06: El cliente tiene préstamos en morosidad o incumplimiento", 0);

                // RN-02 / RN-03: campos obligatorios
                if (!ValidarCamposObligatorios(prestamo))
                    return (false, "RN-02: Todos los campos obligatorios deben estar completos", 0);

                // RN-04: monto dentro de límites
                if (!ValidarMonto(prestamo.PrestamoMonto))
                    return (false, $"RN-04: El monto debe estar entre {MONTO_MIN} y {MONTO_MAX}", 0);

                // RN-05: plazo y tasa por tipo de préstamo
                var (plazoOk, tasaOk, msgRN05) = ValidarPlazoYTasa(prestamo);
                if (!plazoOk || !tasaOk)
                    return (false, msgRN05, 0);

                // Asignar valores por defecto
                prestamo.PrestamoEstado = EstadoPrestamo.Vigente;
                prestamo.PrestamoSaldoPendiente = prestamo.PrestamoMonto;
                prestamo.PrestamoFechaRegistro = DateTime.Now;
                var id = await _prestamoRepository.CrearAsync(prestamo);
                return (true, "Préstamo registrado correctamente", id);
            }
            catch (Exception)
            {
                // CA-07: error al registrar
                return (false, "No se pudo registrar el préstamo. Intente nuevamente.", 0);
            }
        }

        // =============================================
        // Consultas
        // =============================================
        public Task<Prestamo?> GetPrestamoByIdAsync(int id)
            => _prestamoRepository.ObtenerPorIdAsync(id);

        public Task<Prestamo?> GetPrestamoConCuotasAsync(int id)
            => _prestamoRepository.ObtenerConCuotasAsync(id);

        public Task<IEnumerable<Prestamo>> GetPrestamosPorClienteAsync(int clienteId)
            => _prestamoRepository.ObtenerPorClienteAsync(clienteId);

        public Task<IEnumerable<Prestamo>> BuscarPrestamosAsync(string? numeroDocumento, int? prestamoId)
            => _prestamoRepository.BuscarAsync(numeroDocumento, prestamoId);

        public Task<bool> ClienteTienePrestamosMorososAsync(int clienteId)
            => _prestamoRepository.ClienteTienePrestamosMorososAsync(clienteId);

        // =============================================
        // VALIDACIONES
        // =============================================
        public bool ValidarCamposObligatorios(Prestamo p)
        {
            return p.PrestamoClienteId > 0
                && Enum.IsDefined(typeof(TipoPrestamo), p.PrestamoTipo)
                && p.PrestamoMonto > 0
                && p.PrestamoPlazoMeses > 0
                && p.PrestamoTea > 0
                && p.PrestamoModalidadPago == ModalidadPago.Mensual
                && p.PrestamoFechaDesembolso != default
                && Enum.IsDefined(typeof(Moneda), p.PrestamoMoneda);
        }

        public bool ValidarMonto(decimal monto)
        {
            return monto >= MONTO_MIN && monto <= MONTO_MAX;
        }
        
        public (bool PlazoOk, bool TasaOk, string Mensaje) ValidarPlazoYTasa(Prestamo p)
        {
            switch (p.PrestamoTipo)
            {
                case TipoPrestamo.Personal:
                    if (p.PrestamoPlazoMeses < 6 || p.PrestamoPlazoMeses > 60)
                        return (false, true, "RN-05: Para préstamo personal el plazo debe ser entre 6 y 60 meses");
                    if (p.PrestamoTea < 0.10m || p.PrestamoTea > 0.80m)
                        return (true, false, "RN-05: La TEA para préstamo personal debe estar entre 10% y 80%");
                    break;

                case TipoPrestamo.Vehicular:
                    if (p.PrestamoPlazoMeses < 12 || p.PrestamoPlazoMeses > 72)
                        return (false, true, "RN-05: Para préstamo vehicular el plazo debe ser entre 12 y 72 meses");
                    if (p.PrestamoTea < 0.08m || p.PrestamoTea > 0.60m)
                        return (true, false, "RN-05: La TEA para préstamo vehicular debe estar entre 8% y 60%");
                    break;

                case TipoPrestamo.Hipotecario:
                    if (p.PrestamoPlazoMeses < 60 || p.PrestamoPlazoMeses > 240)
                        return (false, true, "RN-05: Para préstamo hipotecario el plazo debe ser entre 60 y 240 meses");
                    if (p.PrestamoTea < 0.06m || p.PrestamoTea > 0.30m)
                        return (true, false, "RN-05: La TEA para préstamo hipotecario debe estar entre 6% y 30%");
                    break;

                case TipoPrestamo.Microempresa:
                    if (p.PrestamoPlazoMeses < 3 || p.PrestamoPlazoMeses > 48)
                        return (false, true, "RN-05: Para microempresa el plazo debe ser entre 3 y 48 meses");
                    if (p.PrestamoTea < 0.15m || p.PrestamoTea >= 1.00m)
                        return (true, false, "RN-05: La TEA para microempresa debe ser mayor o igual a 15% y menor a 100%");
                    break;

                default:
                    return (false, false, "RN-05: El tipo de préstamo no es válido");
            }
            return (true, true, string.Empty);
        }
    }
}