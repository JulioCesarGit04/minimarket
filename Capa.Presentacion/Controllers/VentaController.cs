using Capa.Aplicacion.Servicios;
using Capa.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace Capa.Presentacion.Controllers
{
    /// <summary>
    /// Controlador del Sistema POS (Point of Sale)
    /// Gestiona todo el flujo de ventas
    /// </summary>
    public class VentaController : Controller
    {
        private readonly ServicioVenta _servicioVenta;
        private readonly ServicioBoleta _servicioBoleta;
        private readonly ServicioCaja _servicioCaja;
        private readonly ServicioProducto _servicioProducto;
        private readonly ServicioReporte _servicioReporte;

        public VentaController(
            ServicioVenta servicioVenta,
            ServicioBoleta servicioBoleta,
            ServicioCaja servicioCaja,
            ServicioProducto servicioProducto,
            ServicioReporte servicioReporte)
        {
            _servicioVenta = servicioVenta;
            _servicioBoleta = servicioBoleta;
            _servicioCaja = servicioCaja;
            _servicioProducto = servicioProducto;
            _servicioReporte = servicioReporte;
        }

        // ==========================================
        // PUNTO DE VENTA (POS)
        // ==========================================
        /// <summary>
        /// Interfaz principal de punto de venta
        /// </summary>
        public IActionResult Index()
        {
            try
            {
                // Verificar que haya caja abierta
                if (!_servicioCaja.HayCajaAbierta())
                {
                    TempData["Warning"] = "No hay caja abierta. Por favor, abra la caja para realizar ventas.";
                    return RedirectToAction("Index", "Caja");
                }

                var cajaAbierta = _servicioCaja.ObtenerCajaAbierta();
                ViewBag.IdCaja = cajaAbierta.IdCaja;

                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar POS: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        // ==========================================
        // GESTIÓN DE VENTA - API ENDPOINTS
        // ==========================================
        /// <summary>
        /// API: Inicia una nueva venta
        /// </summary>
        [HttpPost]
        public JsonResult IniciarVenta()
        {
            try
            {
                var resultado = _servicioVenta.IniciarVenta();

                if (resultado.EsExitoso)
                {
                    return Json(new
                    {
                        success = true,
                        idVenta = resultado.Id,
                        mensaje = resultado.Mensaje
                    });
                }
                else
                {
                    return Json(new { success = false, mensaje = resultado.Mensaje });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        /// <summary>
        /// API: Busca un producto por código de barras o nombre
        /// </summary>
        [HttpGet]
        public JsonResult BuscarProducto(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                {
                    return Json(new { success = false, mensaje = "Debe ingresar un código" });
                }

                // Intentar buscar por código de barras
                var producto = _servicioProducto.BuscarProductoParaVenta(codigo);

                if (producto != null)
                {
                    return Json(new
                    {
                        success = true,
                        producto = new
                        {
                            producto.IdProducto,
                            producto.CodigoBarras,
                            producto.NombreProducto,
                            producto.PrecioVenta,
                            producto.StockActual,
                            producto.UnidadMedida
                        }
                    });
                }

                // Si no se encuentra por código, buscar por nombre
                var productosPorNombre = _servicioProducto.BuscarProductosPorNombre(codigo);

                if (productosPorNombre.Any())
                {
                    return Json(new
                    {
                        success = true,
                        multiple = true,
                        productos = productosPorNombre.Select(p => new
                        {
                            p.IdProducto,
                            p.CodigoBarras,
                            p.NombreProducto,
                            p.PrecioVenta,
                            p.StockActual,
                            p.UnidadMedida
                        })
                    });
                }

                return Json(new { success = false, mensaje = $"No se encontró el producto '{codigo}'" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        /// <summary>
        /// API: Agrega un producto a la venta
        /// </summary>
        [HttpPost]
        public JsonResult AgregarProducto(int idVenta, string codigoBarras, decimal cantidad = 1)
        {
            try
            {
                var resultado = _servicioVenta.AgregarProducto(idVenta, codigoBarras, cantidad);

                if (resultado.EsExitoso)
                {
                    // Obtener el resumen actualizado
                    var resumen = _servicioVenta.ObtenerResumenVenta(idVenta);

                    return Json(new
                    {
                        success = true,
                        mensaje = resultado.Mensaje,
                        subtotal = resultado.SubTotal,
                        resumen = resumen
                    });
                }
                else
                {
                    return Json(new { success = false, mensaje = resultado.Mensaje });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        /// <summary>
        /// API: Quita un producto de la venta
        /// </summary>
        [HttpPost]
        public JsonResult QuitarProducto(int idVenta, int idProducto, bool quitarTodo = true, decimal cantidadQuitar = 1)
        {
            try
            {
                var resultado = _servicioVenta.QuitarProducto(idVenta, idProducto, quitarTodo, cantidadQuitar);

                if (resultado.EsExitoso)
                {
                    var resumen = _servicioVenta.ObtenerResumenVenta(idVenta);

                    return Json(new
                    {
                        success = true,
                        mensaje = resultado.Mensaje,
                        resumen = resumen
                    });
                }
                else
                {
                    return Json(new { success = false, mensaje = resultado.Mensaje });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        /// <summary>
        /// API: Obtiene el detalle actual de la venta
        /// </summary>
        [HttpGet]
        public JsonResult ObtenerDetalle(int idVenta)
        {
            try
            {
                var detalle = _servicioVenta.ObtenerDetalleVenta(idVenta);
                var resumen = _servicioVenta.ObtenerResumenVenta(idVenta);

                return Json(new
                {
                    success = true,
                    detalle = detalle,
                    resumen = resumen
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        /// <summary>
        /// API: Calcula el vuelto
        /// </summary>
        [HttpGet]
        public JsonResult CalcularVuelto(decimal total, decimal montoPagado)
        {
            try
            {
                if (montoPagado < total)
                {
                    return Json(new
                    {
                        success = false,
                        mensaje = "El monto pagado no cubre el total",
                        faltante = total - montoPagado
                    });
                }

                var vuelto = montoPagado - total;
                var opciones = _servicioVenta.CalcularOpcionesPago(total);

                return Json(new
                {
                    success = true,
                    vuelto = vuelto,
                    opciones = opciones
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        /// <summary>
        /// API: Finaliza la venta y genera boleta
        /// </summary>
        [HttpPost]
        public JsonResult FinalizarVenta(int idVenta, string tipoPago, decimal montoPagado,
            bool esDeclarable = false, string dniCliente = null, string nombreCliente = null)
        {
            try
            {
                // Finalizar la venta
                var resultado = _servicioVenta.FinalizarVenta(idVenta, tipoPago, montoPagado);

                if (!resultado.EsExitoso)
                {
                    return Json(new { success = false, mensaje = resultado.Mensaje });
                }

                // Generar boleta
                ResultadoOperacion boleta;

                if (esDeclarable)
                {
                    // Validar DNI
                    if (string.IsNullOrWhiteSpace(dniCliente) || dniCliente.Length != 8)
                    {
                        return Json(new { success = false, mensaje = "Debe ingresar un DNI válido de 8 dígitos para boletas declarables" });
                    }

                    boleta = _servicioBoleta.GenerarBoletaDeclarable(idVenta, dniCliente, nombreCliente);
                }
                else
                {
                    boleta = _servicioBoleta.GenerarBoleta(idVenta);
                }

                if (boleta.EsExitoso)
                {
                    return Json(new
                    {
                        success = true,
                        mensaje = "Venta completada exitosamente",
                        idBoleta = boleta.Id,
                        numeroBoleta = boleta.NumeroBoleta,
                        total = resultado.Total,
                        montoPagado = resultado.MontoPagado,
                        vuelto = resultado.MontoVuelto
                    });
                }
                else
                {
                    return Json(new { success = false, mensaje = boleta.Mensaje });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        /// <summary>
        /// API: Cancela una venta en proceso
        /// </summary>
        [HttpPost]
        public JsonResult CancelarVenta(int idVenta)
        {
            try
            {
                var resultado = _servicioVenta.CancelarVenta(idVenta);
                return Json(new
                {
                    success = resultado.EsExitoso,
                    mensaje = resultado.Mensaje
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // ==========================================
        // BOLETAS
        // ==========================================
        /// <summary>
        /// Vista de impresión de boleta
        /// </summary>
        [HttpGet]
        public IActionResult ImprimirBoleta(int idBoleta)
        {
            try
            {
                var boleta = _servicioBoleta.ObtenerDatosParaImprimir(idBoleta);

                if (boleta == null)
                {
                    TempData["Error"] = "No se encontró la boleta";
                    return RedirectToAction(nameof(Index));
                }

                return View(boleta);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Vista para reimprimir boletas
        /// </summary>
        [HttpGet]
        public IActionResult ReimprimirBoleta()
        {
            return View();
        }

        /// <summary>
        /// Busca una boleta por número para reimprimir
        /// </summary>
        [HttpPost]
        public IActionResult ReimprimirBoleta(string numeroBoleta)
        {
            try
            {
                var boleta = _servicioBoleta.BuscarBoletaParaReimprimir(numeroBoleta);

                if (boleta == null)
                {
                    TempData["Error"] = $"No se encontró la boleta '{numeroBoleta}'";
                    return View();
                }

                return RedirectToAction(nameof(ImprimirBoleta), new { idBoleta = boleta.IdBoleta });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View();
            }
        }

        // ==========================================
        // HISTORIAL Y REPORTES
        // ==========================================
        /// <summary>
        /// Muestra las ventas del día actual
        /// </summary>
        public IActionResult VentasDelDia()
        {
            try
            {
                var hoy = DateTime.Now.Date;
                var reporte = _servicioReporte.ReporteVentasDiariasConAnalisis(hoy);

                return View(reporte);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View(new Dictionary<string, object>());
            }
        }

        /// <summary>
        /// Historial completo de ventas con filtros
        /// </summary>
        public IActionResult Historial(DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                // Por defecto: últimos 30 días
                fechaInicio ??= DateTime.Now.AddDays(-30).Date;
                fechaFin ??= DateTime.Now.Date;

                var historial = _servicioReporte.ReporteVentasPorFecha(fechaInicio.Value, fechaFin.Value);

                ViewBag.FechaInicio = fechaInicio.Value;
                ViewBag.FechaFin = fechaFin.Value;

                return View(historial);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View(new List<ReporteVentasFecha>());
            }
        }

        /// <summary>
        /// Vista para cierre de caja (atajo desde ventas)
        /// </summary>
        public IActionResult CierreCaja()
        {
            return RedirectToAction("Cerrar", "Caja");
        }
    }
}