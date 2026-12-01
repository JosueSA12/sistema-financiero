using System;
using System.Collections.Generic;
using System.Linq;
using CapaDominio.Enums;

namespace CapaDominio.Entidades
{
    public class Prestamo
    {
        // V3 - Reemplazar número mágico por constante
        public const int MesesPorAnio = 12;
        private const int DecimalesMoneda = 2;

        public int PrestamoId { get; set; }
        public int PrestamoClienteId { get; set; }
        public Cliente PrestamoCliente { get; set; } = null!;
        public TipoPrestamo PrestamoTipo { get; set; }
        public decimal PrestamoMonto { get; set; }
        public int PrestamoPlazoMeses { get; set; }
        public decimal PrestamoTea { get; set; } // Ej: 0.20 para 20%
        public ModalidadPago PrestamoModalidadPago { get; set; }
        public DateTime PrestamoFechaDesembolso { get; set; }
        public Moneda PrestamoMoneda { get; set; }
        public decimal PrestamoSaldoPendiente { get; set; }
        public string? PrestamoGarantia { get; set; }
        public string? PrestamoObservaciones { get; set; }
        public string? PrestamoDestinoCredito { get; set; }
        public EstadoPrestamo PrestamoEstado { get; set; }
        public DateTime PrestamoFechaRegistro { get; set; }
        public ICollection<CuotaPrestamo> Cuotas { get; set; } = new List<CuotaPrestamo>();

        // =============================================
        // V3 - Mover método (GRASP Experto en Información):
        // las reglas y fórmulas usan solo datos del préstamo (TEA, monto,
        // plazo, fecha), por eso viven en esta entidad y no en el servicio.
        // =============================================

        public bool EstaVigente() => PrestamoEstado == EstadoPrestamo.Vigente;

        public bool TieneCronograma() => Cuotas.Any();

        // RN-09: datos necesarios para generar el cronograma
        public (bool Ok, string Mensaje) ValidarDatosParaCronograma()
        {
            if (PrestamoMonto <= 0)
                return (false, "RN-09: El monto del préstamo es inválido");
            if (PrestamoPlazoMeses <= 0)
                return (false, "RN-09: El plazo del préstamo es inválido");
            if (PrestamoTea <= 0 || PrestamoTea >= 1)
                return (false, "RN-09: La TEA es inválida");
            if (PrestamoFechaDesembolso == default)
                return (false, "RN-09: La fecha de desembolso es inválida");
            if (!Enum.IsDefined(typeof(TipoPrestamo), PrestamoTipo))
                return (false, "RN-09: El tipo de préstamo es inválido");
            if (PrestamoModalidadPago != ModalidadPago.Mensual)
                return (false, "RN-09: La modalidad de pago es inválida");
            if (!Enum.IsDefined(typeof(Moneda), PrestamoMoneda))
                return (false, "RN-09: La moneda es inválida");
            return (true, string.Empty);
        }

        // RN-03: TEM = (1 + TEA)^(1/12) - 1
        public decimal CalcularTEM()
        {
            var tem = Math.Pow((double)(1 + PrestamoTea), 1.0 / MesesPorAnio) - 1;
            return (decimal)tem;
        }

        // RN-04: Cuota = P * i / (1 - (1+i)^-n)
        public decimal CalcularCuotaFija(decimal tem)
        {
            if (tem == 0)
                return Redondear(PrestamoMonto / PrestamoPlazoMeses);

            var factor = Math.Pow((double)(1 + tem), -PrestamoPlazoMeses);
            return Redondear(PrestamoMonto * tem / (1 - (decimal)factor));
        }

        // RN-06: interés, amortización y saldo pendiente de cada cuota
        public List<CuotaPrestamo> GenerarCuotas()
        {
            var tem = CalcularTEM();
            var cuotaFija = CalcularCuotaFija(tem);
            var cuotas = new List<CuotaPrestamo>();
            var saldo = PrestamoMonto;

            for (int numero = 1; numero <= PrestamoPlazoMeses; numero++)
            {
                var cuota = CrearCuota(numero, saldo, tem, cuotaFija);
                cuotas.Add(cuota);
                saldo = cuota.SaldoPendiente;
            }

            return cuotas;
        }

        // CA-07: el cronograma debe cubrir el plazo, amortizar todo el monto y terminar en saldo 0
        public bool EsCronogramaConsistente(IReadOnlyCollection<CuotaPrestamo> cuotas)
        {
            var totalAmortizado = Redondear(cuotas.Sum(c => c.Amortizacion));
            var saldoFinal = Redondear(cuotas.LastOrDefault()?.SaldoPendiente ?? PrestamoMonto);

            return cuotas.Count == PrestamoPlazoMeses
                && totalAmortizado == Redondear(PrestamoMonto)
                && saldoFinal == 0;
        }

        // V3 - Extraer método: cálculo de una sola cuota
        private CuotaPrestamo CrearCuota(int numero, decimal saldoAnterior, decimal tem, decimal cuotaFija)
        {
            var interes = Redondear(saldoAnterior * tem);
            var amortizacion = EsUltimaCuota(numero)
                ? Redondear(saldoAnterior)            // última cuota: el saldo queda en 0
                : Redondear(cuotaFija - interes);

            return new CuotaPrestamo
            {
                PrestamoId = PrestamoId,
                NumeroCuota = numero,
                FechaVencimiento = PrestamoFechaDesembolso.AddMonths(numero),
                SaldoAnterior = saldoAnterior,
                Interes = interes,
                Amortizacion = amortizacion,
                Cuota = Redondear(interes + amortizacion),
                SaldoPendiente = Redondear(saldoAnterior - amortizacion)
            };
        }

        private bool EsUltimaCuota(int numero) => numero == PrestamoPlazoMeses;

        // V3 - Eliminar duplicación: el mismo redondeo se repetía 10 veces
        private static decimal Redondear(decimal valor)
            => Math.Round(valor, DecimalesMoneda, MidpointRounding.AwayFromZero);
    }
}
