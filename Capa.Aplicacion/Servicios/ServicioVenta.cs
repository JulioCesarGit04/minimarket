using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using Capa.Dominio.ServicioDominio;
using System;
using System.Collections.Generic;

namespace Capa.Aplicacion.Servicios
{
    /// <summary>
    /// Servicio de aplicación para gestión de ventas
    /// Maneja el flujo completo de una venta con validaciones y lógica FIFO de lotes
    /// </summary>
    public class ServicioVenta
    {
        private readonly VentaDAO ventaDAO;
        private readonly DetalleVentaDAO detalleVentaDAO;
        private readonly ProductoDAO productoDAO;
        private readonly CajaDAO cajaDAO;
        private readonly Dominio.ServicioDominio.ServicioVenta servicioVentaDominio;
        private readonly Dominio.ServicioDominio.ServicioStock servicioStock;

        public ServicioVenta()
        {
            ventaDAO = new VentaDAO();
            detalleVentaDAO = new DetalleVentaDAO();
            productoDAO = new ProductoDAO();
            cajaDAO = new CajaDAO();
            servicioVentaDominio = new Dominio.ServicioDominio.ServicioVenta();
            servicioStock = new Dominio.ServicioDominio.ServicioStock();
        }

        #region Flujo de Venta

        /// <summary>
        /// Inicia una nueva venta
        /// </summary>
        public ResultadoOperacion IniciarVenta()
        {
            try
            {
                // Verificar que haya una caja abierta
                var cajaAbierta = cajaDAO.ObtenerCajaAbierta();
                if (cajaAbierta == null)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "No hay una caja abierta. Por favor, abra la caja primero."
                    };
                }

                // Iniciar la venta
                var resultado = ventaDAO.IniciarVenta(cajaAbierta.IdCaja);

                if (resultado.EsExitoso)
                {
                    resultado.Mensaje = $"Venta #{resultado.Id} iniciada correctamente";
                }

                return resultado;
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al iniciar venta: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Agrega un producto a la venta con validaciones completas
        /// </summary>
        public ResultadoOperacion AgregarProducto(int idVenta, string codigoBarras, decimal cantidad = 1)
        {
            try
            {
                // Validar cantidad
                if (cantidad <= 0)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "La cantidad debe ser mayor a cero"
                    };
                }

