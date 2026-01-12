using System;
using System.Collections.Generic;

namespace Capa.Dominio.Entidades
{
    public class CompraDetalle
    {
        public int IdCompra { get; set; }
        public DateTime FechaCompra { get; set; }
        public string Descripcion { get; set; }
        public decimal CostoTotal { get; set; }
        public string Observaciones { get; set; }
        public List<DetalleCompra> Productos { get; set; }

        public CompraDetalle()
        {
            Productos = new List<DetalleCompra>();
        }
    }
}