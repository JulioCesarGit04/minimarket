using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using Capa.Dominio.ServicioDominio;
using System;
using System.Collections.Generic;

namespace Capa.Aplicacion.Servicios
{

    /// <summary>
    /// Servicio de aplicación para gestión de compras con sistema de lotes
    /// </summary>
    public class ServicioCompra
    {
        private readonly CompraDAO compraDAO;
        private readonly DetalleCompraDAO detalleCompraDAO;
        private readonly ProductoDAO productoDAO;
        private readonly Dominio.ServicioDominio.ServicioCompra servicioCompraDominio;

        public ServicioCompra()
        {
            compraDAO = new CompraDAO();
            detalleCompraDAO = new DetalleCompraDAO();
            productoDAO = new ProductoDAO();
            servicioCompraDominio = new Dominio.ServicioDominio.ServicioCompra();
        }

        /// <summary>
        /// Registra una nueva compra
        /// </summary>
        public ResultadoOperacion RegistrarCompra(string descripcion, string observaciones = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(descripcion))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "La descripción de la compra es obligatoria"
                    };
                }

                return compraDAO.RegistrarCompra(descripcion, observaciones);
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al registrar compra: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Agrega un producto a la compra CON LOTE (si tiene fecha de vencimiento)
        /// </summary>
        public ResultadoOperacion AgregarProductoConLote(
            int idCompra,
            int idProducto,
            decimal cantidad,
            decimal precioCompra,
            DateTime? fechaVencimiento = null)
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

                // Validar precio
                if (precioCompra < 0)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El precio de compra no puede ser negativo"
                    };
                }

                // Validar que el producto exista
                var producto = productoDAO.ObtenerProductoPorId(idProducto);
                if (producto == null)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El producto no existe"
                    };
                }

                // Validar fecha de vencimiento
                if (fechaVencimiento.HasValue && fechaVencimiento.Value.Date <= DateTime.Now.Date)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "La fecha de vencimiento debe ser futura"
                    };
                }

                // Calcular subtotal
                decimal subtotal = servicioCompraDominio.CalcularSubtotalCompra(cantidad, precioCompra);

                // Agregar producto con lote (si aplica)
                var resultado = detalleCompraDAO.AgregarProductoCompraConLote(
                    idCompra,
                    idProducto,
                    cantidad,
                    precioCompra,
                    fechaVencimiento
                );

                if (resultado.EsExitoso)
                {
                    resultado.Mensaje += $" | Subtotal: S/ {subtotal:F2}";
                    if (fechaVencimiento.HasValue)
                    {
                        resultado.Mensaje += $" | Lote creado con vencimiento: {fechaVencimiento.Value:dd/MM/yyyy}";
                    }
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
        /// Obtiene el historial de compras
        /// </summary>
        public List<Compra> ObtenerHistorialCompras(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            try
            {
                return compraDAO.ObtenerHistorialCompras(fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener historial: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene el detalle completo de una compra
        /// </summary>
        public CompraDetalle ObtenerDetalleCompra(int idCompra)
        {
            try
            {
                return compraDAO.ObtenerDetalleCompra(idCompra);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener detalle: {ex.Message}");
            }
        }

        /// <summary>
        /// Calcula estadísticas de compras
        /// </summary>
        public Dictionary<string, object> ObtenerEstadisticasCompras(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var compras = compraDAO.ObtenerHistorialCompras(fechaInicio, fechaFin);

                decimal totalGastado = 0;
                int totalCompras = compras.Count;
                int totalProductosComprados = 0;

                foreach (var compra in compras)
                {
                    totalGastado += compra.CostoTotal;
                    totalProductosComprados += compra.TotalProductos;
                }

                decimal promedioCompra = totalCompras > 0
                    ? totalGastado / totalCompras
                    : 0;

                return new Dictionary<string, object>
                {
                    ["totalCompras"] = totalCompras,
                    ["totalGastado"] = totalGastado,
                    ["totalProductosComprados"] = totalProductosComprados,
                    ["promedioCompra"] = promedioCompra,
                    ["compras"] = compras
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener estadísticas: {ex.Message}");
            }
        }
    }
}