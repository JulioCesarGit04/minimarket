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
    public class ProductoDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public ResultadoOperacion CrearProducto(Producto producto)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_CrearProducto", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@CodigoBarras", producto.CodigoBarras);
            AddParam(cmd, "@NombreProducto", producto.NombreProducto);
            AddParam(cmd, "@IdCategoria", producto.IdCategoria);
            AddParam(cmd, "@UnidadMedida", producto.UnidadMedida);
            AddParam(cmd, "@PrecioCompra", producto.PrecioCompra);
            AddParam(cmd, "@PrecioVenta", producto.PrecioVenta);
            AddParam(cmd, "@StockActual", producto.StockActual);
            AddParam(cmd, "@StockMinimo", producto.StockMinimo);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["IdProducto"]),
                        Mensaje = reader["Mensaje"].ToString()
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al crear producto: " + ex.Message);
            }
        }

        public ResultadoOperacion EditarProducto(Producto producto)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_EditarProducto", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdProducto", producto.IdProducto);
            AddParam(cmd, "@CodigoBarras", producto.CodigoBarras);
            AddParam(cmd, "@NombreProducto", producto.NombreProducto);
            AddParam(cmd, "@IdCategoria", producto.IdCategoria);
            AddParam(cmd, "@UnidadMedida", producto.UnidadMedida);
            AddParam(cmd, "@PrecioCompra", producto.PrecioCompra);
            AddParam(cmd, "@PrecioVenta", producto.PrecioVenta);
            AddParam(cmd, "@StockMinimo", producto.StockMinimo);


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
                throw new Exception("Error al editar producto: " + ex.Message);
            }
        }

        public int CambiarEstadoProducto(int idProducto, bool estado)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_CambiarEstadoProducto", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdProducto", idProducto);
            AddParam(cmd, "@Estado", estado);

            try
            {
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al cambiar estado de producto: " + ex.Message);
            }
        }

        public List<Producto> ListarProductos(bool? estado = null, int? idCategoria = null)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ListarProductos", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@Estado", estado);
            AddParam(cmd, "@IdCategoria", idCategoria);

            var lista = new List<Producto>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        IdCategoria = Convert.ToInt32(reader["IdCategoria"]),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        UnidadMedida = reader["UnidadMedida"].ToString(),
                        PrecioCompra = Convert.ToDecimal(reader["PrecioCompra"]),
                        PrecioVenta = Convert.ToDecimal(reader["PrecioVenta"]),
                        StockActual = Convert.ToDecimal(reader["StockActual"]),
                        StockMinimo = Convert.ToDecimal(reader["StockMinimo"]),
                        Estado = Convert.ToBoolean(reader["Estado"]),
                        EstadoStock = reader["EstadoStock"].ToString(),
                        EstadoVencimiento = reader["EstadoVencimiento"].ToString()
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al listar productos: " + ex.Message);
            }
        }

        public Producto BuscarProductoPorCodigo(string codigoBarras)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_BuscarProductoPorCodigo", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@CodigoBarras", codigoBarras);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        UnidadMedida = reader["UnidadMedida"].ToString(),
                        PrecioVenta = Convert.ToDecimal(reader["PrecioVenta"]),
                        PrecioCompra = Convert.ToDecimal(reader["PrecioCompra"]),
                        StockActual = Convert.ToDecimal(reader["StockActual"]),
                        Estado = Convert.ToBoolean(reader["Estado"]),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        TieneLotesVencidos = Convert.ToBoolean(reader["TieneLotesVencidos"]),
                        ProximoVencimiento = reader["ProximoVencimiento"] != DBNull.Value
                            ? Convert.ToDateTime(reader["ProximoVencimiento"])
                            : (DateTime?)null
                    };
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al buscar producto: " + ex.Message);
            }
        }

        public List<Producto> BuscarProductoPorNombre(string nombreProducto)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_BuscarProductoPorNombre", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@NombreProducto", nombreProducto);

            var lista = new List<Producto>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        UnidadMedida = reader["UnidadMedida"].ToString(),
                        PrecioVenta = Convert.ToDecimal(reader["PrecioVenta"]),
                        PrecioCompra = Convert.ToDecimal(reader["PrecioCompra"]),
                        StockActual = Convert.ToDecimal(reader["StockActual"]),
                        Estado = Convert.ToBoolean(reader["Estado"]),
                        NombreCategoria = reader["NombreCategoria"].ToString()
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al buscar productos: " + ex.Message);
            }
        }

        public List<Producto> ObtenerProductosStockBajo()
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerProductosStockBajo", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            var lista = new List<Producto>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        UnidadMedida = reader["UnidadMedida"].ToString(),
                        StockActual = Convert.ToDecimal(reader["StockActual"]),
                        StockMinimo = Convert.ToDecimal(reader["StockMinimo"]),
                        CantidadFaltante = Convert.ToDecimal(reader["CantidadFaltante"])
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener productos con stock bajo: " + ex.Message);
            }
        }

        public List<Producto> ObtenerProductosSinStock()
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerProductosSinStock", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            var lista = new List<Producto>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        UnidadMedida = reader["UnidadMedida"].ToString(),
                        StockMinimo = Convert.ToDecimal(reader["StockMinimo"])
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener productos sin stock: " + ex.Message);
            }
        }

        
        public Producto ObtenerProductoPorId(int idProducto)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerProductoPorId", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@IdProducto", idProducto);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        IdCategoria = Convert.ToInt32(reader["IdCategoria"]),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        UnidadMedida = reader["UnidadMedida"].ToString(),
                        PrecioCompra = Convert.ToDecimal(reader["PrecioCompra"]),
                        PrecioVenta = Convert.ToDecimal(reader["PrecioVenta"]),
                        StockActual = Convert.ToDecimal(reader["StockActual"]),
                        StockMinimo = Convert.ToDecimal(reader["StockMinimo"]),
                        Estado = Convert.ToBoolean(reader["Estado"]),
                        FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                        FechaModificacion = reader["FechaModificacion"] != DBNull.Value
                            ? Convert.ToDateTime(reader["FechaModificacion"])
                            : (DateTime?)null
                    };
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener producto: " + ex.Message);
            }
        }

        public List<Producto> ObtenerProductosConLotesProximosVencer()
        {
            try
            {
                var loteDAO = new LoteDAO();
                var lotesProximos = loteDAO.ObtenerLotesProximosAVencer();

                // Agrupar por producto NUEVOOOO
                var productosConLotes = lotesProximos
                    .GroupBy(l => l.IdProducto)
                    .Select(g => {
                        var primerLote = g.OrderBy(l => l.FechaVencimiento).First();
                        return new Producto
                        {
                            IdProducto = primerLote.IdProducto,
                            CodigoBarras = primerLote.CodigoBarras,
                            NombreProducto = primerLote.NombreProducto,
                            NombreCategoria = primerLote.NombreCategoria,
                            ProximoVencimiento = primerLote.FechaVencimiento,
                            EstadoVencimiento = primerLote.EstadoVencimiento
                        };
                    })
                    .ToList();

                return productosConLotes;
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al obtener productos próximos a vencer: " + ex.Message);
            }
        }
    }
}
