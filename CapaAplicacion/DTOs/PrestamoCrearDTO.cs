using CapaDominio.Enums;
using System.ComponentModel.DataAnnotations;

namespace CapaAplicacion.DTOs
{
    public class PrestamoCrearDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "El cliente es obligatorio.")]
        public int PrestamoClienteId { get; set; }
        [EnumDataType(typeof(TipoPrestamo), ErrorMessage = "El tipo de préstamo es obligatorio.")]
        public TipoPrestamo PrestamoTipoPrestamo { get; set; }
        public decimal PrestamoMonto { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "El plazo es obligatorio.")]
        public int PrestamoPlazoMeses { get; set; }
        public decimal PrestamoTea { get; set; }
        [EnumDataType(typeof(ModalidadPago), ErrorMessage = "La modalidad de pago es obligatoria.")]
        public ModalidadPago PrestamoModalidadPago { get; set; }
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "La fecha de desembolso es obligatoria.")]
        public DateTime PrestamoFechaDesembolso { get; set; }
        [EnumDataType(typeof(Moneda), ErrorMessage = "La moneda es obligatoria.")]
        public Moneda PrestamoMoneda { get; set; }
        public string? PrestamoGarantia { get; set; }
        public string? PrestamoObservaciones { get; set; }
        public string? PrestamoDestinoCredito { get; set; }
    }
}