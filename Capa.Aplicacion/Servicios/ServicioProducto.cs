using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using Capa.Dominio.ServicioDominio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Capa.Aplicacion.Servicios
{
    /// <summary>
    /// Servicio de aplicación para gestión de productos
    /// Orquesta la lógica de negocio entre la capa de dominio y persistencia
    /// </summary>
    public class ServicioProducto
    {
        private readonly ProductoDAO productoDAO;
        private readonly CategoriaDAO categoriaDAO;
        private readonly LoteDAO loteDAO;
        private readonly Dominio.ServicioDominio.ServicioProducto servicioProductoDominio;
        private readonly Dominio.ServicioDominio.ServicioStock servicioStock;
        private readonly Dominio.ServicioDominio.ServicioVencimiento servicioVencimiento;

        public ServicioProducto()
        {
            productoDAO = new ProductoDAO();
            categoriaDAO = new CategoriaDAO();
            loteDAO = new LoteDAO();
            servicioProductoDominio = new Dominio.ServicioDominio.ServicioProducto();
            servicioStock = new Dominio.ServicioDominio.ServicioStock();
            servicioVencimiento = new Dominio.ServicioDominio.ServicioVencimiento();
        }

        #region CRUD Básico

        /// <summary>
        /// Crea un nuevo producto con validaciones de negocio
        /// </summary>
        public ResultadoOperacion CrearProducto(Producto producto)
        {
            try
            {
                // Validaciones de negocio
                ValidarDatosProducto(producto);

                // Validar que la categoría exista y esté activa
                var categoria = categoriaDAO.ObtenerCategoriaPorId(producto.IdCategoria);
                if (categoria == null)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "La categoría seleccionada no existe"
                    };
                }

                if (!categoria.Estado)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "La categoría seleccionada está inactiva"
                    };
                }

                // Validar margen de ganancia mínimo
                decimal margen = servicioProductoDominio.CalcularMargenGanancia(
                    producto.PrecioCompra,
                    producto.PrecioVenta
                );

                if (margen < 0)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = $"El precio de venta debe ser mayor al precio de compra. Margen actual: {margen:F2}%"
                    };
                }

                // Crear producto
                var resultado = productoDAO.CrearProducto(producto);

                if (resultado.EsExitoso)
                {
                    resultado.Mensaje += $" | Margen de ganancia: {margen:F2}%";
                }

                return resultado;
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al crear producto: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Edita un producto existente
        /// </summary>
        public ResultadoOperacion EditarProducto(Producto producto)
        {
            try
            {
                // Validar que el producto exista
                var productoExistente = productoDAO.ObtenerProductoPorId(producto.IdProducto);
                if (productoExistente == null)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El producto no existe"
                    };
                }

                // Validaciones de negocio
                ValidarDatosProducto(producto);

                // Validar cambio de precios
                if (producto.PrecioCompra != productoExistente.PrecioCompra ||
                    producto.PrecioVenta != productoExistente.PrecioVenta)
                {
                    decimal margen = servicioProductoDominio.CalcularMargenGanancia(
                        producto.PrecioCompra,
                        producto.PrecioVenta
                    );

                    if (margen < 0)
                    {
                        return new ResultadoOperacion
                        {
                            Id = -1,
                            Mensaje = "El precio de venta debe ser mayor al precio de compra"
                        };
                    }
                }

                return productoDAO.EditarProducto(producto);
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al editar producto: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Cambia el estado de un producto (activar/desactivar)
        /// </summary>
        public ResultadoOperacion CambiarEstadoProducto(int idProducto, bool nuevoEstado)
        {
            try
            {
                var producto = productoDAO.ObtenerProductoPorId(idProducto);
                if (producto == null)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El producto no existe"
                    };
                }

                // Si se va a desactivar, verificar que no tenga stock
                if (!nuevoEstado && producto.StockActual > 0)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = $"No se puede desactivar un producto con stock. Stock actual: {producto.StockActual}"
                    };
                }

                int resultado = productoDAO.CambiarEstadoProducto(idProducto, nuevoEstado);

                return new ResultadoOperacion
                {
                    Id = resultado,
                    Mensaje = resultado > 0
                        ? $"Producto {(nuevoEstado ? "activado" : "desactivado")} correctamente"
                        : "No se pudo cambiar el estado del producto"
                };
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al cambiar estado: {ex.Message}"
                };
            }
        }

        #endregion

        #region Consultas

        /// <summary>
        /// Lista productos con información enriquecida de stock y vencimiento
        /// </summary>
        public List<Producto> ListarProductos(bool? estado = null, int? idCategoria = null)
        {
            try
            {
                var productos = productoDAO.ListarProductos(estado, idCategoria);

                // Enriquecer información con datos de lotes
                foreach (var producto in productos)
                {
                    EnriquecerInformacionProducto(producto);
                }

                return productos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al listar productos: {ex.Message}");
            }
        }

        /// <summary>
        /// Busca un producto por código de barras para ventas
        /// </summary>
        public Producto BuscarProductoParaVenta(string codigoBarras)
        {
            try
            {
                var producto = productoDAO.BuscarProductoPorCodigo(codigoBarras);

                if (producto == null)
                {
                    return null;
                }

                // Validar que esté activo
                if (!producto.Estado)
                {
                    throw new Exception("El producto está inactivo");
                }

                // Validar stock
                if (servicioStock.EsStockCero(producto.StockActual))
                {
                    throw new Exception("Producto sin stock disponible");
                }

                // Verificar lotes vencidos
                if (producto.TieneLotesVencidos)
                {
                    throw new Exception("El producto tiene lotes vencidos que deben gestionarse primero");
                }

                EnriquecerInformacionProducto(producto);

                return producto;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar producto: {ex.Message}");
            }
        }

        /// <summary>
        /// Busca productos por nombre
        /// </summary>
        public List<Producto> BuscarProductosPorNombre(string nombre)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    return new List<Producto>();
                }

                var productos = productoDAO.BuscarProductoPorNombre(nombre);

                foreach (var producto in productos)
                {
                    EnriquecerInformacionProducto(producto);
                }

                return productos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar productos: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene producto por ID con información completa
        /// </summary>
        public Producto ObtenerProductoCompleto(int idProducto)
        {
            try
            {
                var producto = productoDAO.ObtenerProductoPorId(idProducto);

                if (producto != null)
                {
                    EnriquecerInformacionProducto(producto);
                }

                return producto;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener producto: {ex.Message}");
            }
        }

        #endregion

        #region Gestión de Stock

        /// <summary>
        /// Obtiene productos con stock bajo
        /// </summary>
        public List<Producto> ObtenerProductosStockBajo()
        {
            try
            {
                var productos = productoDAO.ObtenerProductosStockBajo();

                foreach (var producto in productos)
                {
                    // Calcular porcentaje de stock
                    decimal porcentaje = servicioStock.CalcularPorcentajeStock(
                        producto.StockActual,
                        producto.StockMinimo
                    );

                    // Calcular cantidad óptima sugerida
                    decimal cantidadOptima = servicioStock.CalcularCantidadOptima(producto.StockMinimo);

                    producto.EstadoStock = $"Stock Bajo ({porcentaje:F0}% del mínimo)";
                }

                return productos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener productos con stock bajo: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene productos sin stock
        /// </summary>
        public List<Producto> ObtenerProductosSinStock()
        {
            try
            {
                return productoDAO.ObtenerProductosSinStock();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener productos sin stock: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene el estado detallado del stock de un producto
        /// </summary>
        public Dictionary<string, object> ObtenerEstadoStock(int idProducto)
        {
            try
            {
                var producto = productoDAO.ObtenerProductoPorId(idProducto);
                if (producto == null)
                {
                    throw new Exception("Producto no encontrado");
                }

                var stockPorLotes = loteDAO.ObtenerStockPorLotes(idProducto);

                return new Dictionary<string, object>
                {
                    ["producto"] = producto,
                    ["stockTotal"] = producto.StockActual,
                    ["stockMinimo"] = producto.StockMinimo,
                    ["estadoStock"] = servicioStock.DeterminarEstadoStock(producto.StockActual, producto.StockMinimo),
                    ["cantidadFaltante"] = servicioStock.CalcularCantidadFaltante(producto.StockActual, producto.StockMinimo),
                    ["porcentajeStock"] = servicioStock.CalcularPorcentajeStock(producto.StockActual, producto.StockMinimo),
                    ["requiereReposicion"] = servicioStock.RequiereReposicion(producto.StockActual, producto.StockMinimo),
                    ["cantidadOptima"] = servicioStock.CalcularCantidadOptima(producto.StockMinimo),
                    ["lotes"] = stockPorLotes.Lotes,
                    ["totalLotesActivos"] = stockPorLotes.TotalLotesActivos,
                    ["stockCoincide"] = stockPorLotes.StockCoincide
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener estado de stock: {ex.Message}");
            }
        }

        #endregion

        #region Gestión de Vencimientos

        /// <summary>
        /// Obtiene productos próximos a vencer o vencidos
        /// </summary>
        public List<LoteConProducto> ObtenerProductosVencimiento()
        {
            try
            {
                var lotes = loteDAO.ObtenerLotesProximosAVencer();

                // Ordenar por urgencia
                return lotes.OrderBy(l => l.DiasParaVencer).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener productos por vencimiento: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene lotes vencidos con stock
        /// </summary>
        public List<LoteConProducto> ObtenerLotesVencidosConStock()
        {
            try
            {
                return loteDAO.ListarLotesVencidosConStock();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener lotes vencidos: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza automáticamente el estado de lotes vencidos
        /// </summary>
        public ResultadoOperacion ActualizarLotesVencidos()
        {
            try
            {
                return loteDAO.ActualizarLotesVencidos();
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al actualizar lotes vencidos: {ex.Message}"
                };
            }
        }

        #endregion

        #region Análisis y Reportes

        /// <summary>
        /// Calcula el valor total del inventario
        /// </summary>
        public decimal CalcularValorInventario()
        {
            try
            {
                var productos = productoDAO.ListarProductos(true); // Solo activos
                decimal valorTotal = 0;

                foreach (var producto in productos)
                {
                    valorTotal += servicioProductoDominio.CalcularValorInventario(
                        producto.StockActual,
                        producto.PrecioCompra
                    );
                }

                return valorTotal;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al calcular valor de inventario: {ex.Message}");
            }
        }

        /// <summary>
        /// Sugiere precio de venta basado en margen deseado
        /// </summary>
        public decimal SugerirPrecioVenta(decimal precioCompra, decimal porcentajeMargen)
        {
            try
            {
                return servicioProductoDominio.CalcularPrecioVentaSugerido(precioCompra, porcentajeMargen);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al sugerir precio: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene estadísticas generales de productos
        /// </summary>
        public Dictionary<string, object> ObtenerEstadisticasGenerales()
        {
            try
            {
                var todosProductos = productoDAO.ListarProductos(true);
                var stockBajo = productoDAO.ObtenerProductosStockBajo();
                var sinStock = productoDAO.ObtenerProductosSinStock();
                var lotesProximosVencer = loteDAO.ObtenerLotesProximosAVencer();

                return new Dictionary<string, object>
                {
                    ["totalProductos"] = todosProductos.Count,
                    ["productosStockBajo"] = stockBajo.Count,
                    ["productosSinStock"] = sinStock.Count,
                    ["lotesProximosVencer"] = lotesProximosVencer.Count,
                    ["valorInventario"] = CalcularValorInventario(),
                    ["productosMasRentables"] = ObtenerProductosMasRentables(5)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener estadísticas: {ex.Message}");
            }
        }

        #endregion

        #region Métodos Privados de Utilidad

        /// <summary>
        /// Valida los datos básicos de un producto
        /// </summary>
        private void ValidarDatosProducto(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.CodigoBarras))
            {
                throw new ArgumentException("El código de barras es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(producto.NombreProducto))
            {
                throw new ArgumentException("El nombre del producto es obligatorio");
            }

            if (producto.IdCategoria <= 0)
            {
                throw new ArgumentException("Debe seleccionar una categoría válida");
            }

            if (producto.PrecioCompra < 0)
            {
                throw new ArgumentException("El precio de compra no puede ser negativo");
            }

            if (producto.PrecioVenta <= 0)
            {
                throw new ArgumentException("El precio de venta debe ser mayor a cero");
            }

            if (producto.StockMinimo < 0)
            {
                throw new ArgumentException("El stock mínimo no puede ser negativo");
            }
        }

        /// <summary>
        /// Enriquece la información del producto con datos calculados
        /// </summary>
        private void EnriquecerInformacionProducto(Producto producto)
        {
            // Estado de stock
            producto.EstadoStock = servicioStock.DeterminarEstadoStock(
                producto.StockActual,
                producto.StockMinimo
            );

            // Cantidad faltante si aplica
            if (servicioStock.EsStockBajo(producto.StockActual, producto.StockMinimo))
            {
                producto.CantidadFaltante = servicioStock.CalcularCantidadFaltante(
                    producto.StockActual,
                    producto.StockMinimo
                );
            }
        }

        /// <summary>
        /// Obtiene los productos más rentables
        /// </summary>
        private List<Producto> ObtenerProductosMasRentables(int cantidad)
        {
            var productos = productoDAO.ListarProductos(true);

            return productos
                .Select(p => new
                {
                    Producto = p,
                    Margen = servicioProductoDominio.CalcularMargenGanancia(p.PrecioCompra, p.PrecioVenta)
                })
                .OrderByDescending(x => x.Margen)
                .Take(cantidad)
                .Select(x => x.Producto)
                .ToList();
        }

        #endregion
    }
}