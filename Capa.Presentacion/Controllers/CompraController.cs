using Microsoft.AspNetCore.Http;
using Capa.Aplicacion.Servicios;
using Capa.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace Capa.Presentacion.Controllers
{
    public class CompraController : Controller
    {
        private readonly ServicioCompra _servicioCompra;
        private readonly ServicioProducto _servicioProducto;

        public CompraController(ServicioCompra servicioCompra, ServicioProducto servicioProducto)
        {
            _servicioCompra = servicioCompra;
            _servicioProducto = servicioProducto;
        }

        // Vista para registrar nueva compra
        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }

        // API: Iniciar nueva compra
        [HttpPost]
        public JsonResult IniciarCompra(string descripcion, string observaciones)
        {
            try
            {
                var resultado = _servicioCompra.RegistrarCompra(descripcion, observaciones);
                return Json(new { success = resultado.EsExitoso, idCompra = resultado.Id, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // API: Agregar producto a compra (con lote si tiene vencimiento)
        [HttpPost]
        public JsonResult AgregarProducto(int idCompra, int idProducto, decimal cantidad, decimal precioCompra, DateTime? fechaVencimiento)
        {
            try
            {
                var resultado = _servicioCompra.AgregarProductoConLote(idCompra, idProducto, cantidad, precioCompra, fechaVencimiento);
                return Json(new { success = resultado.EsExitoso, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // Historial de compras
        public IActionResult Historial(DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                fechaInicio ??= DateTime.Now.AddMonths(-1).Date;
                fechaFin ??= DateTime.Now.Date;

                var compras = _servicioCompra.ObtenerHistorialCompras(fechaInicio, fechaFin);

                ViewBag.FechaInicio = fechaInicio.Value;
                ViewBag.FechaFin = fechaFin.Value;

                return View(compras);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // Detalle de una compra
        [HttpGet]
        public IActionResult Detalle(int id)
        {
            try
            {
                var detalle = _servicioCompra.ObtenerDetalleCompra(id);
                return View(detalle);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Historial));
            }
        }

        // API: Buscar productos para agregar a compra
        [HttpGet]
        public JsonResult BuscarProductos(string termino)
        {
            try
            {
                var productos = _servicioProducto.BuscarProductosPorNombre(termino);
                return Json(productos);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }
    }
}
