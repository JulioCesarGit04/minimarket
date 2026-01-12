using System;

namespace Capa.Dominio.Entidades
{
    public class ReporteVentaSemanal
    {
        public DateTime Fecha { get; set; }
        public string DiaSemana { get; set; }
        public int TotalVentas { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalCostos { get; set; }
        public decimal GananciaNeta { get; set; }
    }
}