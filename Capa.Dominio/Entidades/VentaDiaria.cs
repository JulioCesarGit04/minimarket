using System;

namespace Capa.Dominio.Entidades
{
    public class VentaDiaria
    {
        public int IdVenta { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }
        public string TipoPago { get; set; }
        public int TotalProductos { get; set; }
        public decimal Costo { get; set; }
        public decimal Ganancia { get; set; }
    }
}