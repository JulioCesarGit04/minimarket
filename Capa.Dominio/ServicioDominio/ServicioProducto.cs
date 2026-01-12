using System;

namespace Capa.Dominio.ServicioDominio
{
    public class ServicioProducto
    {
        public decimal CalcularMargenGanancia(decimal precioCompra, decimal precioVenta)
        {
            if (precioCompra <= 0)
                return 0;

            return Math.Round(((precioVenta - precioCompra) / precioCompra) * 100, 2);
        }

        public decimal CalcularPrecioVentaSugerido(decimal precioCompra, decimal porcentajeMargen)
        {
            if (precioCompra <= 0 || porcentajeMargen < 0)
                throw new ArgumentException("Los valores deben ser mayores a cero");

            return Math.Round(precioCompra * (1 + (porcentajeMargen / 100)), 2);
        }

        public decimal CalcularGananciaUnitaria(decimal precioVenta, decimal precioCompra)
        {
            return Math.Round(precioVenta - precioCompra, 2);
        }

        public bool EsRentable(decimal precioVenta, decimal precioCompra)
        {
            return precioVenta > precioCompra;
        }

        public decimal CalcularPrecioConImpuesto(decimal precio, decimal porcentajeImpuesto = 18m)
        {
            if (precio < 0)
                throw new ArgumentException("El precio no puede ser negativo");

            return Math.Round(precio * (1 + (porcentajeImpuesto / 100)), 2);
        }

        public decimal CalcularPrecioSinImpuesto(decimal precioConImpuesto, decimal porcentajeImpuesto = 18m)
        {
            if (precioConImpuesto < 0)
                throw new ArgumentException("El precio no puede ser negativo");

            return Math.Round(precioConImpuesto / (1 + (porcentajeImpuesto / 100)), 2);
        }

        public decimal CalcularValorInventario(decimal stockActual, decimal precioCompra)
        {
            return Math.Round(stockActual * precioCompra, 2);
        }

        public decimal CalcularRotacionInventario(decimal ventasPeriodo, decimal inventarioPromedio)
        {
            if (inventarioPromedio <= 0)
                return 0;

            return Math.Round(ventasPeriodo / inventarioPromedio, 2);
        }

        public int CalcularDiasInventario(decimal inventarioPromedio, decimal costoVentasDiarias)
        {
            if (costoVentasDiarias <= 0)
                return 0;

            return (int)Math.Ceiling(inventarioPromedio / costoVentasDiarias);
        }

        public bool RequiereActualizacionPrecio(decimal precioActual, decimal precioCompraActual, decimal margenMinimo = 20m)
        {
            decimal margen = CalcularMargenGanancia(precioCompraActual, precioActual);
            return margen < margenMinimo;
        }
    }
}