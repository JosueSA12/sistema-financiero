using CapaAplicacion.DTOs;
using CapaAplicacion.Mappers;
using CapaServicios.Interfaces;
using CapaDominio.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace CapaAplicacion.Services
{
    public class PrestamoAppService
    {
        private readonly IPrestamoService _prestamoService;
        private readonly PrestamoMapper _mapper;

        public PrestamoAppService(IPrestamoService prestamoService, PrestamoMapper mapper)
        {
            _prestamoService = prestamoService;
            _mapper = mapper;
        }

        public async Task<(bool Exito, string Mensaje, int PrestamoId)> RegistrarAsync(PrestamoCrearDTO dto, int usuarioId)
        {
            var prestamo = _mapper.ToEntity(dto);

            var (exito, mensaje, prestamoId) = await _prestamoService.RegistrarPrestamoAsync(prestamo, usuarioId);
            return (exito, mensaje, prestamoId);
        }

        public async Task<IEnumerable<PrestamoDTO>> ObtenerPorClienteAsync(int clienteId)
        {
            var prestamos = await _prestamoService.GetPrestamosPorClienteAsync(clienteId);
            return prestamos.Select(_mapper.ToDto);
        }

        public async Task<IEnumerable<PrestamoDTO>> BuscarAsync(string? numeroDocumento, int? prestamoId)
        {
            var prestamos = await _prestamoService.BuscarPrestamosAsync(numeroDocumento, prestamoId);
            return prestamos.Select(_mapper.ToDto);
        }

        public async Task<PrestamoDTO?> ObtenerAsync(int id)
        {
            var prestamo = await _prestamoService.GetPrestamoByIdAsync(id);
            return prestamo == null ? null : _mapper.ToDto(prestamo);
        }
    }
}