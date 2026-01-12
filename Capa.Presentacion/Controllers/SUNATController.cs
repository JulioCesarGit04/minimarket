using Capa.Aplicacion.Servicios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Capa.Presentacion.Controllers
{
    public class SUNATController : Controller
    {
        private readonly ServicioDeclaracionSUNAT _servicioSUNAT;

        public SUNATController(ServicioDeclaracionSUNAT servicioSUNAT)
        {
            _servicioSUNAT = servicioSUNAT;
        }

        // Vista principal
        public IActionResult Index()
        {
            try
            {
                var declaraciones = _servicioSUNAT.ListarDeclaraciones();
                return View(declaraciones);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // Boletas declarables
        public IActionResult Declarables(string periodo = null)
        {
            try
            {
                var boletas = _servicioSUNAT.ListarBoletasPendientes(periodo);
                ViewBag.Periodo = periodo;
                return View(boletas);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // Declaraciones pendientes
        public IActionResult Pendientes()
        {
            try
            {
                var declaraciones = _servicioSUNAT.ListarDeclaraciones("PENDIENTE");
                return View(declaraciones);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // Declaraciones ya declaradas
        public IActionResult Declaradas()
        {
            try
            {
                var declaraciones = _servicioSUNAT.ListarDeclaraciones("DECLARADO");
                return View(declaraciones);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // Detalle de una declaración
        [HttpGet]
        public IActionResult Detalle(int id)
        {
            try
            {
                var detalle = _servicioSUNAT.ObtenerDetalleDeclaracion(id);
                return View(detalle);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // API: Crear nueva declaración
        [HttpPost]
        public JsonResult CrearDeclaracion(int anio, int mes)
        {
            try
            {
                var resultado = _servicioSUNAT.CrearDeclaracion(anio, mes);
                return Json(new { success = resultado.EsExitoso, idDeclaracion = resultado.IdDeclaracion, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // API: Marcar como declarada
        [HttpPost]
        public JsonResult MarcarComoDeclarada(int id, string observaciones)
        {
            try
            {
                var resultado = _servicioSUNAT.MarcarComoDeclarada(id, observaciones);
                return Json(new { success = resultado.EsExitoso, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // API: Obtener cantidad de pendientes (para alertas)
        [HttpGet]
        public JsonResult ObtenerCantidadPendientes()
        {
            try
            {
                var cantidad = _servicioSUNAT.ListarBoletasPendientes().Count;
                return Json(new { cantidad });
            }
            catch
            {
                return Json(new { cantidad = 0 });
            }
        }
    }
}
