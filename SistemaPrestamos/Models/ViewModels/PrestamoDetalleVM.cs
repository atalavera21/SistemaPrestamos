using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Models.Enums;

namespace SistemaPrestamos.Models.ViewModels
{
    public class PrestamoDetalleVM
    {
        public int Id { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string DniCliente { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public decimal TasaInteresMensual { get; set; }
        public int PlazoMeses { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public DateTime? FechaDesembolso { get; set; }
        public EstadoPrestamo Estado { get; set; }
        public string? Observaciones { get; set; }
        public List<Cuota> Cuotas { get; set; } = new();
        public decimal TotalAPagar => Cuotas.Sum(c => c.MontoTotal);
        public decimal TotalIntereses => Cuotas.Sum(c => c.MontoInteres);
    }
}
