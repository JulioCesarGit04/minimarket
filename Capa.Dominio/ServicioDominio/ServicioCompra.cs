using System;

namespace Capa.Dominio.ServicioDominio
{
    public class ServicioCompra
    {
        public decimal CalcularSubtotalCompra(decimal cantidad, decimal precioCompra)
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero");

            if (precioCompra < 0)
                throw new ArgumentException("El precio de compra no puede ser negativo");

            return Math.Round(cantidad * precioCompra, 2);
        }

        public decimal CalcularTotalCompra(decimal subtotal)
        {
            return Math.Round(subtotal, 2);
        }

        public decimal CalcularCostoPromedio(decimal costoTotal, decimal cantidadTotal)
        {
            if (cantidadTotal <= 0)
                return 0;

            return Math.Round(costoTotal / cantidadTotal, 2);
        }

        public decimal CalcularDescuentoProveedor(decimal subtotal, decimal porcentajeDescuento)
        {
            if (porcentajeDescuento < 0 || porcentajeDescuento > 100)
                throw new ArgumentException("El porcentaje debe estar entre 0 y 100");

            return Math.Round(subtotal * (porcentajeDescuento / 100), 2);
        }

        public decimal AplicarDescuentoProveedor(decimal subtotal, decimal montoDescuento)
        {
            if (montoDescuento < 0)
                throw new ArgumentException("El descuento no puede ser negativo");

            if (montoDescuento > subtotal)
                throw new ArgumentException("El descuento no puede ser mayor al subtotal");

            return Math.Round(subtotal - montoDescuento, 2);
        }

        public decimal CalcularNuevoPrecioCosto(decimal costoAnterior, decimal costoNuevo, decimal stockAnterior, decimal cantidadComprada)
        {
            decimal costoTotalAnterior = costoAnterior * stockAnterior;
            decimal costoTotalNuevo = costoNuevo * cantidadComprada;
            decimal cantidadTotal = stockAnterior + cantidadComprada;

            if (cantidadTotal == 0)
                return costoNuevo;

            return Math.Round((costoTotalAnterior + costoTotalNuevo) / cantidadTotal, 2);
        }

        public bool RequiereAutorizacion(decimal montoCompra, decimal limiteAutorizacion = 1000m)
        {
            return montoCompra > limiteAutorizacion;
        }

        public decimal CalcularImpactoStock(decimal stockActual, decimal cantidadComprada)
        {
            if (stockActual == 0)
                return 100;

            return Math.Round((cantidadComprada / stockActual) * 100, 2);
        }

        public decimal CalcularAhorroCompra(decimal precioRegular, decimal precioOferta, decimal cantidad)
        {
            if (precioOferta >= precioRegular)
                return 0;

            return Math.Round((precioRegular - precioOferta) * cantidad, 2);
        }
    }
}