using System;

namespace Capa.Dominio.Entidades
{
    public class Compra
    {
        public int IdCompra { get; set; }
        public DateTime FechaCompra { get; set; }
        public string Descripcion { get; set; }
        public decimal CostoTotal { get; set; }
        public string Observaciones { get; set; }
        public int TotalProductos { get; set; }

        public Compra()
        {
            FechaCompra = DateTime.Now;
            CostoTotal = 0;
        }
    }
}