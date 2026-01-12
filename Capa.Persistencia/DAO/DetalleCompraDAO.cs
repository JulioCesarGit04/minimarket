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
    public class DetalleCompraDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public ResultadoOperacion AgregarProductoCompra(int idCompra, int idProducto, decimal cantidad, decimal precioCompra)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_AgregarProductoCompra", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdCompra", idCompra);
            AddParam(cmd, "@IdProducto", idProducto);
            AddParam(cmd, "@Cantidad", cantidad);
            AddParam(cmd, "@PrecioCompra", precioCompra);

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
                throw new Exception("Error al agregar producto a compra: " + ex.Message);
            }
        }

        public ResultadoOperacion AgregarProductoCompraConLote(
        int idCompra,
        int idProducto,
        decimal cantidad,
        decimal precioCompra,
        DateTime? fechaVencimiento = null)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_AgregarProductoCompraConLote", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@IdCompra", idCompra);
            AddParam(cmd, "@IdProducto", idProducto);
            AddParam(cmd, "@Cantidad", cantidad);
            AddParam(cmd, "@PrecioCompra", precioCompra);
            AddParam(cmd, "@FechaVencimiento", fechaVencimiento);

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
                throw new Exception("Error al agregar producto a compra con lote: " + ex.Message);
            }
        }
    }
}