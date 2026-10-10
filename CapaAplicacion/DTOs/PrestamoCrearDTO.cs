using CapaDominio.Enums;

namespace CapaAplicacion.DTOs
{
    public class PrestamoCrearDTO
    {
        public int PrestamoClienteId { get; set; }
        public TipoPrestamo PrestamoTipoPrestamo { get; set; }
        public decimal PrestamoMonto { get; set; }
        public int PrestamoPlazoMeses { get; set; }
        public decimal PrestamoTea { get; set; }
        public ModalidadPago PrestamoModalidadPago { get; set; }
        public DateTime PrestamoFechaDesembolso { get; set; }
        public Moneda PrestamoMoneda { get; set; }
        public string? PrestamoGarantia { get; set; }
        public string? PrestamoObservaciones { get; set; }
        public string? PrestamoDestinoCredito { get; set; }
    }
}