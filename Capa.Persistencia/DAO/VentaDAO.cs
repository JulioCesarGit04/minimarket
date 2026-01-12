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
    public class VentaDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public ResultadoOperacion IniciarVenta(int idCaja)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_IniciarVenta", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdCaja", idCaja);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["IdVenta"]),
                        Mensaje = reader["Mensaje"].ToString()
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al iniciar venta: " + ex.Message);
            }
        }

        public ResultadoOperacion FinalizarVenta(int idVenta, string tipoPago, decimal montoPagado)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_FinalizarVenta", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdVenta", idVenta);
            AddParam(cmd, "@TipoPago", tipoPago);
            AddParam(cmd, "@MontoPagado", montoPagado);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["Resultado"]),
                        Mensaje = reader["Mensaje"].ToString(),
                        Total = reader["Total"] != DBNull.Value ? Convert.ToDecimal(reader["Total"]) : 0,
                        MontoPagado = reader["MontoPagado"] != DBNull.Value ? Convert.ToDecimal(reader["MontoPagado"]) : 0,
                        MontoVuelto = reader["MontoVuelto"] != DBNull.Value ? Convert.ToDecimal(reader["MontoVuelto"]) : 0
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al finalizar venta: " + ex.Message);
            }
        }

        public int CancelarVenta(int idVenta)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_CancelarVenta", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdVenta", idVenta);

            try
            {
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al cancelar venta: " + ex.Message);
            }
        }

        public VentaDetalle ObtenerDetalleVenta(int idVenta)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerDetalleVenta", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdVenta", idVenta);

            var ventaDetalle = new VentaDetalle();
            ventaDetalle.Productos = new List<DetalleVenta>();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Productos
                while (reader.Read())
                {
                    ventaDetalle.Productos.Add(new DetalleVenta
                    {
                        IdDetalleVenta = Convert.ToInt32(reader["IdDetalleVenta"]),
                        IdProducto = Convert.ToInt32(reader["IdProducto"]),
                        CodigoBarras = reader["CodigoBarras"].ToString(),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                        PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                        SubTotal = Convert.ToDecimal(reader["SubTotal"])
                    });
                }

                // Segundo ResultSet: Totales
                if (reader.NextResult() && reader.Read())
                {
                    ventaDetalle.SubTotal = Convert.ToDecimal(reader["SubTotal"]);
                    ventaDetalle.Total = Convert.ToDecimal(reader["Total"]);
                }

                return ventaDetalle;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener detalle de venta: " + ex.Message);
            }
        }
    }
}
