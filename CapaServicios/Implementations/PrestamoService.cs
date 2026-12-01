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
                    return (false, $"RN-04: El monto debe estar entre {PoliticaCrediticia.MontoMinimo} y {PoliticaCrediticia.MontoMaximo}", 0);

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
        // V3: los métodos no usan datos de la instancia (SonarQube S2325),
        // por eso se declaran static. Las reglas viven en el dominio.
        // =============================================
        public static bool ValidarCamposObligatorios(Prestamo p)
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

        public static bool ValidarMonto(decimal monto) => PoliticaCrediticia.MontoPermitido(monto);

        // V3 - Reemplazar condicional por tabla: los límites están en PoliticaCrediticia
        public static (bool PlazoOk, bool TasaOk, string Mensaje) ValidarPlazoYTasa(Prestamo p)
        {
            if (!PoliticaCrediticia.LimitesPorTipo.TryGetValue(p.PrestamoTipo, out var limites))
                return (false, false, "RN-05: El tipo de préstamo no es válido");

            if (!limites.PlazoPermitido(p.PrestamoPlazoMeses))
                return (false, true, limites.MensajePlazo);

            if (!limites.TeaPermitida(p.PrestamoTea))
                return (true, false, limites.MensajeTea);

            return (true, true, string.Empty);
        }
    }
}