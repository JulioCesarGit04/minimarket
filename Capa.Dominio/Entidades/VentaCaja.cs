using System;

namespace Capa.Dominio.Entidades
{
    public class VentaCaja
    {
        public int IdVenta { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }
        public string TipoPago { get; set; }
        public int TotalProductos { get; set; }
    }
}