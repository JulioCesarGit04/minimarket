using Microsoft.AspNetCore.Http;
using Capa.Dominio.Entidades;
using Capa.Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Capa.Presentacion.Controllers
{
    public class ReporteController : Controller
    {
        private readonly ServicioReporte _servicioReporte;

        public ReporteController(ServicioReporte servicioReporte)
        {
            _servicioReporte = servicioReporte;
        }

        // Menú principal de reportes
        public IActionResult Index()
        {
            return View();
        }

        // Reporte de ventas (diario, semanal, mensual)
        public IActionResult Ventas(string periodo = "diario", DateTime? fecha = null, int? anio = null, int? mes = null)
        {
            try
            {
                object reporte = null;

                switch (periodo.ToLower())
                {
                    case "diario":
                        var fechaDiario = fecha ?? DateTime.Now.Date;
                        reporte = _servicioReporte.ReporteVentasDiariasConAnalisis(fechaDiario);
                        ViewBag.Fecha = fechaDiario;
                        break;

                    case "semanal":
                        var fechaSemanal = fecha ?? DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek).Date;
                        reporte = _servicioReporte.ReporteVentasSemanales(fechaSemanal);
                        ViewBag.FechaInicio = fechaSemanal;
                        break;

                    case "mensual":
                        var anioMensual = anio ?? DateTime.Now.Year;
                        var mesMensual = mes ?? DateTime.Now.Month;
                        reporte = _servicioReporte.ReporteVentasMensuales(anioMensual, mesMensual);
                        ViewBag.Anio = anioMensual;
                        ViewBag.Mes = mesMensual;
                        break;
                }

                ViewBag.Periodo = periodo;
                return View(reporte);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // Productos más vendidos
        public IActionResult ProductosMasVendidos(DateTime? fechaInicio, DateTime? fechaFin, int top = 10)
        {
            try
            {
                fechaInicio ??= DateTime.Now.AddMonths(-1).Date;
                fechaFin ??= DateTime.Now.Date;

                var productos = _servicioReporte.ObtenerProductosMasVendidos(fechaInicio, fechaFin, top);

                ViewBag.FechaInicio = fechaInicio.Value;
                ViewBag.FechaFin = fechaFin.Value;
                ViewBag.Top = top;

                return View(productos);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // Reporte de ganancias
        public IActionResult Ganancias(DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                fechaInicio ??= DateTime.Now.AddMonths(-1).Date;
                fechaFin ??= DateTime.Now.Date;

                var reporte = _servicioReporte.ReporteIngresosGastos(fechaInicio.Value, fechaFin.Value);

                ViewBag.FechaInicio = fechaInicio.Value;
                ViewBag.FechaFin = fechaFin.Value;

                return View(reporte);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // Reporte de stock bajo
        public IActionResult StockBajo()
        {
            return RedirectToAction("StockBajo", "Almacen");
        }

        // Ingresos vs Gastos
        public IActionResult IngresosGastos(DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                fechaInicio ??= DateTime.Now.AddMonths(-1).Date;
                fechaFin ??= DateTime.Now.Date;

                var reporte = _servicioReporte.ReporteIngresosGastos(fechaInicio.Value, fechaFin.Value);

                ViewBag.FechaInicio = fechaInicio.Value;
                ViewBag.FechaFin = fechaFin.Value;

                return View(reporte);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // API: Generar dashboard con métricas
        [HttpGet]
        public JsonResult ObtenerDashboard(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var dashboard = _servicioReporte.GenerarDashboard(fechaInicio, fechaFin);
                return Json(new { success = true, data = dashboard });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }
    }
}
