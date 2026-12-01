using System.Collections.Generic;
using CapaDominio.Enums;

namespace CapaDominio.Entidades
{
    // V3 - Reemplazar condicional por tabla (RN-04 y RN-05).
    // Antes: un switch con 4 casos y 8 if anidados en PrestamoService.ValidarPlazoYTasa
    // (complejidad ciclomática 22, complejidad cognitiva 25 según SonarQube).
    // Ahora: cada tipo de préstamo tiene sus límites en una tabla; agregar un tipo
    // nuevo es agregar una fila, sin tocar la lógica.
    public sealed record LimitesPrestamo(
        int PlazoMinimo,
        int PlazoMaximo,
        decimal TeaMinima,
        decimal TeaMaxima,
        bool TeaMaximaIncluida,
        string MensajePlazo,
        string MensajeTea)
    {
        public bool PlazoPermitido(int meses) => meses >= PlazoMinimo && meses <= PlazoMaximo;

        public bool TeaPermitida(decimal tea)
            => tea >= TeaMinima && (TeaMaximaIncluida ? tea <= TeaMaxima : tea < TeaMaxima);
    }

    public static class PoliticaCrediticia
    {
        // RN-04: límites de monto
        public const decimal MontoMinimo = 500m;
        public const decimal MontoMaximo = 500000m;

        // RN-05: plazo y TEA permitidos por tipo de préstamo
        public static readonly IReadOnlyDictionary<TipoPrestamo, LimitesPrestamo> LimitesPorTipo =
            new Dictionary<TipoPrestamo, LimitesPrestamo>
            {
                [TipoPrestamo.Personal] = new(6, 60, 0.10m, 0.80m, true,
                    "RN-05: Para préstamo personal el plazo debe ser entre 6 y 60 meses",
                    "RN-05: La TEA para préstamo personal debe estar entre 10% y 80%"),

                [TipoPrestamo.Vehicular] = new(12, 72, 0.08m, 0.60m, true,
                    "RN-05: Para préstamo vehicular el plazo debe ser entre 12 y 72 meses",
                    "RN-05: La TEA para préstamo vehicular debe estar entre 8% y 60%"),

                [TipoPrestamo.Hipotecario] = new(60, 240, 0.06m, 0.30m, true,
                    "RN-05: Para préstamo hipotecario el plazo debe ser entre 60 y 240 meses",
                    "RN-05: La TEA para préstamo hipotecario debe estar entre 6% y 30%"),

                [TipoPrestamo.Microempresa] = new(3, 48, 0.15m, 1.00m, false,
                    "RN-05: Para microempresa el plazo debe ser entre 3 y 48 meses",
                    "RN-05: La TEA para microempresa debe ser mayor o igual a 15% y menor a 100%")
            };

        public static bool MontoPermitido(decimal monto) => monto >= MontoMinimo && monto <= MontoMaximo;
    }
}
