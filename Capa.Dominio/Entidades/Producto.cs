using System;

namespace Capa.Dominio.Entidades
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string CodigoBarras { get; set; }
        public string NombreProducto { get; set; }
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; }
        public string UnidadMedida { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal StockActual { get; set; }
        public decimal StockMinimo { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }

        // Propiedades adicionales calculadas
        public string EstadoStock { get; set; }
        public string EstadoVencimiento { get; set; }
        public decimal CantidadFaltante { get; set; }
        public bool TieneLotesVencidos { get; set; }
        public DateTime? ProximoVencimiento { get; set; }

        public Producto()
        {
            Estado = true;
            FechaCreacion = DateTime.Now;
            StockActual = 0;
            StockMinimo = 0;
        }
    }
}