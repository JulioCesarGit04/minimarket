namespace Capa.Dominio.Entidades
{
    public class ResultadoDeclaracion
    {
        public int IdDeclaracion { get; set; }
        public int TotalBoletas { get; set; }
        public decimal TotalVentas { get; set; }
        public string Mensaje { get; set; }

        public bool EsExitoso => IdDeclaracion > 0;
    }
}