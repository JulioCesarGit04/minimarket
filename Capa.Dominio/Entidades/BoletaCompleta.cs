using System;
using System.Collections.Generic;

namespace Capa.Dominio.Entidades
{
    public class BoletaCompleta
    {
        public int IdBoleta { get; set; }
        public string NumeroBoleta { get; set; }
        public string NombreMinimarket { get; set; }
        public string DireccionMinimarket { get; set; }
        public string NombreCliente { get; set; }
        public DateTime FechaEmision { get; set; }
        public decimal Total { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal MontoVuelto { get; set; }
        public string MensajeAgradecimiento { get; set; }
        public string TipoPago { get; set; }
        public List<ProductoBoleta> Productos { get; set; }

        public BoletaCompleta()
        {
            Productos = new List<ProductoBoleta>();
        }
    }
}