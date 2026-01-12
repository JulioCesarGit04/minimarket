// Capa.Presentacion/Models/ViewModels/DashboardViewModel.cs
namespace Capa.Presentacion.Models.ViewModels
{
    public class DashboardViewModel
    {
        public EstadoCajaViewModel EstadoCaja { get; set; }
        public EstadisticasViewModel Estadisticas { get; set; }
        public List<ProductoAlertaViewModel> ProductosStockBajo { get; set; }
        public List<ProductoAlertaViewModel> ProductosSinStock { get; set; }
        public List<LoteAlertaViewModel> LotesProximosVencer { get; set; }
        public ReporteHoyViewModel ReporteHoy { get; set; }
        public MetricasRapidasViewModel Metricas { get; set; }
    }

    public class EstadoCajaViewModel
    {
        public bool HayCajaAbierta { get; set; }
        public int? IdCaja { get; set; }
        public decimal MontoInicial { get; set; }
        public DateTime? FechaApertura { get; set; }
        public double HorasAbiertas { get; set; }
        public string Estado { get; set; }
    }

    public class MetricasRapidasViewModel
    {
        public int TotalProductos { get; set; }
        public int ProductosStockBajo { get; set; }
        public int ProductosSinStock { get; set; }
        public int LotesProximosVencer { get; set; }
        public decimal ValorInventario { get; set; }
    }

    public class ReporteHoyViewModel
    {
        public decimal TotalVentas { get; set; }
        public decimal TotalGanancias { get; set; }
        public int NumeroVentas { get; set; }
        public decimal TicketPromedio { get; set; }
    }

    public class ProductoAlertaViewModel
    {
        public int IdProducto { get; set; }
        public string CodigoBarras { get; set; }
        public string NombreProducto { get; set; }
        public string NombreCategoria { get; set; }
        public decimal StockActual { get; set; }
        public decimal StockMinimo { get; set; }
        public decimal CantidadFaltante { get; set; }
    }

    public class LoteAlertaViewModel
    {
        public int IdLote { get; set; }
        public string NumeroLote { get; set; }
        public string NombreProducto { get; set; }
        public string NombreCategoria { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int DiasParaVencer { get; set; }
        public decimal CantidadActual { get; set; }
        public string EstadoVencimiento { get; set; }
        public string NivelAlerta { get; set; }
        public string SugerenciaAccion { get; set; }
    }

    public class EstadisticasViewModel
    {
        public int TotalProductos { get; set; }
        public int ProductosStockBajo { get; set; }
        public int ProductosSinStock { get; set; }
        public int LotesProximosVencer { get; set; }
        public decimal ValorInventario { get; set; }
    }
}