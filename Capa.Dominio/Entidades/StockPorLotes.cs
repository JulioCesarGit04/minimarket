using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Dominio.Entidades
{
    public class StockPorLotes
    {
        public string NombreProducto { get; set; }
        public decimal StockTotal { get; set; }
        public decimal StockEnLotes { get; set; }
        public int TotalLotesActivos { get; set; }
        public List<Lote> Lotes { get; set; }

        public StockPorLotes()
        {
            Lotes = new List<Lote>();
        }

        public bool StockCoincide => Math.Abs(StockTotal - StockEnLotes) < 0.01m;
    }
}
