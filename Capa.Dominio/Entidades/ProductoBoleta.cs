namespace Capa.Dominio.Entidades
{
    public class ProductoBoleta
    {
        public string NombreProducto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }
    }
}