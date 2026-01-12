using System;

namespace Capa.Dominio.ServicioDominio
{
    public class ServicioLote
    {
        public decimal CalcularPorcentajeConsumo(decimal cantidadInicial, decimal cantidadActual)
        {
            if (cantidadInicial <= 0)
                return 0;

            return Math.Round(((cantidadInicial - cantidadActual) / cantidadInicial) * 100, 2);
        }

        public decimal CalcularCantidadConsumida(decimal cantidadInicial, decimal cantidadActual)
        {
            if (cantidadActual > cantidadInicial)
                throw new ArgumentException("La cantidad actual no puede ser mayor a la cantidad inicial");

            return Math.Round(cantidadInicial - cantidadActual, 2);
        }

        public bool LoteAgotado(decimal cantidadActual)
        {
            return cantidadActual == 0;
        }

        public bool LoteDisponible(decimal cantidadActual)
        {
            return cantidadActual > 0;
        }

        public string DeterminarEstadoLote(decimal cantidadActual, DateTime fechaVencimiento)
        {
            if (fechaVencimiento.Date < DateTime.Now.Date)
                return "VENCIDO";

            if (cantidadActual == 0)
                return "AGOTADO";

            return "ACTIVO";
        }

        public decimal CalcularCantidadAReducir(decimal cantidadActual, decimal cantidadSalida)
        {
            if (cantidadSalida <= 0)
                throw new ArgumentException("La cantidad de salida debe ser mayor a cero");

            if (cantidadSalida > cantidadActual)
                throw new ArgumentException("No hay suficiente cantidad en el lote");

            return Math.Round(cantidadActual - cantidadSalida, 2);
        }

        public bool PuedeReducirse(decimal cantidadActual, decimal cantidadAReducir)
        {
            return cantidadActual >= cantidadAReducir && cantidadAReducir > 0;
        }

        public decimal CalcularDiasPromedio(DateTime fechaIngreso, decimal cantidadInicial, decimal cantidadActual)
        {
            int diasTranscurridos = (DateTime.Now.Date - fechaIngreso.Date).Days;

            if (diasTranscurridos <= 0 || cantidadInicial <= 0)
                return 0;

            decimal cantidadConsumida = cantidadInicial - cantidadActual;

            if (cantidadConsumida <= 0)
                return 0;

            return Math.Round(diasTranscurridos / cantidadConsumida, 2);
        }

        public DateTime CalcularFechaEstimadaAgotamiento(DateTime fechaIngreso, decimal cantidadInicial, decimal cantidadActual)
        {
            decimal diasPromedio = CalcularDiasPromedio(fechaIngreso, cantidadInicial, cantidadActual);

            if (diasPromedio == 0 || cantidadActual == 0)
                return DateTime.Now;

            int diasRestantes = (int)Math.Ceiling(cantidadActual * diasPromedio);
            return DateTime.Now.AddDays(diasRestantes);
        }

        public bool LoteCritico(decimal cantidadActual, decimal porcentajeMinimo = 20m)
        {
            return cantidadActual <= porcentajeMinimo;
        }
    }
}