using System;

namespace Capa.Dominio.ServicioDominio
{
    public class ServicioStock
    {
        public bool TieneStockSuficiente(decimal stockActual, decimal cantidadRequerida)
        {
            return stockActual >= cantidadRequerida;
        }

        public bool EsStockBajo(decimal stockActual, decimal stockMinimo)
        {
            return stockActual <= stockMinimo && stockActual > 0;
        }

        public bool EsStockCero(decimal stockActual)
        {
            return stockActual == 0;
        }

        public decimal CalcularCantidadFaltante(decimal stockActual, decimal stockMinimo)
        {
            if (stockActual >= stockMinimo)
                return 0;

            return Math.Round(stockMinimo - stockActual, 2);
        }

        public decimal CalcularPorcentajeStock(decimal stockActual, decimal stockMinimo)
        {
            if (stockMinimo <= 0)
                return 100;

            return Math.Round((stockActual / stockMinimo) * 100, 2);
        }

        public string DeterminarEstadoStock(decimal stockActual, decimal stockMinimo)
        {
            if (stockActual == 0)
                return "SIN STOCK";

            if (stockActual <= stockMinimo)
                return "STOCK BAJO";

            return "DISPONIBLE";
        }

        public decimal CalcularStockDespuesDeVenta(decimal stockActual, decimal cantidadVendida)
        {
            if (cantidadVendida < 0)
                throw new ArgumentException("La cantidad vendida no puede ser negativa");

            if (cantidadVendida > stockActual)
                throw new ArgumentException("No hay stock suficiente para la venta");

            return Math.Round(stockActual - cantidadVendida, 2);
        }

        public decimal CalcularStockDespuesDeCompra(decimal stockActual, decimal cantidadComprada)
        {
            if (cantidadComprada <= 0)
                throw new ArgumentException("La cantidad comprada debe ser mayor a cero");

            return Math.Round(stockActual + cantidadComprada, 2);
        }

        public bool RequiereReposicion(decimal stockActual, decimal stockMinimo, decimal margenSeguridad = 1.5m)
        {
            decimal nivelReposicion = stockMinimo * margenSeguridad;
            return stockActual <= nivelReposicion;
        }

        public decimal CalcularCantidadOptima(decimal stockMinimo, decimal factorSeguridad = 2m)
        {
            return Math.Round(stockMinimo * factorSeguridad, 2);
        }
    }
}