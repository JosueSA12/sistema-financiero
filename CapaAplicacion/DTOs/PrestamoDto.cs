using CapaDominio.Enums;

namespace CapaAplicacion.DTOs
{
    public class PrestamoDto
    {
        public int PrestamoId { get; set; }
        public int PrestamoClienteId { get; set; }
        public string PrestamoClienteNombre { get; set; } = string.Empty;
        public string PrestamoClienteDocumento { get; set; } = string.Empty;
        public TipoPrestamo PrestamoTipoPrestamo { get; set; }
        public decimal PrestamoMonto { get; set; }
        public int PrestamoPlazoMeses { get; set; }
        public decimal PrestamoTea { get; set; }
        public ModalidadPago PrestamoModalidadPago { get; set; }
        public DateTime PrestamoFechaDesembolso { get; set; }
        public Moneda PrestamoMoneda { get; set; }
        public EstadoPrestamo PrestamoEstado { get; set; }
        public bool CronogramaGenerado { get; set; }
        public string EstadoCronograma => CronogramaGenerado ? "Generado" : "Pendiente";
    }
}