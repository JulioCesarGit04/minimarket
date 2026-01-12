using System.Collections.Generic;

namespace Capa.Dominio.Entidades
{
    public class ReporteProducto
    {
        public int IdProducto { get; set; }
        public string CodigoBarras { get; set; }
        public string NombreProducto { get; set; }
        public string NombreCategoria { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal StockActual { get; set; }
        public decimal TotalVendido { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalGanancia { get; set; }
        public int NumeroVentas { get; set; }
        public List<VentaProducto> VentasProducto { get; set; }

        public ReporteProducto()
        {
            VentasProducto = new List<VentaProducto>();
        }
    }
}