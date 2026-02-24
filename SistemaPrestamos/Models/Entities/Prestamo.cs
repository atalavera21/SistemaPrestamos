using SistemaPrestamos.Models.Enums;

namespace SistemaPrestamos.Models.Entities
{
    public class Prestamo
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public decimal Monto { get; set; }
        public decimal TasaInteresMensual { get; set; }
        public int PlazoMeses { get; set; }
        public DateTime FechaSolicitud { get; set; } = DateTime.Now;
        public DateTime? FechaDesembolso { get; set; }
        public EstadoPrestamo Estado { get; set; } = EstadoPrestamo.Solicitado;
        public string? Observaciones { get; set; }
        public Cliente? Cliente { get; set; }
        public ICollection<Cuota> Cuotas { get; set; } = new List<Cuota>();
    }
}
