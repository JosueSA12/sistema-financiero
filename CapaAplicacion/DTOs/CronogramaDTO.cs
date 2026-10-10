namespace CapaAplicacion.DTOs
{
    public class CronogramaDTO
    {
        public int CronogramaPrestamoId { get; set; }
        public decimal CronogramaMonto { get; set; }
        public int CronogramaPlazoMeses { get; set; }
        public decimal CronogramaTea { get; set; }
        public List<CuotaDTO> CronogramaCuotas { get; set; } = new();
    }

    public class CuotaDTO
    {
        public int CuotaNumeroCuota { get; set; }
        public DateTime CuotaFechaVencimiento { get; set; }
        public decimal CuotaSaldoAnterior { get; set; }
        public decimal CuotaInteres { get; set; }
        public decimal CuotaAmortizacion { get; set; }
        public decimal CuotaCuota { get; set; }
        public decimal CuotaSaldoPendiente { get; set; }
    }
}