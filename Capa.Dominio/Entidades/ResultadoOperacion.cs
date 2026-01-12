namespace Capa.Dominio.Entidades
{
    public class ResultadoOperacion
    {
        public int Id { get; set; }
        public string Mensaje { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal MontoVuelto { get; set; }
        public string NumeroBoleta { get; set; }

        public bool EsExitoso => Id > 0;
        public bool EsError => Id < 0;
    }
}