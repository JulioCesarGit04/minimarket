using Capa.Dominio.Entidades;
using Capa.Persistencia.ConexionBD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace Capa.Persistencia.DAO
{
    public class LoteDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        // ==========================================
        // LISTAR LOTES POR PRODUCTO
        // ==========================================

        public List<Lote> ListarLotesPorProducto(int idProducto)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ListarLotesPorProducto", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdProducto", idProducto);

            var lista = new List<Lote>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Lote
                    {
                        IdLote = Convert.ToInt32(reader["IdLote"]),
                        NumeroLote = reader["NumeroLote"].ToString(),
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                        CantidadInicial = Convert.ToDecimal(reader["CantidadInicial"]),
                        CantidadActual = Convert.ToDecimal(reader["CantidadActual"]),
                        FechaIngreso = Convert.ToDateTime(reader["FechaIngreso"]),
                        Estado = reader["Estado"].ToString(),
                        DiasParaVencer = Convert.ToInt32(reader["DiasParaVencer"]),
                        EstadoVencimiento = reader["EstadoVencimiento"].ToString()
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al listar lotes por producto: " + ex.Message);
            }
        }

        // ==========================================
        // LISTAR TODOS LOS LOTES (CON FILTROS)
        // ==========================================

        public List<LoteConProducto> ListarLotes(string estado = null, bool soloConStock = false)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ListarLotes", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@Estado", estado);
            AddParam(cmd, "@SoloConStock", soloConStock);

            var lista = new List<LoteConProducto>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new LoteConProducto
                    {
                        IdLote = Convert.ToInt32(reader["IdLote"]),
                        NumeroLote = reader["NumeroLote"].ToString(),
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                        CantidadInicial = Convert.ToDecimal(reader["CantidadInicial"]),
                        CantidadActual = Convert.ToDecimal(reader["CantidadActual"]),
                        FechaIngreso = Convert.ToDateTime(reader["FechaIngreso"]),
                        Estado = reader["Estado"].ToString(),
                        DiasParaVencer = Convert.ToInt32(reader["DiasParaVencer"]),
                        EstadoVencimiento = reader["EstadoVencimiento"].ToString()
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al listar lotes: " + ex.Message);
            }
        }

        // ==========================================
        // OBTENER DETALLE DE UN LOTE
        // ==========================================

        public LoteDetalle ObtenerDetalleLote(int idLote)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerDetalleLote", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdLote", idLote);

            var detalle = new LoteDetalle();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Información del lote
                if (reader.Read())
                {
                    detalle.IdLote = Convert.ToInt32(reader["IdLote"]);
                    detalle.NumeroLote = reader["NumeroLote"].ToString();
                    detalle.IdProducto = Convert.ToInt32(reader["IdProducto"]);
                    detalle.CodigoBarras = reader["CodigoBarras"].ToString();
                    detalle.NombreProducto = reader["NombreProducto"].ToString();
                    detalle.NombreCategoria = reader["NombreCategoria"].ToString();
                    detalle.FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]);
                    detalle.CantidadInicial = Convert.ToDecimal(reader["CantidadInicial"]);
                    detalle.CantidadActual = Convert.ToDecimal(reader["CantidadActual"]);
                    detalle.FechaIngreso = Convert.ToDateTime(reader["FechaIngreso"]);
                    detalle.Estado = reader["Estado"].ToString();
                    detalle.DiasParaVencer = Convert.ToInt32(reader["DiasParaVencer"]);
                    detalle.EstadoVencimiento = reader["EstadoVencimiento"].ToString();
                }

                // Segundo ResultSet: Movimientos del lote
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        detalle.Movimientos.Add(new MovimientoLote
                        {
                            IdMovimiento = Convert.ToInt32(reader["IdMovimiento"]),
                            TipoMovimiento = reader["TipoMovimiento"].ToString(),
                            Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                            FechaMovimiento = Convert.ToDateTime(reader["FechaMovimiento"]),
                            IdVenta = reader["IdVenta"] != DBNull.Value
                                ? Convert.ToInt32(reader["IdVenta"])
                                : (int?)null,
                            IdCompra = reader["IdCompra"] != DBNull.Value
                                ? Convert.ToInt32(reader["IdCompra"])
                                : (int?)null
                        });
                    }
                }

                return detalle;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener detalle de lote: " + ex.Message);
            }
        }

        // ==========================================
        // REDUCIR LOTE MANUALMENTE
        // ==========================================

        public ResultadoReduccionLote ReducirLoteManual(int idLote, decimal cantidad, string motivo)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ReducirLoteManual", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdLote", idLote);
            AddParam(cmd, "@Cantidad", cantidad);
            AddParam(cmd, "@Motivo", motivo);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoReduccionLote
                    {
                        Resultado = Convert.ToInt32(reader["Resultado"]),
                        Mensaje = reader["Mensaje"].ToString(),
                        CantidadReducida = cantidad
                    };
                }
                return new ResultadoReduccionLote
                {
                    Resultado = -99,
                    Mensaje = "Error desconocido"
                };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al reducir lote: " + ex.Message);
            }
        }

        // ==========================================
        // MARCAR LOTE COMO VENCIDO
        // ==========================================

        public ResultadoOperacion MarcarLoteVencido(int idLote)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_MarcarLoteVencido", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdLote", idLote);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["Resultado"]),
                        Mensaje = reader["Mensaje"].ToString()
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al marcar lote como vencido: " + ex.Message);
            }
        }

        // ==========================================
        // ACTUALIZAR LOTES VENCIDOS (PROCESO AUTOMÁTICO)
        // ==========================================

        public ResultadoOperacion ActualizarLotesVencidos()
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ActualizarLotesVencidos", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["Resultado"]),
                        Mensaje = reader["Mensaje"].ToString()
                    };
                }
                return new ResultadoOperacion { Id = 0, Mensaje = "No hay lotes para actualizar" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al actualizar lotes vencidos: " + ex.Message);
            }
        }

        // ==========================================
        // OBTENER MOVIMIENTOS DE UN LOTE
        // ==========================================

        public List<MovimientoLote> ObtenerMovimientosLote(int idLote)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerMovimientosLote", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdLote", idLote);

            var lista = new List<MovimientoLote>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new MovimientoLote
                    {
                        IdMovimiento = Convert.ToInt32(reader["IdMovimiento"]),
                        TipoMovimiento = reader["TipoMovimiento"].ToString(),
                        Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                        FechaMovimiento = Convert.ToDateTime(reader["FechaMovimiento"]),
                        IdVenta = reader["IdVenta"] != DBNull.Value
                            ? Convert.ToInt32(reader["IdVenta"])
                            : (int?)null,
                        FechaVenta = reader["FechaVenta"] != DBNull.Value
                            ? Convert.ToDateTime(reader["FechaVenta"])
                            : (DateTime?)null,
                        IdCompra = reader["IdCompra"] != DBNull.Value
                            ? Convert.ToInt32(reader["IdCompra"])
                            : (int?)null,
                        FechaCompra = reader["FechaCompra"] != DBNull.Value
                            ? Convert.ToDateTime(reader["FechaCompra"])
                            : (DateTime?)null
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener movimientos de lote: " + ex.Message);
            }
        }

        // ==========================================
        // OBTENER LOTES PRÓXIMOS A VENCER
        // ==========================================

        public List<LoteConProducto> ObtenerLotesProximosAVencer()
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerLotesProximosAVencer", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            var lista = new List<LoteConProducto>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new LoteConProducto
                    {
                        IdLote = Convert.ToInt32(reader["IdLote"]),
                        NumeroLote = reader["NumeroLote"].ToString(),
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                        CantidadActual = Convert.ToDecimal(reader["CantidadActual"]),
                        DiasParaVencer = Convert.ToInt32(reader["DiasParaVencer"]),
                        EstadoVencimiento = reader["EstadoVencimiento"].ToString()
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener lotes próximos a vencer: " + ex.Message);
            }
        }

        // ==========================================
        // OBTENER STOCK POR LOTES DE UN PRODUCTO
        // ==========================================

        public StockPorLotes ObtenerStockPorLotes(int idProducto)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerStockPorLotes", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdProducto", idProducto);

            var stock = new StockPorLotes();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Lotes individuales
                while (reader.Read())
                {
                    stock.Lotes.Add(new Lote
                    {
                        IdLote = Convert.ToInt32(reader["IdLote"]),
                        NumeroLote = reader["NumeroLote"].ToString(),
                        FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                        CantidadInicial = Convert.ToDecimal(reader["CantidadInicial"]),
                        CantidadActual = Convert.ToDecimal(reader["CantidadActual"]),
                        FechaIngreso = Convert.ToDateTime(reader["FechaIngreso"]),
                        Estado = reader["Estado"].ToString(),
                        DiasParaVencer = Convert.ToInt32(reader["DiasParaVencer"])
                    });
                }

                // Segundo ResultSet: Resumen
                if (reader.NextResult() && reader.Read())
                {
                    stock.NombreProducto = reader["NombreProducto"].ToString();
                    stock.StockTotal = Convert.ToDecimal(reader["StockTotal"]);
                    stock.StockEnLotes = Convert.ToDecimal(reader["StockEnLotes"]);
                    stock.TotalLotesActivos = Convert.ToInt32(reader["TotalLotesActivos"]);
                }

                return stock;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener stock por lotes: " + ex.Message);
            }
        }

        // ==========================================
        // LISTAR LOTES VENCIDOS CON STOCK
        // ==========================================

        public List<LoteConProducto> ListarLotesVencidosConStock()
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ListarLotesVencidosConStock", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            var lista = new List<LoteConProducto>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var lote = new LoteConProducto
                    {
                        IdLote = Convert.ToInt32(reader["IdLote"]),
                        NumeroLote = reader["NumeroLote"].ToString(),
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                        CantidadActual = Convert.ToDecimal(reader["CantidadActual"]),
                        DiasParaVencer = -Convert.ToInt32(reader["DiasVencido"]), // Negativo porque ya pasó
                        EstadoVencimiento = "VENCIDO"
                    };
                    lista.Add(lote);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al listar lotes vencidos con stock: " + ex.Message);
            }
        }
    }
}