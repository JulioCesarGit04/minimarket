using System;
using System.Collections.Generic;

namespace Capa.Dominio.Entidades
{
    public class ReporteDiaCaja
    {
        public int IdCaja { get; set; }
        public DateTime FechaApertura { get; set; }
        public decimal MontoInicial { get; set; }
        public DateTime? FechaCierre { get; set; }
        public decimal? MontoFinal { get; set; }
        public decimal? TotalVentas { get; set; }
        public decimal? GananciaTotal { get; set; }
        public string Estado { get; set; }
        public List<VentaCaja> VentasDia { get; set; }
        public List<ResumenTipoPago> ResumenPorTipoPago { get; set; }

        public ReporteDiaCaja()
        {
            VentasDia = new List<VentaCaja>();
            ResumenPorTipoPago = new List<ResumenTipoPago>();
        }
    }
}