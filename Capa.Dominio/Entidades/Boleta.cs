using System;

namespace Capa.Dominio.Entidades
{
    public class Boleta
    {
        public int IdBoleta { get; set; }
        public int IdVenta { get; set; }
        public string NumeroBoleta { get; set; }
        public string NombreMinimarket { get; set; }
        public string DireccionMinimarket { get; set; }
        public string NombreCliente { get; set; }
        public string DNICliente { get; set; }
        public DateTime FechaEmision { get; set; }
        public decimal Total { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal MontoVuelto { get; set; }
        public string MensajeAgradecimiento { get; set; }
        public string TipoComprobante { get; set; }
        public string EstadoDeclaracion { get; set; }
        public DateTime? FechaDeclaracion { get; set; }

        public Boleta()
        {
            FechaEmision = DateTime.Now;
            TipoComprobante = "NOTA_VENTA";
            EstadoDeclaracion = "NO_APLICA";
        }
    }
}