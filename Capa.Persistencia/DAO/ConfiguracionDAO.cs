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
    public class ConfiguracionDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public ConfiguracionSistema ObtenerConfiguracion()
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerConfiguracion", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ConfiguracionSistema
                    {
                        IdConfiguracion = Convert.ToInt32(reader["IdConfiguracion"]),
                        NombreMinimarket = reader["NombreMinimarket"].ToString(),
                        Direccion = reader["Direccion"].ToString(),
                        Telefono = reader["Telefono"]?.ToString(),
                        MensajeAgradecimiento = reader["MensajeAgradecimiento"]?.ToString(),
                        DiasAlertaVencimiento = Convert.ToInt32(reader["DiasAlertaVencimiento"])
                    };
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener configuración: " + ex.Message);
            }
        }

        public int ActualizarConfiguracion(ConfiguracionSistema config)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ActualizarConfiguracion", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@NombreMinimarket", config.NombreMinimarket);
            AddParam(cmd, "@Direccion", config.Direccion);
            AddParam(cmd, "@Telefono", config.Telefono);
            AddParam(cmd, "@MensajeAgradecimiento", config.MensajeAgradecimiento);
            AddParam(cmd, "@DiasAlertaVencimiento", config.DiasAlertaVencimiento);

            try
            {
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al actualizar configuración: " + ex.Message);
            }
        }
    }

    // Modelo para ConfiguracionSistema
    public class ConfiguracionSistema
    {
        public int IdConfiguracion { get; set; }
        public string NombreMinimarket { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string MensajeAgradecimiento { get; set; }
        public int DiasAlertaVencimiento { get; set; }
    }
}