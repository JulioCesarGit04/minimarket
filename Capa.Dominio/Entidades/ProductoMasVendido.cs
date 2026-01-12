namespace Capa.Dominio.Entidades
{
    public class ProductoMasVendido
    {
        public int IdProducto { get; set; }
        public string CodigoBarras { get; set; }
        public string NombreProducto { get; set; }
        public string NombreCategoria { get; set; }
        public decimal CantidadVendida { get; set; }
        public decimal TotalVentas { get; set; }
        public int NumeroVentas { get; set; }
        public decimal GananciaGenerada { get; set; }
    }
}