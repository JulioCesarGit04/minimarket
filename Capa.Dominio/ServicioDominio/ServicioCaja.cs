using System;

namespace Capa.Dominio.ServicioDominio
{
    public class ServicioCaja
    {
        public decimal CalcularMontoFinal(decimal montoInicial, decimal totalVentas)
        {
            return Math.Round(montoInicial + totalVentas, 2);
        }

        public decimal CalcularGananciaTotal(decimal totalIngresos, decimal totalCostos)
        {
            return Math.Round(totalIngresos - totalCostos, 2);
        }

        public bool ValidarMontoApertura(decimal monto, decimal montoMinimo = 0)
        {
            return monto >= montoMinimo;
        }

        public decimal CalcularDiferencia(decimal montoEsperado, decimal montoReal)
        {
            return Math.Round(montoReal - montoEsperado, 2);
        }

        public bool TieneDiferencia(decimal montoEsperado, decimal montoReal, decimal tolerancia = 0.01m)
        {
            decimal diferencia = Math.Abs(montoEsperado - montoReal);
            return diferencia > tolerancia;
        }

        public string DeterminarTipoDiferencia(decimal diferencia)
        {
            if (diferencia > 0)
                return "SOBRANTE";

            if (diferencia < 0)
                return "FALTANTE";

            return "CUADRADO";
        }

        public decimal CalcularPromedioVentas(decimal totalVentas, int numeroVentas)
        {
            if (numeroVentas <= 0)
                return 0;

            return Math.Round(totalVentas / numeroVentas, 2);
        }

        public decimal CalcularPorcentajeGanancia(decimal gananciaTotal, decimal totalVentas)
        {
            if (totalVentas <= 0)
                return 0;

            return Math.Round((gananciaTotal / totalVentas) * 100, 2);
        }

        public bool RequiereArqueo(decimal diferencia, decimal tolerancia = 5m)
        {
            return Math.Abs(diferencia) > tolerancia;
        }

        public decimal CalcularEfectivo(decimal totalVentas, decimal ventasBilleteraDigital)
        {
            return Math.Round(totalVentas - ventasBilleteraDigital, 2);
        }

        public bool ValidarCierreCaja(decimal montoEsperado, decimal montoContado, decimal margenError = 0.50m)
        {
            decimal diferencia = Math.Abs(montoEsperado - montoContado);
            return diferencia <= margenError;
        }
    }
}