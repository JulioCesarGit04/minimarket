using System;

namespace Capa.Dominio.Entidades
{
    public class MovimientoDiario
    {
        public DateTime Fecha { get; set; }
        public decimal Ingresos { get; set; }
        public decimal Gastos { get; set; }
        public decimal Diferencia { get; set; }
    }
}