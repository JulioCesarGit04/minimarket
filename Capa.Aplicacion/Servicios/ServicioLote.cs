using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Aplicacion.Servicios
{
    public class ServicioLote
    {
        private readonly LoteDAO loteDAO;
        private readonly ProductoDAO productoDAO;
        private readonly Dominio.ServicioDominio.ServicioLote servicioLoteDominio;
        private readonly Dominio.ServicioDominio.ServicioVencimiento servicioVencimiento;

        public ServicioLote()
        {
            loteDAO = new LoteDAO();
            productoDAO = new ProductoDAO();
            servicioLoteDominio = new Dominio.ServicioDominio.ServicioLote();
            servicioVencimiento = new Dominio.ServicioDominio.ServicioVencimiento();
        }

        /// <summary>
        /// Lista todos los lotes de un producto
        /// </summary>
        public List<Lote> ListarLotesPorProducto(int idProducto)
        {
            try
            {
                return loteDAO.ListarLotesPorProducto(idProducto);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al listar lotes: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene el detalle completo de un lote con sus movimientos
        /// </summary>
        public LoteDetalle ObtenerDetalleLote(int idLote)
        {
            try
            {
                return loteDAO.ObtenerDetalleLote(idLote);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener detalle de lote: {ex.Message}");
            }
        }

        /// <summary>
        /// Reduce manualmente un lote (para mermas, vencimientos, etc.)
        /// </summary>
        public ResultadoReduccionLote ReducirLoteManual(int idLote, decimal cantidad, string motivo)
        {
            try
            {
                // Validar cantidad
                if (cantidad <= 0)
                {
                    return new ResultadoReduccionLote
                    {
                        Resultado = -1,
                        Mensaje = "La cantidad debe ser mayor a cero"
                    };
                }

                // Validar motivo
                if (string.IsNullOrWhiteSpace(motivo))
                {
                    return new ResultadoReduccionLote
                    {
                        Resultado = -1,
                        Mensaje = "Debe especificar un motivo para la reducción"
                    };
                }

                return loteDAO.ReducirLoteManual(idLote, cantidad, motivo.Trim());
            }
            catch (Exception ex)
            {
                return new ResultadoReduccionLote
                {
                    Resultado = -99,
                    Mensaje = $"Error al reducir lote: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Marca un lote como vencido
        /// </summary>
        public ResultadoOperacion MarcarLoteVencido(int idLote)
        {
            try
            {
                return loteDAO.MarcarLoteVencido(idLote);
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al marcar lote vencido: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Obtiene lotes próximos a vencer con análisis
        /// </summary>
        public List<Dictionary<string, object>> ObtenerLotesProximosVencerConAnalisis()
        {
            try
            {
                var lotes = loteDAO.ObtenerLotesProximosAVencer();
                var resultado = new List<Dictionary<string, object>>();

                foreach (var lote in lotes)
                {
                    var analisis = new Dictionary<string, object>
                    {
                        ["lote"] = lote,
                        ["nivelAlerta"] = servicioVencimiento.ObtenerNivelAlerta(lote.FechaVencimiento),
                        ["valorInventario"] = lote.CantidadActual * ObtenerPrecioCompraProducto(lote.IdProducto),
                        ["sugerenciaAccion"] = GenerarSugerenciaAccion(lote)
                    };

                    resultado.Add(analisis);
                }

                return resultado.OrderBy(x => ((LoteConProducto)x["lote"]).DiasParaVencer).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener lotes con análisis: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene el stock por lotes de un producto
        /// </summary>
        public StockPorLotes ObtenerStockPorLotes(int idProducto)
        {
            try
            {
                return loteDAO.ObtenerStockPorLotes(idProducto);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener stock por lotes: {ex.Message}");
            }
        }

        /// <summary>
        /// Genera un reporte de mermas por lotes vencidos
        /// </summary>
        public Dictionary<string, object> GenerarReporteMermas(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var lotesVencidos = loteDAO.ListarLotesVencidosConStock();
                decimal valorTotalPerdido = 0;
                int totalLotesVencidos = lotesVencidos.Count;

                foreach (var lote in lotesVencidos)
                {
                    decimal precioCompra = ObtenerPrecioCompraProducto(lote.IdProducto);
                    valorTotalPerdido += lote.CantidadActual * precioCompra;
                }

                return new Dictionary<string, object>
                {
                    ["totalLotesVencidos"] = totalLotesVencidos,
                    ["valorTotalPerdido"] = valorTotalPerdido,
                    ["lotes"] = lotesVencidos,
                    ["fechaReporte"] = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar reporte de mermas: {ex.Message}");
            }
        }

        #region Métodos Privados

        private decimal ObtenerPrecioCompraProducto(int idProducto)
        {
            var producto = productoDAO.ObtenerProductoPorId(idProducto);
            return producto?.PrecioCompra ?? 0;
        }

        private string GenerarSugerenciaAccion(LoteConProducto lote)
        {
            if (lote.DiasParaVencer < 0)
                return "⚠️ URGENTE: Retirar del inventario inmediatamente";

            if (lote.DiasParaVencer <= 3)
                return "🔴 Liquidar con descuento (30-50%)";

            if (lote.DiasParaVencer <= 7)
                return "🟡 Promocionar para venta rápida (15-30% descuento)";

            return "🟢 Monitorear regularmente";
        }

        #endregion
    }
}
