using System;

namespace Capa.Dominio.Entidades
{
    public class Caja
    {
        public int IdCaja { get; set; }
        public DateTime FechaApertura { get; set; }
        public decimal MontoInicial { get; set; }
        public DateTime? FechaCierre { get; set; }
        public decimal? MontoFinal { get; set; }
        public decimal? TotalVentas { get; set; }
        public decimal? GananciaTotal { get; set; }
        public string Estado { get; set; }

        public Caja()
        {
            FechaApertura = DateTime.Now;
            Estado = "ABIERTA";
        }
    }
}