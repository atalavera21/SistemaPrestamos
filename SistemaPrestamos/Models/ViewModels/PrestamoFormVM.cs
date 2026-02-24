using System.ComponentModel.DataAnnotations;

namespace SistemaPrestamos.Models.ViewModels
{
    public class PrestamoFormVM
    {
        [Required]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(100, 100000, ErrorMessage = "El monto debe estar entre 100 y 100,000")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La tasa de interés es obligatoria")]
        [Range(0.01, 0.30, ErrorMessage = "La tasa debe estar entre 1% y 30%")]
        public decimal TasaInteresMensual { get; set; }

        [Required(ErrorMessage = "El plazo es obligatorio")]
        [Range(1, 60, ErrorMessage = "El plazo debe estar entre 1 y 60 meses")]
        public int PlazoMeses { get; set; }

        public string? Observaciones { get; set; }
    }
}
