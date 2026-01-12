namespace Capa.Dominio.Entidades
{
    public class ConfiguracionSistema
    {
        public int IdConfiguracion { get; set; }
        public string NombreMinimarket { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string MensajeAgradecimiento { get; set; }
        public int DiasAlertaVencimiento { get; set; }

        public ConfiguracionSistema()
        {
            DiasAlertaVencimiento = 7;
        }
    }
}