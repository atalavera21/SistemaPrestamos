using SistemaPrestamos.Models.Enums;

namespace SistemaPrestamos.Models.Entities
{
    public class Cuota
    {
        public int Id { get; set; }
        public int PrestamoId { get; set; }
        public int NumeroCuota { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal MontoCapital { get; set; }
        public decimal MontoInteres { get; set; }
        public decimal MontoTotal { get; set; }
        public EstadoCuota Estado { get; set; } = EstadoCuota.Pendiente;
        public Prestamo? Prestamo { get; set; }
    }
}
