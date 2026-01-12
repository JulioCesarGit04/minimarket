using System;

namespace Capa.Dominio.ServicioDominio
{
    public class ServicioVencimiento
    {
        private const int DIAS_ALERTA_PREDETERMINADO = 7;

        public bool EstaVencido(DateTime fechaVencimiento)
        {
            return fechaVencimiento.Date < DateTime.Now.Date;
        }

        public bool EstaProximoAVencer(DateTime fechaVencimiento, int diasAlerta)
        {
            int diasRestantes = CalcularDiasParaVencer(fechaVencimiento);
            return diasRestantes >= 0 && diasRestantes <= diasAlerta;
        }

        public int CalcularDiasParaVencer(DateTime fechaVencimiento)
        {
            return (fechaVencimiento.Date - DateTime.Now.Date).Days;
        }

        public string DeterminarEstadoVencimiento(DateTime? fechaVencimiento, int diasAlerta = DIAS_ALERTA_PREDETERMINADO)
        {
            if (fechaVencimiento == null)
                return "N/A";

            if (EstaVencido(fechaVencimiento.Value))
                return "VENCIDO";

            if (EstaProximoAVencer(fechaVencimiento.Value, diasAlerta))
                return "PRÓXIMO A VENCER";

            return "VIGENTE";
        }

        public bool PuedeVenderse(DateTime? fechaVencimiento)
        {
            if (fechaVencimiento == null)
                return true;

            return !EstaVencido(fechaVencimiento.Value);
        }

        public int CalcularDiasVencido(DateTime fechaVencimiento)
        {
            if (!EstaVencido(fechaVencimiento))
                return 0;

            return Math.Abs((fechaVencimiento.Date - DateTime.Now.Date).Days);
        }

        public DateTime CalcularFechaAlerta(DateTime fechaVencimiento, int diasAlerta)
        {
            return fechaVencimiento.AddDays(-diasAlerta);
        }

        public bool DebeGenerarAlerta(DateTime fechaVencimiento, int diasAlerta = DIAS_ALERTA_PREDETERMINADO)
        {
            return EstaProximoAVencer(fechaVencimiento, diasAlerta) || EstaVencido(fechaVencimiento);
        }

        public string ObtenerNivelAlerta(DateTime fechaVencimiento, int diasAlerta = DIAS_ALERTA_PREDETERMINADO)
        {
            if (EstaVencido(fechaVencimiento))
                return "CRITICA";

            int diasRestantes = CalcularDiasParaVencer(fechaVencimiento);

            if (diasRestantes <= diasAlerta / 3)
                return "ALTA";

            if (diasRestantes <= diasAlerta)
                return "MEDIA";

            return "NORMAL";
        }
    }
}