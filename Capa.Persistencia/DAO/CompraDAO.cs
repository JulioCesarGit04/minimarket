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
    public class CompraDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public ResultadoOperacion RegistrarCompra(string descripcion, string observaciones = null)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_RegistrarCompra", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@Descripcion", descripcion);
            AddParam(cmd, "@Observaciones", observaciones);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["IdCompra"]),
                        Mensaje = reader["Mensaje"].ToString()
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al registrar compra: " + ex.Message);
            }
        }

        public List<Compra> ObtenerHistorialCompras(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerHistorialCompras", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@FechaInicio", fechaInicio);
            AddParam(cmd, "@FechaFin", fechaFin);

            var lista = new List<Compra>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Compra
                    {
                        IdCompra = Convert.ToInt32(reader["IdCompra"]),
                        FechaCompra = Convert.ToDateTime(reader["FechaCompra"]),
                        Descripcion = reader["Descripcion"].ToString(),
                        CostoTotal = Convert.ToDecimal(reader["CostoTotal"]),
                        Observaciones = reader["Observaciones"]?.ToString(),
                        TotalProductos = Convert.ToInt32(reader["TotalProductos"])
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener historial de compras: " + ex.Message);
            }
        }

        public CompraDetalle ObtenerDetalleCompra(int idCompra)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerDetalleCompra", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdCompra", idCompra);

            var compraDetalle = new CompraDetalle();
            compraDetalle.Productos = new List<DetalleCompra>();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Datos de la compra
                if (reader.Read())
                {
                    compraDetalle.IdCompra = Convert.ToInt32(reader["IdCompra"]);
                    compraDetalle.FechaCompra = Convert.ToDateTime(reader["FechaCompra"]);
                    compraDetalle.Descripcion = reader["Descripcion"].ToString();
                    compraDetalle.CostoTotal = Convert.ToDecimal(reader["CostoTotal"]);
                    compraDetalle.Observaciones = reader["Observaciones"]?.ToString();
                }

                // Segundo ResultSet: Productos de la compra
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        compraDetalle.Productos.Add(new DetalleCompra
                        {
                            IdDetalleCompra = Convert.ToInt32(reader["IdDetalleCompra"]),
                            IdProducto = Convert.ToInt32(reader["IdProducto"]),
                            NombreProducto = reader["NombreProducto"].ToString(),
                            CodigoBarras = reader["CodigoBarras"].ToString(),
                            Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                            PrecioCompra = Convert.ToDecimal(reader["PrecioCompra"]),
                            SubTotal = Convert.ToDecimal(reader["SubTotal"])
                        });
                    }
                }

                return compraDetalle;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener detalle de compra: " + ex.Message);
            }
        }
    }
}
