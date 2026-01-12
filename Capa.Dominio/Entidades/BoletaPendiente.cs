using System;

namespace Capa.Dominio.Entidades
{
    public class BoletaPendiente
    {
        public int IdBoleta { get; set; }
        public string NumeroBoleta { get; set; }
        public DateTime FechaEmision { get; set; }
        public string DNICliente { get; set; }
        public string NombreCliente { get; set; }
        public decimal Total { get; set; }
        public string EstadoDeclaracion { get; set; }
        public string Periodo { get; set; }
    }
}