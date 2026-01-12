using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Dominio.Entidades
{
    public class LoteDetalle
    {
        // Información del lote
        public int IdLote { get; set; }
        public string NumeroLote { get; set; }
        public int IdProducto { get; set; }
        public string CodigoBarras { get; set; }
        public string NombreProducto { get; set; }
        public string NombreCategoria { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal CantidadInicial { get; set; }
        public decimal CantidadActual { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Estado { get; set; }
        public int DiasParaVencer { get; set; }
        public string EstadoVencimiento { get; set; }

        // Movimientos del lote
        public List<MovimientoLote> Movimientos { get; set; }

        public LoteDetalle()
        {
            Movimientos = new List<MovimientoLote>();
        }
    }
}
