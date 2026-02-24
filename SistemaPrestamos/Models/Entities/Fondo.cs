namespace SistemaPrestamos.Models.Entities
{
    public class Fondo
    {
        public int Id { get; set; }
        public decimal SaldoDisponible { get; set; }
        public decimal TotalDesembolsado { get; set; }
        public decimal TotalRecuperado { get; set; }
        public DateTime UltimaActualizacion { get; set; } = DateTime.Now;
    }
}
