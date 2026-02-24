using SistemaPrestamos.Models.Entities;
using SistemaPrestamos.Models.Enums;

namespace SistemaPrestamos.Helpers
{
    public static class CalculadoraCuotas
    {
        // Amortización francesa: cuota fija mensual
        public static List<Cuota> GenerarCronograma(int prestamoId, decimal monto, decimal tasaMensual, int plazoMeses)
        {
            var cuotas = new List<Cuota>();

            // Fórmula cuota fija: M = P * [r(1+r)^n] / [(1+r)^n - 1]
            var r = tasaMensual;
            var n = plazoMeses;
            var cuotaFija = monto * (r * (decimal)Math.Pow((double)(1 + r), n))
                                  / ((decimal)Math.Pow((double)(1 + r), n) - 1);

            cuotaFija = Math.Round(cuotaFija, 2);

            var saldo = monto;

            for (int i = 1; i <= plazoMeses; i++)
            {
                var interes = Math.Round(saldo * r, 2);
                var capital = Math.Round(cuotaFija - interes, 2);

                // Ajuste en última cuota para evitar diferencias de redondeo
                if (i == plazoMeses) capital = saldo;

                saldo -= capital;

                cuotas.Add(new Cuota
                {
                    PrestamoId = prestamoId,
                    NumeroCuota = i,
                    FechaVencimiento = DateTime.Now.AddMonths(i),
                    MontoCapital = capital,
                    MontoInteres = interes,
                    MontoTotal = Math.Round(capital + interes, 2),
                    Estado = EstadoCuota.Pendiente
                });
            }

            return cuotas;
        }
    }
}
