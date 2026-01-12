using System;

namespace Capa.Dominio.ServicioDominio
{
    public class ServicioVenta
    {
        public decimal CalcularSubtotalProducto(decimal cantidad, decimal precioUnitario)
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero");

            if (precioUnitario < 0)
                throw new ArgumentException("El precio unitario no puede ser negativo");

            return Math.Round(cantidad * precioUnitario, 2);
        }

        public decimal CalcularTotalVenta(decimal subtotal)
        {
            return Math.Round(subtotal, 2);
        }

        public decimal CalcularVuelto(decimal total, decimal montoPagado)
        {
            if (montoPagado < total)
                throw new ArgumentException("El monto pagado no cubre el total de la venta");

            return Math.Round(montoPagado - total, 2);
        }

        public bool ValidarPagoSuficiente(decimal total, decimal montoPagado)
        {
            return montoPagado >= total;
        }

        public decimal CalcularGananciaProducto(decimal precioVenta, decimal precioCompra, decimal cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero");

            decimal gananciaUnitaria = precioVenta - precioCompra;
            return Math.Round(gananciaUnitaria * cantidad, 2);
        }

        public decimal CalcularGananciaTotal(decimal totalVentas, decimal totalCostos)
        {
            return Math.Round(totalVentas - totalCostos, 2);
        }

        public decimal CalcularPorcentajeGanancia(decimal precioCompra, decimal precioVenta)
        {
            if (precioCompra <= 0)
                return 0;

            return Math.Round(((precioVenta - precioCompra) / precioCompra) * 100, 2);
        }

        public bool EsVentaValida(decimal total)
        {
            return total > 0;
        }

        public string DeterminarTipoPago(string tipoPago)
        {
            string tipo = tipoPago?.Trim().ToUpper() ?? "";

            if (tipo.Contains("EFECTIVO") || tipo.Contains("CONTADO"))
                return "Contado";

            if (tipo.Contains("BILLETERA") || tipo.Contains("DIGITAL") || tipo.Contains("YAPE") || tipo.Contains("PLIN"))
                return "Billetera Digital";

            return "Contado"; // Por defecto
        }
    }
}