using System;

namespace Capa.Dominio.Entidades
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdCaja { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal MontoVuelto { get; set; }
        public string TipoPago { get; set; }
        public string Estado { get; set; }
        public string TipoComprobante { get; set; }
        public string DNICliente { get; set; }
        public string NombreCliente { get; set; }
        public bool EsDeclarable { get; set; }

        public Venta()
        {
            FechaVenta = DateTime.Now;
            Estado = "EN PROCESO";
            TipoComprobante = "NOTA_VENTA";
            TipoPago = "Contado";
            EsDeclarable = false;
        }
    }
}