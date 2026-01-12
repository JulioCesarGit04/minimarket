using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Dominio.Entidades
{
    public class Lote
    {
        public int IdLote { get; set; }
        public int IdProducto { get; set; }
        public string NumeroLote { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal CantidadInicial { get; set; }
        public decimal CantidadActual { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Estado { get; set; } // ACTIVO, AGOTADO, VENCIDO

        // Propiedades adicionales (calculadas o de relación)
        public string NombreProducto { get; set; }
        public string CodigoBarras { get; set; }
        public string NombreCategoria { get; set; }
        public int DiasParaVencer { get; set; }
        public string EstadoVencimiento { get; set; } // VIGENTE, PRÓXIMO A VENCER, VENCIDO

        public Lote()
        {
            FechaIngreso = DateTime.Now;
            Estado = "ACTIVO";
        }

        // Propiedades calculadas útiles
        public bool EstaVencido => FechaVencimiento < DateTime.Today;
        public bool EstaAgotado => CantidadActual == 0;
        public bool TieneStock => CantidadActual > 0;
        public decimal PorcentajeConsumido => CantidadInicial > 0
            ? ((CantidadInicial - CantidadActual) / CantidadInicial) * 100
            : 0;
    }
}
