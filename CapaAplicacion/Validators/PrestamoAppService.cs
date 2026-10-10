using CapaAplicacion.DTOs;
using CapaServicios.Interfaces;
using CapaDominio.Entidades;

namespace CapaAplicacion.Services
{
    public class PrestamoAppService
    {
        private readonly IPrestamoService _prestamoService;

        public PrestamoAppService(IPrestamoService prestamoService)
        {
            _prestamoService = prestamoService;
        }

        public async Task<int> RegistrarAsync(PrestamoCrearDTO dto, int usuarioId)
        {
            
            var prestamo = new Prestamo
            {
                PrestamoClienteId = dto.PrestamoClienteId,
                PrestamoTipo = dto.PrestamoTipoPrestamo,
                PrestamoMonto = dto.PrestamoMonto,
                PrestamoPlazoMeses = dto.PrestamoPlazoMeses,
                PrestamoTea = dto.PrestamoTea,
                PrestamoModalidadPago = dto.PrestamoModalidadPago,
                PrestamoFechaDesembolso = dto.PrestamoFechaDesembolso,
                PrestamoMoneda = dto.PrestamoMoneda,
                PrestamoGarantia = dto.PrestamoGarantia,
                PrestamoObservaciones = dto.PrestamoObservaciones,
                PrestamoDestinoCredito = dto.PrestamoDestinoCredito
            };

            var (exito, mensaje, prestamoId) = await _prestamoService.RegistrarPrestamoAsync(prestamo, usuarioId);
            return prestamoId;
        }
    }
}