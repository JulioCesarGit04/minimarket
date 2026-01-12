using System;

namespace Capa.Dominio.ServicioDominio
{
    public class ServicioReporte
    {
        public decimal CalcularPromedioVentasDiarias(decimal totalVentas, int numeroDias)
        {
            if (numeroDias <= 0)
                return 0;

            return Math.Round(totalVentas / numeroDias, 2);
        }

        public decimal CalcularTasaCrecimiento(decimal valorActual, decimal valorAnterior)
        {
            if (valorAnterior == 0)
                return valorActual > 0 ? 100 : 0;

            return Math.Round(((valorActual - valorAnterior) / valorAnterior) * 100, 2);
        }

        public decimal CalcularMargenOperativo(decimal ganancia, decimal totalVentas)
        {
            if (totalVentas == 0)
                return 0;

            return Math.Round((ganancia / totalVentas) * 100, 2);
        }

        public decimal CalcularPuntoEquilibrio(decimal costosOperativos, decimal margenContribucion)
        {
            if (margenContribucion == 0)
                return 0;

            return Math.Round(costosOperativos / margenContribucion, 2);
        }

        public decimal CalcularRetornoInversion(decimal ganancia, decimal inversion)
        {
            if (inversion == 0)
                return 0;

            return Math.Round((ganancia / inversion) * 100, 2);
        }

        public decimal CalcularParticipacionCategoria(decimal ventasCategoria, decimal ventasTotales)
        {
            if (ventasTotales == 0)
                return 0;

            return Math.Round((ventasCategoria / ventasTotales) * 100, 2);
        }

        public decimal CalcularTicketPromedio(decimal totalVentas, int numeroTransacciones)
        {
            if (numeroTransacciones == 0)
                return 0;

            return Math.Round(totalVentas / numeroTransacciones, 2);
        }

        public decimal CalcularConversionVentas(int ventasRealizadas, int visitasTotales)
        {
            if (visitasTotales == 0)
                return 0;

            return Math.Round(((decimal)ventasRealizadas / visitasTotales) * 100, 2);
        }

        public string DeterminarTendencia(decimal valorActual, decimal valorAnterior, decimal margenNeutral = 5m)
        {
            decimal crecimiento = CalcularTasaCrecimiento(valorActual, valorAnterior);

            if (Math.Abs(crecimiento) <= margenNeutral)
                return "ESTABLE";

            if (crecimiento > 0)
                return "CRECIMIENTO";

            return "DECRECIMIENTO";
        }

        public decimal CalcularVariacion(decimal valorActual, decimal valorEsperado)
        {
            return Math.Round(valorActual - valorEsperado, 2);
        }

        public decimal CalcularPorcentajeVariacion(decimal valorActual, decimal valorEsperado)
        {
            if (valorEsperado == 0)
                return 0;

            return Math.Round(((valorActual - valorEsperado) / valorEsperado) * 100, 2);
        }
    }
}