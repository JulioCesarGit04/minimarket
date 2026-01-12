using Microsoft.AspNetCore.Http;
using Capa.Aplicacion.Servicios;
using Capa.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Capa.Presentacion.Controllers
{
    public class LoteController : Controller
    {
        private readonly ServicioLote _servicioLote;
        private readonly ServicioProducto _servicioProducto;

        public LoteController(ServicioLote servicioLote, ServicioProducto servicioProducto)
        {
            _servicioLote = servicioLote;
            _servicioProducto = servicioProducto;
        }

        // Lista de todos los lotes
        public IActionResult Index(string estado, bool soloConStock = false)
        {
            try
            {
                var lotes = _servicioLote.ListarLotesPorProducto(0); // Implementar ListarTodos
                return View(lotes ?? new List<Lote>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View(new List<Lote>());
            }
        }

        // Alertas de vencimiento
        public IActionResult Alertas()
        {
            try
            {
                var lotes = _servicioLote.ObtenerLotesProximosVencerConAnalisis();
                return View(lotes ?? new List<Dictionary<string, object>>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View(new List<Dictionary<string, object>>());
            }
        }

        // Lotes vencidos con stock
        public IActionResult Vencidos()
        {
            try
            {
                var reporte = _servicioLote.GenerarReporteMermas(DateTime.Now.AddMonths(-1), DateTime.Now);
                return View(reporte ?? new Dictionary<string, object>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View(new Dictionary<string, object>());
            }
        }

        // Detalle de un lote específico
        [HttpGet]
        public IActionResult Detalle(int id)
        {
            try
            {
                var detalle = _servicioLote.ObtenerDetalleLote(id);
                if (detalle == null)
                {
                    TempData["Error"] = "Lote no encontrado";
                    return RedirectToAction(nameof(Index));
                }
                return View(detalle);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // API: Reducir lote manualmente
        [HttpPost]
        public JsonResult ReducirLote(int idLote, decimal cantidad, string motivo)
        {
            try
            {
                var resultado = _servicioLote.ReducirLoteManual(idLote, cantidad, motivo);
                return Json(new { success = resultado.EsExitoso, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // API: Marcar lote como vencido
        [HttpPost]
        public JsonResult MarcarVencido(int idLote)
        {
            try
            {
                var resultado = _servicioLote.MarcarLoteVencido(idLote);
                return Json(new { success = resultado.EsExitoso, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // API: Obtener cantidad de alertas (para sidebar)
        [HttpGet]
        public JsonResult ObtenerCantidadAlertas()
        {
            try
            {
                var cantidad = _servicioLote.ObtenerLotesProximosVencerConAnalisis()?.Count ?? 0;
                return Json(new { cantidad });
            }
            catch
            {
                return Json(new { cantidad = 0 });
            }
        }

        // API: Obtener stock por lotes de un producto
        [HttpGet]
        public JsonResult ObtenerStockPorLotes(int idProducto)
        {
            try
            {
                var stock = _servicioLote.ObtenerStockPorLotes(idProducto);
                return Json(new { success = true, data = stock });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }
    }
}