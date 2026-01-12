using Capa.Dominio.Entidades;
using Capa.Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Capa.Presentacion.Controllers
{
    public class CajaController : Controller
    {
        private readonly ServicioCaja _servicioCaja;
        private readonly ServicioReporte _servicioReporte;

        public CajaController(ServicioCaja servicioCaja, ServicioReporte servicioReporte)
        {
            _servicioCaja = servicioCaja;
            _servicioReporte = servicioReporte;
        }

        // ==========================================
        // INDEX - Estado actual de la caja
        // ==========================================
        public IActionResult Index()
        {
            try
            {
                var estadoCaja = _servicioCaja.ObtenerEstadoCaja();
                return View(estadoCaja);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al obtener estado de caja: {ex.Message}";
                return View(new Dictionary<string, object> { ["hayCajaAbierta"] = false });
            }
        }

        // ==========================================
        // APERTURA DE CAJA
        // ==========================================
        [HttpGet]
        public IActionResult Abrir()
        {
            try
            {
                if (_servicioCaja.HayCajaAbierta())
                {
                    TempData["Warning"] = "Ya existe una caja abierta. Debe cerrarla primero.";
                    return RedirectToAction(nameof(Index));
                }
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Abrir(decimal montoInicial)
        {
            try
            {
                if (montoInicial < 0)
                {
                    TempData["Error"] = "El monto inicial no puede ser negativo.";
                    return View();
                }

                var resultado = _servicioCaja.AbrirCaja(montoInicial);
                if (resultado.EsExitoso)
                {
                    TempData["Success"] = resultado.Mensaje;
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = resultado.Mensaje;
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al abrir caja: {ex.Message}";
                return View();
            }
        }

        // ==========================================
        // CIERRE DE CAJA - SIN SIMULACIÓN
        // ==========================================
        /// <summary>
        /// Vista previa del cierre de caja (sin simulación)
        /// </summary>
        [HttpGet]
        public IActionResult Cerrar()
        {
            try
            {
                // Verificar que hay una caja abierta
                var cajaAbierta = _servicioCaja.ObtenerCajaAbierta();
                if (cajaAbierta == null)
                {
                    TempData["Warning"] = "No hay ninguna caja abierta para cerrar.";
                    return RedirectToAction(nameof(Index));
                }

                // Pasar solo la caja (sin simulación)
                return View(cajaAbierta);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Procesa el cierre de caja (cálculo real)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cerrar(int idCaja)
        {
            try
            {
                // Aquí se hace el cálculo real y se cierra la caja
                var cierre = _servicioCaja.CerrarCaja(idCaja);
                if (cierre != null)
                {
                    TempData["Success"] = cierre.Mensaje;
                    TempData["CierreData"] = JsonSerializer.Serialize(cierre);
                    return RedirectToAction(nameof(ResumenCierre));
                }
                else
                {
                    TempData["Error"] = "No se pudo cerrar la caja.";
                    return RedirectToAction(nameof(Cerrar));
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cerrar caja: {ex.Message}";
                return RedirectToAction(nameof(Cerrar));
            }
        }

        /// <summary>
        /// Muestra el resumen del cierre de caja
        /// </summary>
        public IActionResult ResumenCierre()
        {
            try
            {
                if (TempData["CierreData"] is string cierreJson)
                {
                    var cierre = JsonSerializer.Deserialize<CierreCaja>(cierreJson);
                    return View(cierre);
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // ==========================================
        // REPORTE DE CAJA
        // ==========================================
        [HttpGet]
        public IActionResult Reporte(int idCaja)
        {
            try
            {
                var reporte = _servicioReporte.ReportePorDiaCaja(idCaja);
                return View(reporte);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al obtener reporte: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // ==========================================
        // API ENDPOINTS
        // ==========================================
        [HttpGet]
        public JsonResult ObtenerEstadoActual()
        {
            try
            {
                var estado = _servicioCaja.ObtenerEstadoCaja();
                return Json(new { success = true, data = estado });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult VerificarCajaAbierta()
        {
            try
            {
                var hayCajaAbierta = _servicioCaja.HayCajaAbierta();
                var caja = hayCajaAbierta ? _servicioCaja.ObtenerCajaAbierta() : null;
                return Json(new
                {
                    success = true,
                    hayCajaAbierta = hayCajaAbierta,
                    caja = caja
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }
    }
}