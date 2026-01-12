using Capa.Dominio.Entidades;
using Capa.Persistencia.ConexionBD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Persistencia.DAO
{
    public class ReporteDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        // ==========================================
        // REPORTES DE VENTAS
        // ==========================================

        public List<ReporteVentasFecha> ReporteVentasPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReporteVentasPorFecha", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@FechaInicio", fechaInicio);
            AddParam(cmd, "@FechaFin", fechaFin);

            var lista = new List<ReporteVentasFecha>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new ReporteVentasFecha
                    {
                        Fecha = Convert.ToDateTime(reader["Fecha"]),
                        TotalVentas = Convert.ToInt32(reader["TotalVentas"]),
                        TotalIngresos = Convert.ToDecimal(reader["TotalIngresos"]),
                        TotalCostos = Convert.ToDecimal(reader["TotalCostos"]),
                        GananciaNeta = Convert.ToDecimal(reader["GananciaNeta"])
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener reporte de ventas por fecha: " + ex.Message);
            }
        }

        public List<VentaDiaria> ReporteVentasDiarias(DateTime fecha)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReporteVentasDiarias", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@Fecha", fecha);

            var lista = new List<VentaDiaria>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new VentaDiaria
                    {
                        IdVenta = Convert.ToInt32(reader["IdVenta"]),
                        FechaVenta = Convert.ToDateTime(reader["FechaVenta"]),
                        Total = Convert.ToDecimal(reader["Total"]),
                        TipoPago = reader["TipoPago"].ToString(),
                        TotalProductos = Convert.ToInt32(reader["TotalProductos"]),
                        Costo = Convert.ToDecimal(reader["Costo"]),
                        Ganancia = Convert.ToDecimal(reader["Ganancia"])
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener reporte de ventas diarias: " + ex.Message);
            }
        }

        public List<ReporteVentaSemanal> ReporteVentasSemanales(DateTime fechaInicio)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReporteVentasSemanales", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@FechaInicio", fechaInicio);

            var lista = new List<ReporteVentaSemanal>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new ReporteVentaSemanal
                    {
                        Fecha = Convert.ToDateTime(reader["Fecha"]),
                        DiaSemana = reader["DiaSemana"].ToString(),
                        TotalVentas = Convert.ToInt32(reader["TotalVentas"]),
                        TotalIngresos = Convert.ToDecimal(reader["TotalIngresos"]),
                        TotalCostos = Convert.ToDecimal(reader["TotalCostos"]),
                        GananciaNeta = Convert.ToDecimal(reader["GananciaNeta"])
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener reporte de ventas semanales: " + ex.Message);
            }
        }

        public ReporteVentaMensual ReporteVentasMensuales(int anio, int mes)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReporteVentasMensuales", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@Anio", anio);
            AddParam(cmd, "@Mes", mes);

            var reporte = new ReporteVentaMensual();
            reporte.VentasPorDia = new List<ReporteVentasFecha>();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Ventas por día
                while (reader.Read())
                {
                    reporte.VentasPorDia.Add(new ReporteVentasFecha
                    {
                        Fecha = Convert.ToDateTime(reader["Fecha"]),
                        TotalVentas = Convert.ToInt32(reader["TotalVentas"]),
                        TotalIngresos = Convert.ToDecimal(reader["TotalIngresos"]),
                        TotalCostos = Convert.ToDecimal(reader["TotalCostos"]),
                        GananciaNeta = Convert.ToDecimal(reader["GananciaNeta"])
                    });
                }

                // Segundo ResultSet: Resumen del mes
                if (reader.NextResult() && reader.Read())
                {
                    reporte.TotalVentas = Convert.ToInt32(reader["TotalVentas"]);
                    reporte.TotalIngresos = Convert.ToDecimal(reader["TotalIngresos"]);
                    reporte.TotalCostos = Convert.ToDecimal(reader["TotalCostos"]);
                    reporte.GananciaNeta = Convert.ToDecimal(reader["GananciaNeta"]);
                }

                return reporte;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener reporte de ventas mensuales: " + ex.Message);
            }
        }

        public List<ProductoMasVendido> ReporteProductosMasVendidos(DateTime? fechaInicio = null, DateTime? fechaFin = null, int top = 10)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReporteProductosMasVendidos", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@FechaInicio", fechaInicio);
            AddParam(cmd, "@FechaFin", fechaFin);
            AddParam(cmd, "@Top", top);

            var lista = new List<ProductoMasVendido>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new ProductoMasVendido
                    {
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        CantidadVendida = Convert.ToDecimal(reader["CantidadVendida"]),
                        TotalVentas = Convert.ToDecimal(reader["TotalVentas"]),
                        NumeroVentas = Convert.ToInt32(reader["NumeroVentas"]),
                        GananciaGenerada = Convert.ToDecimal(reader["GananciaGenerada"])
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener productos más vendidos: " + ex.Message);
            }
        }

        public List<HistorialVenta> ReporteHistorialVentas(DateTime fechaInicio, DateTime fechaFin)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReporteHistorialVentas", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@FechaInicio", fechaInicio);
            AddParam(cmd, "@FechaFin", fechaFin);

            var lista = new List<HistorialVenta>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new HistorialVenta
                    {
                        IdVenta = Convert.ToInt32(reader["IdVenta"]),
                        FechaVenta = Convert.ToDateTime(reader["FechaVenta"]),
                        Total = Convert.ToDecimal(reader["Total"]),
                        TipoPago = reader["TipoPago"].ToString(),
                        MontoPagado = Convert.ToDecimal(reader["MontoPagado"]),
                        MontoVuelto = Convert.ToDecimal(reader["MontoVuelto"]),
                        TotalProductos = Convert.ToInt32(reader["TotalProductos"]),
                        TotalUnidades = Convert.ToDecimal(reader["TotalUnidades"])
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener historial de ventas: " + ex.Message);
            }
        }

        // ==========================================
        // REPORTES POR PRODUCTO
        // ==========================================

        public ReporteProducto ReportePorProducto(int idProducto, DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReportePorProducto", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdProducto", idProducto);
            AddParam(cmd, "@FechaInicio", fechaInicio);
            AddParam(cmd, "@FechaFin", fechaFin);

            var reporte = new ReporteProducto();
            reporte.VentasProducto = new List<VentaProducto>();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Información del producto
                if (reader.Read())
                {
                    reporte.IdProducto = Convert.ToInt32(reader["IdProducto"]);
                    reporte.CodigoBarras = reader["CodigoBarras"].ToString();
                    reporte.NombreProducto = reader["NombreProducto"].ToString();
                    reporte.NombreCategoria = reader["NombreCategoria"].ToString();
                    reporte.PrecioCompra = Convert.ToDecimal(reader["PrecioCompra"]);
                    reporte.PrecioVenta = Convert.ToDecimal(reader["PrecioVenta"]);
                    reporte.StockActual = Convert.ToDecimal(reader["StockActual"]);
                }

                // Segundo ResultSet: Ventas del producto
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        reporte.VentasProducto.Add(new VentaProducto
                        {
                            FechaVenta = Convert.ToDateTime(reader["FechaVenta"]),
                            Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                            PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                            SubTotal = Convert.ToDecimal(reader["SubTotal"]),
                            Ganancia = Convert.ToDecimal(reader["Ganancia"])
                        });
                    }
                }

                // Tercer ResultSet: Resumen
                if (reader.NextResult() && reader.Read())
                {
                    reporte.TotalVendido = Convert.ToDecimal(reader["TotalVendido"]);
                    reporte.TotalIngresos = Convert.ToDecimal(reader["TotalIngresos"]);
                    reporte.TotalGanancia = Convert.ToDecimal(reader["TotalGanancia"]);
                    reporte.NumeroVentas = Convert.ToInt32(reader["NumeroVentas"]);
                }

                return reporte;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener reporte por producto: " + ex.Message);
            }
        }

        // ==========================================
        // REPORTES DE CAJA
        // ==========================================

        public ReporteDiaCaja ReportePorDiaCaja(int idCaja)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReportePorDiaCaja", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdCaja", idCaja);

            var reporte = new ReporteDiaCaja();
            reporte.VentasDia = new List<VentaCaja>();
            reporte.ResumenPorTipoPago = new List<ResumenTipoPago>();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Información de la caja
                if (reader.Read())
                {
                    reporte.IdCaja = Convert.ToInt32(reader["IdCaja"]);
                    reporte.FechaApertura = Convert.ToDateTime(reader["FechaApertura"]);
                    reporte.MontoInicial = Convert.ToDecimal(reader["MontoInicial"]);
                    reporte.FechaCierre = reader["FechaCierre"] != DBNull.Value
                        ? Convert.ToDateTime(reader["FechaCierre"])
                        : (DateTime?)null;
                    reporte.MontoFinal = reader["MontoFinal"] != DBNull.Value
                        ? Convert.ToDecimal(reader["MontoFinal"])
                        : (decimal?)null;
                    reporte.TotalVentas = reader["TotalVentas"] != DBNull.Value
                        ? Convert.ToDecimal(reader["TotalVentas"])
                        : (decimal?)null;
                    reporte.GananciaTotal = reader["GananciaTotal"] != DBNull.Value
                        ? Convert.ToDecimal(reader["GananciaTotal"])
                        : (decimal?)null;
                    reporte.Estado = reader["Estado"].ToString();
                }

                // Segundo ResultSet: Ventas del día
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        reporte.VentasDia.Add(new VentaCaja
                        {
                            IdVenta = Convert.ToInt32(reader["IdVenta"]),
                            FechaVenta = Convert.ToDateTime(reader["FechaVenta"]),
                            Total = Convert.ToDecimal(reader["Total"]),
                            TipoPago = reader["TipoPago"].ToString(),
                            TotalProductos = Convert.ToInt32(reader["TotalProductos"])
                        });
                    }
                }

                // Tercer ResultSet: Resumen por tipo de pago
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        reporte.ResumenPorTipoPago.Add(new ResumenTipoPago
                        {
                            TipoPago = reader["TipoPago"].ToString(),
                            CantidadVentas = Convert.ToInt32(reader["CantidadVentas"]),
                            TotalMonto = Convert.ToDecimal(reader["TotalMonto"])
                        });
                    }
                }

                return reporte;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener reporte por día de caja: " + ex.Message);
            }
        }

        // ==========================================
        // REPORTES FINANCIEROS
        // ==========================================

        public ReporteIngresosGastos ReporteIngresosGastos(DateTime fechaInicio, DateTime fechaFin)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReporteIngresosGastos", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@FechaInicio", fechaInicio);
            AddParam(cmd, "@FechaFin", fechaFin);

            var reporte = new ReporteIngresosGastos();
            reporte.DetallePorDia = new List<MovimientoDiario>();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Totales generales
                if (reader.Read())
                {
                    reporte.TotalIngresos = Convert.ToDecimal(reader["TotalIngresos"]);
                    reporte.TotalGastos = Convert.ToDecimal(reader["TotalGastos"]);
                    reporte.GananciaNeta = Convert.ToDecimal(reader["GananciaNeta"]);
                    reporte.DiferenciaIngresosGastos = Convert.ToDecimal(reader["DiferenciaIngresosGastos"]);
                }

                // Segundo ResultSet: Detalle por día
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        reporte.DetallePorDia.Add(new MovimientoDiario
                        {
                            Fecha = Convert.ToDateTime(reader["Fecha"]),
                            Ingresos = Convert.ToDecimal(reader["Ingresos"]),
                            Gastos = Convert.ToDecimal(reader["Gastos"]),
                            Diferencia = Convert.ToDecimal(reader["Diferencia"])
                        });
                    }
                }

                return reporte;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener reporte de ingresos vs gastos: " + ex.Message);
            }
        }
    }
}