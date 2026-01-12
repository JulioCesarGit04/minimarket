using System.Collections.Generic;

namespace Capa.Dominio.Entidades
{
    public class ReporteIngresosGastos
    {
        public decimal TotalIngresos { get; set; }
        public decimal TotalGastos { get; set; }
        public decimal GananciaNeta { get; set; }
        public decimal DiferenciaIngresosGastos { get; set; }
        public List<MovimientoDiario> DetallePorDia { get; set; }

        public ReporteIngresosGastos()
        {
            DetallePorDia = new List<MovimientoDiario>();
        }
    }
}