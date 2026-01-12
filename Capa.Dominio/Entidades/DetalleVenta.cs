namespace Capa.Dominio.Entidades
{
    public class DetalleVenta
    {
        public int IdDetalleVenta { get; set; }
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }
        public string CodigoBarras { get; set; }
        public string NombreProducto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal SubTotal { get; set; }

        public DetalleVenta()
        {
            Cantidad = 1;
        }
    }
}