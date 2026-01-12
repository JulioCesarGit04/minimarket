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
    public class DetalleVentaDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public ResultadoOperacion AgregarProducto(int idVenta, int idProducto, decimal cantidad)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_AgregarProductoVenta", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdVenta", idVenta);
            AddParam(cmd, "@IdProducto", idProducto);
            AddParam(cmd, "@Cantidad", cantidad);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["Resultado"]),
                        Mensaje = reader["Mensaje"].ToString(),
                        SubTotal = reader["SubTotal"] != DBNull.Value ? Convert.ToDecimal(reader["SubTotal"]) : 0
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al agregar producto: " + ex.Message);
            }
        }

        public int QuitarProducto(int idVenta, int idProducto, bool quitarTodo = true, decimal cantidadQuitar = 1)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_QuitarProductoVenta", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdVenta", idVenta);
            AddParam(cmd, "@IdProducto", idProducto);
            AddParam(cmd, "@QuitarTodo", quitarTodo);
            AddParam(cmd, "@CantidadQuitar", cantidadQuitar);

            try
            {
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al quitar producto: " + ex.Message);
            }
        }

        public ResultadoOperacion AgregarProductoConLotes(int idVenta, int idProducto, decimal cantidad)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_AgregarProductoVentaConLotes", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@IdVenta", idVenta);
            AddParam(cmd, "@IdProducto", idProducto);
            AddParam(cmd, "@Cantidad", cantidad);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["Resultado"]),
                        Mensaje = reader["Mensaje"].ToString(),
                        SubTotal = reader["SubTotal"] != DBNull.Value ? Convert.ToDecimal(reader["SubTotal"]) : 0
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al agregar producto con lotes: " + ex.Message);
            }
        }
    }
}
