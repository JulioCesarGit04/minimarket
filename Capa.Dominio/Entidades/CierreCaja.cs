namespace Capa.Dominio.Entidades
{
    public class CierreCaja
    {
        public int IdCaja { get; set; }
        public decimal MontoInicial { get; set; }
        public decimal TotalVentas { get; set; }
        public decimal GananciaTotal { get; set; }
        public decimal MontoFinal { get; set; }
        public string Mensaje { get; set; }
    }
}