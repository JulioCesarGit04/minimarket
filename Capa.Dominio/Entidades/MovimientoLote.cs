using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Dominio.Entidades
{
    public class MovimientoLote
    {
        public int IdMovimiento { get; set; }
        public int IdLote { get; set; }
        public int? IdDetalleVenta { get; set; }
        public int? IdDetalleCompra { get; set; }
        public string TipoMovimiento { get; set; } // ENTRADA, SALIDA
        public decimal Cantidad { get; set; }
        public DateTime FechaMovimiento { get; set; }

        // Propiedades adicionales para mostrar información relacionada
        public int? IdVenta { get; set; }
        public DateTime? FechaVenta { get; set; }
        public int? IdCompra { get; set; }
        public DateTime? FechaCompra { get; set; }

        public MovimientoLote()
        {
            FechaMovimiento = DateTime.Now;
        }

        public bool EsEntrada => TipoMovimiento == "ENTRADA";
        public bool EsSalida => TipoMovimiento == "SALIDA";
    }
}
