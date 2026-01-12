namespace Capa.Dominio.Entidades
{
    public class CompraConLote
    {
        public int IdCompra { get; set; }
        public int IdProducto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioCompra { get; set; }
        public DateTime? FechaVencimiento { get; set; }

        // Propiedades adicionales
        public string NombreProducto { get; set; }
        public string CodigoBarras { get; set; }
        public decimal SubTotal => Math.Round(Cantidad * PrecioCompra, 2);
        public bool RequiereLote => FechaVencimiento.HasValue;
    }
}