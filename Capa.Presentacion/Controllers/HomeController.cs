using Capa.Presentacion.Models;
using Capa.Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Capa.Presentacion.Controllers
{
    public class HomeController : Controller
    {
        private readonly ServicioProducto _servicioProducto;
        private readonly ServicioCaja _servicioCaja;
        private readonly ServicioLote _servicioLote;
        private readonly ServicioReporte _servicioReporte;

        public HomeController(
            ServicioProducto servicioProducto,
            ServicioCaja servicioCaja,
            ServicioLote servicioLote,
            ServicioReporte servicioReporte)
        {
            _servicioProducto = servicioProducto;
            _servicioCaja = servicioCaja;
            _servicioLote = servicioLote;
            _servicioReporte = servicioReporte;
        }

        public IActionResult Index()
        {
            try
            {
                // Crear modelo dinámico para la vista
                var modelo = new Dictionary<string, object>
                {
                    // Estado de caja
                    ["EstadoCaja"] = _servicioCaja.ObtenerEstadoCaja(),

                    // Estadísticas de productos
                    ["EstadisticasProductos"] = _servicioProducto.ObtenerEstadisticasGenerales(),

                    // Alertas de stock
                    ["ProductosStockBajo"] = _servicioProducto.ObtenerProductosStockBajo().Take(5),
                    ["ProductosSinStock"] = _servicioProducto.ObtenerProductosSinStock().Take(5),

                    // Alertas de vencimiento
                    ["LotesProximosVencer"] = _servicioLote.ObtenerLotesProximosVencerConAnalisis().Take(5),

                    // Ventas del día
                    ["ReporteHoy"] = ObtenerReporteHoy(),

                    // Métricas rápidas
                    ["Metricas"] = ObtenerMetricasRapidas()
                };

                return View(modelo);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar el dashboard: {ex.Message}";
                return View(new Dictionary<string, object>());
            }
        }

        /// <summary>
        /// Obtiene el reporte de ventas del día actual
        /// </summary>
        private Dictionary<string, object> ObtenerReporteHoy()
        {
            try
            {
                var hoy = DateTime.Now.Date;
                var reporte = _servicioReporte.ReporteVentasDiariasConAnalisis(hoy);

                return new Dictionary<string, object>
                {
                    ["totalVentas"] = reporte.ContainsKey("totalVentas") ? reporte["totalVentas"] : 0m,
                    ["totalGanancias"] = reporte.ContainsKey("totalGanancias") ? reporte["totalGanancias"] : 0m,
                    ["numeroVentas"] = reporte.ContainsKey("numeroVentas") ? reporte["numeroVentas"] : 0,
                    ["ticketPromedio"] = reporte.ContainsKey("ticketPromedio") ? reporte["ticketPromedio"] : 0m
                };
            }
            catch
            {
                return new Dictionary<string, object>
                {
                    ["totalVentas"] = 0m,
                    ["totalGanancias"] = 0m,
                    ["numeroVentas"] = 0,
                    ["ticketPromedio"] = 0m
                };
            }
        }

        /// <summary>
        /// Obtiene métricas rápidas para el dashboard
        /// </summary>
        private Dictionary<string, object> ObtenerMetricasRapidas()
        {
            try
            {
                var estadisticas = _servicioProducto.ObtenerEstadisticasGenerales();

                return new Dictionary<string, object>
                {
                    ["totalProductos"] = estadisticas.ContainsKey("totalProductos") ? estadisticas["totalProductos"] : 0,
                    ["productosStockBajo"] = estadisticas.ContainsKey("productosStockBajo") ? estadisticas["productosStockBajo"] : 0,
                    ["productosSinStock"] = estadisticas.ContainsKey("productosSinStock") ? estadisticas["productosSinStock"] : 0,
                    ["lotesProximosVencer"] = estadisticas.ContainsKey("lotesProximosVencer") ? estadisticas["lotesProximosVencer"] : 0,
                    ["valorInventario"] = estadisticas.ContainsKey("valorInventario") ? estadisticas["valorInventario"] : 0m
                };
            }
            catch
            {
                return new Dictionary<string, object>
                {
                    ["totalProductos"] = 0,
                    ["productosStockBajo"] = 0,
                    ["productosSinStock"] = 0,
                    ["lotesProximosVencer"] = 0,
                    ["valorInventario"] = 0m
                };
            }
        }

        /// <summary>
        /// API para obtener alertas en tiempo real (usado por el sidebar)
        /// </summary>
        [HttpGet]
        public JsonResult ObtenerAlertas()
        {
            try
            {
                var alertas = new
                {
                    stockBajo = _servicioProducto.ObtenerProductosStockBajo().Count,
                    vencimientos = _servicioLote.ObtenerLotesProximosVencerConAnalisis().Count,
                    sinStock = _servicioProducto.ObtenerProductosSinStock().Count
                };

                return Json(alertas);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}