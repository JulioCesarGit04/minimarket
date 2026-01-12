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
    public class CajaDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public ResultadoOperacion AbrirCaja(decimal montoInicial)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_AbrirCaja", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@MontoInicial", montoInicial);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoOperacion
                    {
                        Id = Convert.ToInt32(reader["IdCaja"]),
                        Mensaje = reader["Mensaje"].ToString()
                    };
                }
                return new ResultadoOperacion { Id = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al abrir caja: " + ex.Message);
            }
        }

        public CierreCaja CerrarCaja(int idCaja)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_CerrarCaja", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdCaja", idCaja);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new CierreCaja
                    {
                        IdCaja = Convert.ToInt32(reader["IdCaja"]),
                        MontoInicial = Convert.ToDecimal(reader["MontoInicial"]),
                        TotalVentas = Convert.ToDecimal(reader["TotalVentas"]),
                        GananciaTotal = Convert.ToDecimal(reader["GananciaTotal"]),
                        MontoFinal = Convert.ToDecimal(reader["MontoFinal"]),
                        Mensaje = reader["Mensaje"].ToString()
                    };
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al cerrar caja: " + ex.Message);
            }
        }

        public Caja ObtenerCajaAbierta()
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerCajaAbierta", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Caja
                    {
                        IdCaja = Convert.ToInt32(reader["IdCaja"]),
                        MontoInicial = Convert.ToDecimal(reader["MontoInicial"]),
                        FechaApertura = Convert.ToDateTime(reader["FechaApertura"]),
                        Estado = reader["Estado"].ToString()
                    };
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener caja abierta: " + ex.Message);
            }
        }
    }
}
