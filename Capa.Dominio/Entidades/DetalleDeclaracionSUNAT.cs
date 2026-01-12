using System;
using System.Collections.Generic;

namespace Capa.Dominio.Entidades
{
    public class DetalleDeclaracionSUNAT
    {
        public int IdDeclaracion { get; set; }
        public string Periodo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal TotalVentas { get; set; }
        public int TotalBoletasEmitidas { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaDeclaracion { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaCreacion { get; set; }
        public List<BoletaDeclaracion> Boletas { get; set; }

        public DetalleDeclaracionSUNAT()
        {
            Boletas = new List<BoletaDeclaracion>();
        }
    }
}