using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CapaDominio.Entidades;
using CapaDominio.Interfaces;
using CapaServicios.Interfaces;

namespace CapaServicios.Implementations
{
    // V3: el servicio solo orquesta (obtiene, pide al dominio que calcule y guarda).
    // Las fórmulas y validaciones se movieron a la entidad Prestamo.
    public class CronogramaService : ICronogramaService
    {
        // V3 - Reemplazar literal duplicado por constante (aparecía 2 veces)
        private const string MensajeCronogramaExistente =
            "El préstamo ya tiene un cronograma generado. Consulte el cronograma existente.";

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
                var prestamo = await _prestamoRepository.ObtenerConCuotasAsync(prestamoId);

                var (puedeGenerar, motivo) = VerificarQuePuedeGenerarse(prestamo);
                if (!puedeGenerar)
                    return Fallo(motivo);

                var cuotas = prestamo!.GenerarCuotas();
                if (!prestamo.EsCronogramaConsistente(cuotas))
                    return Fallo("CA-07: El cronograma no es consistente con el monto del préstamo");

                // RN-07: no reemplazar un cronograma ya generado
                var guardado = await _cronogramaRepository.GuardarCuotasSiNoExisteAsync(prestamoId, cuotas);
                if (!guardado)
                    return Fallo(MensajeCronogramaExistente);

                return (true, "Cronograma generado correctamente", cuotas);
            }
            catch (Exception)
            {
                // CA-06: error durante el cálculo
                return Fallo("No se pudo guardar el cronograma. Intente nuevamente.");
            }
        }

        // =============================================
        // CA-03: Obtener cronograma ya generado
        // =============================================
        public async Task<IEnumerable<CuotaPrestamo>> ObtenerCronogramaAsync(int prestamoId)
        {
            return await _cronogramaRepository.ObtenerPorPrestamoAsync(prestamoId);
        }

        // V3 - Extraer método: precondiciones RN-01, RN-07 y RN-09
        private static (bool Ok, string Mensaje) VerificarQuePuedeGenerarse(Prestamo? prestamo)
        {
            if (prestamo == null)
                return (false, "RN-01: El préstamo no existe");

            if (!prestamo.EstaVigente())
                return (false, "RN-01/CA-05: El préstamo no se encuentra vigente");

            if (prestamo.TieneCronograma())
                return (false, MensajeCronogramaExistente);

            return prestamo.ValidarDatosParaCronograma();
        }

        // V3 - Extraer método: la respuesta de error se armaba igual en 6 lugares
        private static (bool Exito, string Mensaje, IEnumerable<CuotaPrestamo> Cuotas) Fallo(string mensaje)
            => (false, mensaje, new List<CuotaPrestamo>());
    }
}
