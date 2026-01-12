using System;

namespace Capa.Dominio.Entidades
{
    public class VentaProducto
    {
        public DateTime FechaVenta { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Ganancia { get; set; }
    }
}