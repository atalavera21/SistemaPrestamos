namespace SistemaPrestamos.Models.Entities
{
    public class Pago
    {
        public int Id { get; set; }
        public int CuotaId { get; set; }
        public DateTime FechaPago { get; set; } = DateTime.Now;
        public decimal MontoPagado { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public Cuota? Cuota { get; set; }
    }
}
