using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CapaDominio.Entidades;
using CapaDominio.Enums;
using CapaDominio.Interfaces;
using CapaServicios.Interfaces;

namespace CapaServicios.Implementations
{
    public class CronogramaService : ICronogramaService
    {
        private readonly IPrestamoRepository _prestamoRepository;
        private readonly ICronogramaRepository _cronogramaRepository;

        public CronogramaService(
            IPrestamoRepository prestamoRepository,
            ICronogramaRepository cronogramaRepository)
        {
            _prestamoRepository = prestamoRepository;
            _cronogramaRepository = cronogramaRepository;
        }

        // =============================================
        // CA-02: Generar cronograma de pagos
        // =============================================
        public async Task<(bool Exito, string Mensaje, IEnumerable<CuotaPrestamo> Cuotas)> GenerarCronogramaAsync(int prestamoId)
        {
            try
            {
                // RN-01: préstamo registrado y vigente
                var prestamo = await _prestamoRepository.ObtenerConCuotasAsync(prestamoId);
                if (prestamo == null)
                    return (false, "RN-01: El préstamo no existe", new List<CuotaPrestamo>());

                if (prestamo.PrestamoEstado != EstadoPrestamo.Vigente)
                    return (false, "RN-01/CA-05: El préstamo no se encuentra vigente", new List<CuotaPrestamo>());

                if (prestamo.Cuotas.Any())
                    return (false, "El préstamo ya tiene un cronograma generado. Consulte el cronograma existente.", new List<CuotaPrestamo>());

                // RN-09: validar datos
                var (datosOk, msgDatos) = ValidarDatos(prestamo);
                if (!datosOk)
                    return (false, msgDatos, new List<CuotaPrestamo>());

                // Cálculos
                var tem = CalcularTEM(prestamo.PrestamoTea);
                var cuotaFija = CalcularCuota(prestamo.PrestamoMonto, tem, prestamo.PrestamoPlazoMeses);
                var cuotas = GenerarCuotas(prestamo, tem, cuotaFija);

                var totalAmortizado = Math.Round(cuotas.Sum(c => c.Amortizacion), 2, MidpointRounding.AwayFromZero);
                var saldoFinal = Math.Round(cuotas.LastOrDefault()?.SaldoPendiente ?? prestamo.PrestamoMonto, 2, MidpointRounding.AwayFromZero);
                if (cuotas.Count != prestamo.PrestamoPlazoMeses
                    || totalAmortizado != Math.Round(prestamo.PrestamoMonto, 2, MidpointRounding.AwayFromZero)
                    || saldoFinal != 0)
                {
                    return (false, "CA-07: El cronograma no es consistente con el monto del préstamo", new List<CuotaPrestamo>());
                }

                // RN-07: no reemplazar un cronograma ya generado
                var guardado = await _cronogramaRepository.GuardarCuotasSiNoExisteAsync(prestamoId, cuotas);
                if (!guardado)
                    return (false, "El préstamo ya tiene un cronograma generado. Consulte el cronograma existente.", new List<CuotaPrestamo>());

                return (true, "Cronograma generado correctamente", cuotas);
            }
            catch (Exception)
            {
                // CA-06: error durante el cálculo
                return (false, "No se pudo guardar el cronograma. Intente nuevamente.", new List<CuotaPrestamo>());
            }
        }

        // =============================================
        // CA-03: Obtener cronograma ya generado
        // =============================================
        public async Task<IEnumerable<CuotaPrestamo>> ObtenerCronogramaAsync(int prestamoId)
        {
            return await _cronogramaRepository.ObtenerPorPrestamoAsync(prestamoId);
        }

        // =============================================
        // VALIDACIONES (RN-09)
        // =============================================
        private (bool Ok, string Mensaje) ValidarDatos(Prestamo p)
        {
            if (p.PrestamoMonto <= 0)
                return (false, "RN-09: El monto del préstamo es inválido");
            if (p.PrestamoPlazoMeses <= 0)
                return (false, "RN-09: El plazo del préstamo es inválido");
            if (p.PrestamoTea <= 0 || p.PrestamoTea >= 1)
                return (false, "RN-09: La TEA es inválida");
            if (p.PrestamoFechaDesembolso == default)
                return (false, "RN-09: La fecha de desembolso es inválida");
            if (!Enum.IsDefined(typeof(TipoPrestamo), p.PrestamoTipo))
                return (false, "RN-09: El tipo de préstamo es inválido");
            if (p.PrestamoModalidadPago != ModalidadPago.Mensual)
                return (false, "RN-09: La modalidad de pago es inválida");
            if (!Enum.IsDefined(typeof(Moneda), p.PrestamoMoneda))
                return (false, "RN-09: La moneda es inválida");
            return (true, string.Empty);
        }

        // =============================================
        // FÓRMULAS FINANCIERAS
        // =============================================
        // RN-03: TEM = (1 + TEA)^(1/12) - 1
        private decimal CalcularTEM(decimal tea)
        {
            var tem = Math.Pow((double)(1 + tea), 1.0 / 12.0) - 1;
            return (decimal)tem;
        }

        // RN-04: Cuota = P * i / (1 - (1+i)^-n)
        private decimal CalcularCuota(decimal monto, decimal tem, int plazo)
        {
            if (tem == 0)
                return Math.Round(monto / plazo, 2, MidpointRounding.AwayFromZero);

            var factor = Math.Pow((double)(1 + tem), -plazo);
            var cuota = monto * tem / (1 - (decimal)factor);
            return Math.Round(cuota, 2, MidpointRounding.AwayFromZero);
        }

        // RN-06: interés, amortización, saldo pendiente
        private List<CuotaPrestamo> GenerarCuotas(Prestamo prestamo, decimal tem, decimal cuotaFija)
        {
            var cuotas = new List<CuotaPrestamo>();
            var saldo = prestamo.PrestamoMonto;

            for (int n = 1; n <= prestamo.PrestamoPlazoMeses; n++)
            {
                var interes = Math.Round(saldo * tem, 2, MidpointRounding.AwayFromZero);
                var amortizacion = Math.Round(cuotaFija - interes, 2, MidpointRounding.AwayFromZero);

                // Última cuota: ajustar para que el saldo quede en 0
                if (n == prestamo.PrestamoPlazoMeses)
                    amortizacion = Math.Round(saldo, 2, MidpointRounding.AwayFromZero);

                var cuota = Math.Round(interes + amortizacion, 2, MidpointRounding.AwayFromZero);
                var saldoPendiente = Math.Round(saldo - amortizacion, 2, MidpointRounding.AwayFromZero);

                cuotas.Add(new CuotaPrestamo
                {
                    PrestamoId = prestamo.PrestamoId,
                    NumeroCuota = n,
                    FechaVencimiento = prestamo.PrestamoFechaDesembolso.AddMonths(n),
                    SaldoAnterior = saldo,
                    Interes = interes,
                    Amortizacion = amortizacion,
                    Cuota = cuota,
                    SaldoPendiente = saldoPendiente
                });

                saldo = saldoPendiente;
            }

            return cuotas;
        }
    }
}