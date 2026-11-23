using CapaAplicacion.DTOs;
using CapaDominio.Entidades;

namespace CapaAplicacion.Mappers
{
    public class PrestamoMapper
    {
        public Prestamo ToEntity(PrestamoCrearDTO dto)
        {
            return new Prestamo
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
        }

        public PrestamoDTO ToDto(Prestamo entity)
        {
            return new PrestamoDTO
            {
                PrestamoId = entity.PrestamoId,
                PrestamoClienteId = entity.PrestamoClienteId,
                PrestamoClienteNombre = entity.PrestamoCliente == null
                    ? string.Empty
                    : $"{entity.PrestamoCliente.ClienteNombres} {entity.PrestamoCliente.ClienteApellidos}",
                PrestamoClienteDocumento = entity.PrestamoCliente?.ClienteNumeroDocumento ?? string.Empty,
                PrestamoTipoPrestamo = entity.PrestamoTipo,
                PrestamoMonto = entity.PrestamoMonto,
                PrestamoPlazoMeses = entity.PrestamoPlazoMeses,
                PrestamoTea = entity.PrestamoTea,
                PrestamoModalidadPago = entity.PrestamoModalidadPago,
                PrestamoFechaDesembolso = entity.PrestamoFechaDesembolso,
                PrestamoMoneda = entity.PrestamoMoneda,
                PrestamoEstado = entity.PrestamoEstado,
                CronogramaGenerado = entity.Cuotas?.Any() == true
            };
        }
    }
}