                // Buscar producto
                var producto = productoDAO.BuscarProductoPorCodigo(codigoBarras);
                if (producto == null)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = $"Producto con código '{codigoBarras}' no encontrado"
                    };
                }

                // Validar que el producto esté activo
                if (!producto.Estado)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = $"El producto '{producto.NombreProducto}' está inactivo"
                    };
                }

                // Validar stock disponible
                if (!servicioStock.TieneStockSuficiente(producto.StockActual, cantidad))
                {
                    return new ResultadoOperacion
                    {
                        Id = -3,
                        Mensaje = $"Stock insuficiente. Disponible: {producto.StockActual} {producto.UnidadMedida}"
                    };
                }

                // Validar que no tenga lotes vencidos (si aplica)
                if (producto.TieneLotesVencidos)
                {
                    return new ResultadoOperacion
                    {
                        Id = -2,
                        Mensaje = $"El producto '{producto.NombreProducto}' tiene lotes vencidos. Gestione los vencimientos primero."
                    };
                }

                // Agregar producto (el SP maneja FIFO de lotes automáticamente)
                var resultado = detalleVentaDAO.AgregarProductoConLotes(idVenta, producto.IdProducto, cantidad);

                if (resultado.EsExitoso)
                {
                    // Enriquecer mensaje con información útil
                    resultado.Mensaje = $"{producto.NombreProducto} agregado | " +
                                      $"Cantidad: {cantidad} | " +
                                      $"Subtotal: S/ {resultado.SubTotal:F2}";
                }

                return resultado;
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al agregar producto: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Quita un producto de la venta
        /// </summary>
        public ResultadoOperacion QuitarProducto(int idVenta, int idProducto, bool quitarTodo = true, decimal cantidadQuitar = 1)
        {
            try
            {
                int resultado = detalleVentaDAO.QuitarProducto(idVenta, idProducto, quitarTodo, cantidadQuitar);

                return new ResultadoOperacion
                {
                    Id = resultado,
                    Mensaje = resultado > 0
                        ? "Producto eliminado de la venta"
                        : "No se pudo eliminar el producto"
                };
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al quitar producto: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Obtiene el detalle completo de una venta en proceso
        /// </summary>
        public VentaDetalle ObtenerDetalleVenta(int idVenta)
        {
            try
            {
                return ventaDAO.ObtenerDetalleVenta(idVenta);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener detalle de venta: {ex.Message}");
            }
        }

        /// <summary>
        /// Calcula el resumen de la venta con información adicional
        /// </summary>
        public Dictionary<string, object> ObtenerResumenVenta(int idVenta)
        {
            try
            {
                var detalle = ventaDAO.ObtenerDetalleVenta(idVenta);

                // Calcular estadísticas
                int totalProductos = detalle.Productos.Count;
                decimal totalUnidades = 0;
                decimal gananciaEstimada = 0;

                foreach (var item in detalle.Productos)
                {
                    totalUnidades += item.Cantidad;
                    gananciaEstimada += servicioVentaDominio.CalcularGananciaProducto(
                        item.PrecioUnitario,
                        item.PrecioCompra,
                        item.Cantidad
                    );
                }

                return new Dictionary<string, object>
                {
                    ["subtotal"] = detalle.SubTotal,
                    ["total"] = detalle.Total,
                    ["totalProductos"] = totalProductos,
                    ["totalUnidades"] = totalUnidades,
                    ["gananciaEstimada"] = gananciaEstimada,
                    ["productos"] = detalle.Productos
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener resumen: {ex.Message}");
            }
        }

        /// <summary>
        /// Finaliza la venta con pago y validaciones
        /// </summary>
        public ResultadoOperacion FinalizarVenta(int idVenta, string tipoPago, decimal montoPagado)
        {
            try
            {
                // Obtener detalle de la venta
                var detalle = ventaDAO.ObtenerDetalleVenta(idVenta);

                if (detalle == null || detalle.Productos.Count == 0)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "La venta no tiene productos"
                    };
                }

                // Validar pago suficiente
                if (!servicioVentaDominio.ValidarPagoSuficiente(detalle.Total, montoPagado))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = $"El monto pagado (S/ {montoPagado:F2}) no cubre el total (S/ {detalle.Total:F2}). Faltan: S/ {(detalle.Total - montoPagado):F2}"
                    };
                }

                // Normalizar tipo de pago
                tipoPago = servicioVentaDominio.DeterminarTipoPago(tipoPago);

                // Finalizar venta (actualiza stock automáticamente con FIFO)
                var resultado = ventaDAO.FinalizarVenta(idVenta, tipoPago, montoPagado);

                if (resultado.EsExitoso)
                {
                    decimal vuelto = servicioVentaDominio.CalcularVuelto(detalle.Total, montoPagado);
                    resultado.Mensaje = $"Venta completada | Total: S/ {detalle.Total:F2} | " +
                                      $"Pagado: S/ {montoPagado:F2} | Vuelto: S/ {vuelto:F2}";
                    resultado.MontoVuelto = vuelto;
                }

                return resultado;
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al finalizar venta: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Cancela una venta en proceso
        /// </summary>
        public ResultadoOperacion CancelarVenta(int idVenta)
        {
            try
            {
                int resultado = ventaDAO.CancelarVenta(idVenta);

                return new ResultadoOperacion
                {
                    Id = resultado,
                    Mensaje = resultado > 0
                        ? "Venta cancelada correctamente"
                        : "No se pudo cancelar la venta"
                };
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al cancelar venta: {ex.Message}"
                };
            }
        }

        #endregion

        #region Cálculos y Simulaciones

        /// <summary>
        /// Simula una venta sin guardarla (para cotizaciones)
        /// </summary>
        public Dictionary<string, object> SimularVenta(List<(int IdProducto, decimal Cantidad)> productos)
        {
            try
            {
                decimal subtotal = 0;
                decimal costoTotal = 0;
                var detalles = new List<Dictionary<string, object>>();

                foreach (var (idProducto, cantidad) in productos)
                {
                    var producto = productoDAO.ObtenerProductoPorId(idProducto);
                    if (producto == null) continue;

                    decimal subtotalProducto = servicioVentaDominio.CalcularSubtotalProducto(cantidad, producto.PrecioVenta);
                    decimal costoProducto = cantidad * producto.PrecioCompra;
                    decimal ganancia = servicioVentaDominio.CalcularGananciaProducto(producto.PrecioVenta, producto.PrecioCompra, cantidad);

                    subtotal += subtotalProducto;
                    costoTotal += costoProducto;

                    detalles.Add(new Dictionary<string, object>
                    {
                        ["producto"] = producto.NombreProducto,
                        ["cantidad"] = cantidad,
                        ["precioUnitario"] = producto.PrecioVenta,
                        ["subtotal"] = subtotalProducto,
                        ["ganancia"] = ganancia
                    });
                }

                return new Dictionary<string, object>
                {
                    ["subtotal"] = subtotal,
                    ["total"] = subtotal,
                    ["costoTotal"] = costoTotal,
                    ["gananciaEstimada"] = subtotal - costoTotal,
                    ["margenGanancia"] = costoTotal > 0 ? ((subtotal - costoTotal) / costoTotal * 100) : 0,
                    ["productos"] = detalles
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al simular venta: {ex.Message}");
            }
        }

        /// <summary>
        /// Calcula opciones de pago y vuelto
        /// </summary>
        public Dictionary<string, decimal> CalcularOpcionesPago(decimal total)
        {
            var opciones = new Dictionary<string, decimal>
            {
                ["total"] = total,
                ["exacto"] = total
            };

            // Billetes comunes en Perú
            decimal[] billetes = { 10, 20, 50, 100, 200 };

            foreach (var billete in billetes)
            {
                if (total <= billete)
                {
                    opciones[$"con_{billete}"] = servicioVentaDominio.CalcularVuelto(total, billete);
                }
            }

            return opciones;
        }

        #endregion

        #region Validaciones

        /// <summary>
        /// Valida si se puede realizar una venta
        /// </summary>
        public ResultadoOperacion ValidarPosibilidadVenta(int idProducto, decimal cantidad)
        {
            try
            {
                var producto = productoDAO.ObtenerProductoPorId(idProducto);

                if (producto == null)
                {
                    return new ResultadoOperacion { Id = -1, Mensaje = "Producto no encontrado" };
                }

                if (!producto.Estado)
                {
                    return new ResultadoOperacion { Id = -1, Mensaje = "Producto inactivo" };
                }

                if (!servicioStock.TieneStockSuficiente(producto.StockActual, cantidad))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = $"Stock insuficiente. Disponible: {producto.StockActual}"
                    };
                }

                return new ResultadoOperacion
                {
                    Id = 1,
                    Mensaje = "Venta posible",
                    SubTotal = servicioVentaDominio.CalcularSubtotalProducto(cantidad, producto.PrecioVenta)
                };
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error en validación: {ex.Message}"
                };
            }
        }

        #endregion
    }
}