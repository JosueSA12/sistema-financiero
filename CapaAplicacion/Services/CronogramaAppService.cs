using System.Threading.Tasks;
using CapaAplicacion.DTOs;
using CapaAplicacion.Mappers;
using CapaDominio.Interfaces;
using CapaServicios.Interfaces;

namespace CapaAplicacion.Services
{
    public class CronogramaAppService
    {
        private readonly IPrestamoService _prestamoService;
        private readonly ICronogramaService _cronogramaService;
        private readonly CronogramaMapper _mapper;

        public CronogramaAppService(IPrestamoService prestamoService, ICronogramaService cronogramaService, CronogramaMapper mapper)
        {
            _prestamoService = prestamoService;
            _cronogramaService = cronogramaService;
            _mapper = mapper;
        }

        public async Task<(bool Exito, string Mensaje, CronogramaDTO? Cronograma)> GenerarCronogramaAsync(int prestamoId)
        {
            var prestamo = await _prestamoService.GetPrestamoByIdAsync(prestamoId);
            if (prestamo == null)
                return (false, "Préstamo no encontrado", null);

            var (exito, mensaje, cuotas) = await _cronogramaService.GenerarCronogramaAsync(prestamoId);
            if (!exito)
                return (false, mensaje, null);

            var dto = _mapper.ToDto(prestamo, cuotas);
            return (true, mensaje, dto);
        }

        public async Task<(bool Exito, string Mensaje, CronogramaDTO? Cronograma)> ObtenerCronogramaAsync(int prestamoId)
        {
            var prestamo = await _prestamoService.GetPrestamoByIdAsync(prestamoId);
            if (prestamo == null)
                return (false, "Préstamo no encontrado", null);

            var cuotas = await _cronogramaService.ObtenerCronogramaAsync(prestamoId);
            var dto = _mapper.ToDto(prestamo, cuotas);
            return (true, string.Empty, dto);
        }
    }
}
