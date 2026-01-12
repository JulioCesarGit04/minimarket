using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Dominio.Entidades
{
    public class ResultadoReduccionLote
    {
        public int Resultado { get; set; }
        public string Mensaje { get; set; }
        public decimal CantidadReducida { get; set; }
        public decimal CantidadRestante { get; set; }

        public bool EsExitoso => Resultado > 0;
        public bool EsError => Resultado < 0;
    }
}
