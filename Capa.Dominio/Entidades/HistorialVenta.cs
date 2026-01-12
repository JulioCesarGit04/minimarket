using System;

namespace Capa.Dominio.Entidades
{
    public class HistorialVenta
    {
        public int IdVenta { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }
        public string TipoPago { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal MontoVuelto { get; set; }
        public int TotalProductos { get; set; }
        public decimal TotalUnidades { get; set; }
    }
}