using System.Collections.Generic;

namespace Capa.Dominio.Entidades
{
    public class VentaDetalle
    {
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public List<DetalleVenta> Productos { get; set; }

        public VentaDetalle()
        {
            Productos = new List<DetalleVenta>();
        }
    }
}