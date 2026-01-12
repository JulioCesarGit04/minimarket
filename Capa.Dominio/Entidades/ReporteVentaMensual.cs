using System.Collections.Generic;

namespace Capa.Dominio.Entidades
{
    public class ReporteVentaMensual
    {
        public int TotalVentas { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalCostos { get; set; }
        public decimal GananciaNeta { get; set; }
        public List<ReporteVentasFecha> VentasPorDia { get; set; }

        public ReporteVentaMensual()
        {
            VentasPorDia = new List<ReporteVentasFecha>();
        }
    }
}