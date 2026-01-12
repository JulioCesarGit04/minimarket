using Capa.Aplicacion.Servicios;
using Capa.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace Capa.Presentacion.Controllers
{
    public class AlmacenController : Controller
    {
        private readonly ServicioProducto _servicioProducto;
        private readonly ServicioCategoria _servicioCategoria;
        private readonly ServicioLote _servicioLote;

        public AlmacenController(
            ServicioProducto servicioProducto,
            ServicioCategoria servicioCategoria,
            ServicioLote servicioLote)
        {
            _servicioProducto = servicioProducto;
            _servicioCategoria = servicioCategoria;
            _servicioLote = servicioLote;
        }

        // ==========================================
        // PRODUCTOS
        // ==========================================

        /// <summary>
        /// Lista de todos los productos
        /// </summary>
        public IActionResult Productos(bool? estado, int? idCategoria)
        {
            try
            {
                var productos = _servicioProducto.ListarProductos(estado, idCategoria);
                var categorias = _servicioCategoria.ListarCategorias(true); // Solo activas

                ViewBag.Categorias = categorias;
                ViewBag.EstadoFiltro = estado;
                ViewBag.CategoriaFiltro = idCategoria;

                return View(productos);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al cargar productos: {ex.Message}";
                return View();
            }
        }

        /// <summary>
        /// Vista para crear nuevo producto
        /// </summary>
        [HttpGet]
        public IActionResult CrearProducto()
        {
            try
            {
                ViewBag.Categorias = _servicioCategoria.ListarCategorias(true);
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Productos));
            }
        }

        /// <summary>
        /// Procesa la creación de producto
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CrearProducto(Producto producto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Categorias = _servicioCategoria.ListarCategorias(true);
                    return View(producto);
                }

                var resultado = _servicioProducto.CrearProducto(producto);

                if (resultado.EsExitoso)
                {
                    TempData["Success"] = resultado.Mensaje;
                    return RedirectToAction(nameof(Productos));
                }
                else
                {
                    TempData["Error"] = resultado.Mensaje;
                    ViewBag.Categorias = _servicioCategoria.ListarCategorias(true);
                    return View(producto);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                ViewBag.Categorias = _servicioCategoria.ListarCategorias(true);
                return View(producto);
            }
        }

        /// <summary>
        /// Vista para editar producto
        /// </summary>
        [HttpGet]
        public IActionResult EditarProducto(int id)
        {
            try
            {
                var producto = _servicioProducto.ObtenerProductoCompleto(id);

                if (producto == null)
                {
                    TempData["Error"] = "Producto no encontrado";
                    return RedirectToAction(nameof(Productos));
                }

                ViewBag.Categorias = _servicioCategoria.ListarCategorias(true);
                return View(producto);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Productos));
            }
        }

        /// <summary>
        /// Procesa la edición de producto
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarProducto(Producto producto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Categorias = _servicioCategoria.ListarCategorias(true);
                    return View(producto);
                }

                var resultado = _servicioProducto.EditarProducto(producto);

                if (resultado.EsExitoso)
                {
                    TempData["Success"] = resultado.Mensaje;
                    return RedirectToAction(nameof(Productos));
                }
                else
                {
                    TempData["Error"] = resultado.Mensaje;
                    ViewBag.Categorias = _servicioCategoria.ListarCategorias(true);
                    return View(producto);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                ViewBag.Categorias = _servicioCategoria.ListarCategorias(true);
                return View(producto);
            }
        }

        /// <summary>
        /// Cambia el estado de un producto
        /// </summary>
        [HttpPost]
        public JsonResult CambiarEstadoProducto(int id, bool estado)
        {
            try
            {
                var resultado = _servicioProducto.CambiarEstadoProducto(id, estado);
                return Json(new { success = resultado.EsExitoso, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // ==========================================
        // CATEGORÍAS
        // ==========================================

        /// <summary>
        /// Gestión de categorías
        /// </summary>
        public IActionResult Categorias(bool? estado)
        {
            try
            {
                var categorias = _servicioCategoria.ListarCategorias(estado);
                return View(categorias);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        /// <summary>
        /// API: Crear categoría
        /// </summary>
        [HttpPost]
        public JsonResult CrearCategoria(string nombre, string descripcion)
        {
            try
            {
                var categoria = new Categoria
                {
                    NombreCategoria = nombre,
                    Descripcion = descripcion
                };

                var resultado = _servicioCategoria.CrearCategoria(categoria);
                return Json(new { success = resultado.EsExitoso, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        /// <summary>
        /// API: Editar categoría
        /// </summary>
        [HttpPost]
        public JsonResult EditarCategoria(int id, string nombre, string descripcion)
        {
            try
            {
                var categoria = new Categoria
                {
                    IdCategoria = id,
                    NombreCategoria = nombre,
                    Descripcion = descripcion
                };

                var resultado = _servicioCategoria.EditarCategoria(categoria);
                return Json(new { success = resultado.EsExitoso, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        /// <summary>
        /// API: Cambiar estado de categoría
        /// </summary>
        [HttpPost]
        public JsonResult CambiarEstadoCategoria(int id, bool estado)
        {
            try
            {
                var resultado = _servicioCategoria.CambiarEstadoCategoria(id, estado);
                return Json(new { success = resultado.EsExitoso, mensaje = resultado.Mensaje });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }

        // ==========================================
        // STOCK
        // ==========================================

        /// <summary>
        /// Vista general de stock
        /// </summary>
        public IActionResult Stock()
        {
            try
            {
                var productos = _servicioProducto.ListarProductos(true); // Solo activos
                var valorInventario = _servicioProducto.CalcularValorInventario();

                ViewBag.ValorInventario = valorInventario;

                return View(productos);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        /// <summary>
        /// Productos con stock bajo
        /// </summary>
        public IActionResult StockBajo()
        {
            try
            {
                var productos = _servicioProducto.ObtenerProductosStockBajo();
                return View(productos);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        /// <summary>
        /// Vista de productos próximos a vencer
        /// </summary>
        public IActionResult Vencimientos()
        {
            try
            {
                var lotes = _servicioProducto.ObtenerProductosVencimiento();
                return View(lotes);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        /// <summary>
        /// Detalle de stock por lotes de un producto
        /// </summary>
        [HttpGet]
        public IActionResult DetalleStock(int id)  // Mejor nombre
        {
            try
            {
                var detalle = _servicioProducto.ObtenerEstadoStock(id);
                return View(detalle);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction(nameof(Stock));
            }
        }

        // ==========================================
        // API ENDPOINTS
        // ==========================================

        /// <summary>
        /// API: Obtiene cantidad de productos con stock bajo (para alertas)
        /// </summary>
        [HttpGet]
        public JsonResult ObtenerCantidadStockBajo()
        {
            try
            {
                var cantidad = _servicioProducto.ObtenerProductosStockBajo().Count;
                return Json(new { cantidad });
            }
            catch
            {
                return Json(new { cantidad = 0 });
            }
        }

        /// <summary>
        /// API: Buscar productos (para autocompletado)
        /// </summary>
        [HttpGet]
        public JsonResult BuscarProductos(string termino)
        {
            try
            {
                var productos = _servicioProducto.BuscarProductosPorNombre(termino)
                    .Take(10)
                    .Select(p => new
                    {
                        p.IdProducto,
                        p.CodigoBarras,
                        p.NombreProducto,
                        p.PrecioVenta,
                        p.StockActual
                    });

                return Json(productos);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        /// <summary>
        /// API: Obtener información completa de un producto
        /// </summary>
        [HttpGet]
        public JsonResult ObtenerProducto(int id)
        {
            try
            {
                var producto = _servicioProducto.ObtenerProductoCompleto(id);

                if (producto == null)
                {
                    return Json(new { success = false, mensaje = "Producto no encontrado" });
                }

                return Json(new { success = true, producto });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }
    }
}
