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
    public class BoletaDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public ResultadoOperacion GenerarBoleta(int idVenta)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_GenerarBoleta", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdVenta", idVenta);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["IdBoleta"]),
                        Mensaje = reader["Mensaje"].ToString(),
                        NumeroBoleta = reader["NumeroBoleta"].ToString()
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al generar boleta: " + ex.Message);
            }
        }

        public BoletaCompleta ObtenerDatosBoleta(int idBoleta)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerDatosBoleta", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdBoleta", idBoleta);

            var boletaCompleta = new BoletaCompleta();
            boletaCompleta.Productos = new List<ProductoBoleta>();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Datos de la boleta
                if (reader.Read())
                {
                    boletaCompleta.IdBoleta = Convert.ToInt32(reader["IdBoleta"]);
                    boletaCompleta.NumeroBoleta = reader["NumeroBoleta"].ToString();
                    boletaCompleta.NombreMinimarket = reader["NombreMinimarket"].ToString();
                    boletaCompleta.DireccionMinimarket = reader["DireccionMinimarket"].ToString();
                    boletaCompleta.NombreCliente = reader["NombreCliente"]?.ToString();
                    boletaCompleta.FechaEmision = Convert.ToDateTime(reader["FechaEmision"]);
                    boletaCompleta.Total = Convert.ToDecimal(reader["Total"]);
                    boletaCompleta.MontoPagado = Convert.ToDecimal(reader["MontoPagado"]);
                    boletaCompleta.MontoVuelto = Convert.ToDecimal(reader["MontoVuelto"]);
                    boletaCompleta.MensajeAgradecimiento = reader["MensajeAgradecimiento"]?.ToString();
                    boletaCompleta.TipoPago = reader["TipoPago"].ToString();
                }

                // Segundo ResultSet: Detalle de productos
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        boletaCompleta.Productos.Add(new ProductoBoleta
                        {
                            NombreProducto = reader["NombreProducto"].ToString(),
                            Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                            PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                            SubTotal = Convert.ToDecimal(reader["SubTotal"])
                        });
                    }
                }

                return boletaCompleta;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener datos de boleta: " + ex.Message);
            }
        }

        public int? BuscarBoletaPorNumero(string numeroBoleta)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_BuscarBoletaPorNumero", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@NumeroBoleta", numeroBoleta);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return Convert.ToInt32(reader["IdBoleta"]);
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al buscar boleta: " + ex.Message);
            }
        }

        public ResultadoOperacion GenerarBoletaDeclarable(int idVenta, string dniCliente, string nombreCliente)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_GenerarBoletaDeclarable", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@IdVenta", idVenta);
            AddParam(cmd, "@DNICliente", dniCliente);
            AddParam(cmd, "@NombreCliente", nombreCliente);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["IdBoleta"]),
                        Mensaje = reader["Mensaje"].ToString(),
                        NumeroBoleta = reader["NumeroBoleta"].ToString()
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al generar boleta declarable: " + ex.Message);
            }
        }
    }
}
