using Capa.Dominio.Entidades;
using Capa.Persistencia.ConexionBD;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace Capa.Persistencia.DAO
{
    public class DeclaracionSUNATDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public List<BoletaPendiente> ListarBoletasPendientes(string periodo = null)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ListarBoletasPendientes", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@Periodo", periodo);

            var lista = new List<BoletaPendiente>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new BoletaPendiente
                    {
                        IdBoleta = Convert.ToInt32(reader["IdBoleta"]),
                        NumeroBoleta = reader["NumeroBoleta"].ToString(),
                        FechaEmision = Convert.ToDateTime(reader["FechaEmision"]),
                        DNICliente = reader["DNICliente"].ToString(),
                        NombreCliente = reader["NombreCliente"]?.ToString(),
                        Total = Convert.ToDecimal(reader["Total"]),
                        EstadoDeclaracion = reader["EstadoDeclaracion"].ToString(),
                        Periodo = reader["Periodo"].ToString()
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al listar boletas pendientes: " + ex.Message);
            }
        }

        public ResultadoDeclaracion CrearDeclaracionSUNAT(string periodo, DateTime fechaInicio, DateTime fechaFin)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_CrearDeclaracionSUNAT", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@Periodo", periodo);
            AddParam(cmd, "@FechaInicio", fechaInicio);
            AddParam(cmd, "@FechaFin", fechaFin);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new ResultadoDeclaracion
                    {
                        IdDeclaracion = Convert.ToInt32(reader["IdDeclaracion"]),
                        TotalBoletas = Convert.ToInt32(reader["TotalBoletas"]),
                        TotalVentas = Convert.ToDecimal(reader["TotalVentas"]),
                        Mensaje = reader["Mensaje"].ToString()
                    };
                }
                return new ResultadoDeclaracion { IdDeclaracion = -99, Mensaje = "Error desconocido" };
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al crear declaración SUNAT: " + ex.Message);
            }
        }

        public ResultadoOperacion MarcarComoDeclarada(int idDeclaracion, string observaciones = null)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_MarcarDeclaracionComoDeclarada", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@IdDeclaracion", idDeclaracion);
            AddParam(cmd, "@Observaciones", observaciones);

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
                throw new Exception("Error al marcar declaración como declarada: " + ex.Message);
            }
        }

        public List<DeclaracionSUNAT> ListarDeclaraciones(string estado = null)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ListarDeclaracionesSUNAT", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@Estado", estado);

            var lista = new List<DeclaracionSUNAT>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new DeclaracionSUNAT
                    {
                        IdDeclaracion = Convert.ToInt32(reader["IdDeclaracion"]),
                        Periodo = reader["Periodo"].ToString(),
                        FechaInicio = Convert.ToDateTime(reader["FechaInicio"]),
                        FechaFin = Convert.ToDateTime(reader["FechaFin"]),
                        TotalVentas = Convert.ToDecimal(reader["TotalVentas"]),
                        TotalBoletasEmitidas = Convert.ToInt32(reader["TotalBoletasEmitidas"]),
                        Estado = reader["Estado"].ToString(),
                        FechaDeclaracion = reader["FechaDeclaracion"] != DBNull.Value
                            ? Convert.ToDateTime(reader["FechaDeclaracion"])
                            : (DateTime?)null,
                        Observaciones = reader["Observaciones"]?.ToString(),
                        FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"])
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al listar declaraciones SUNAT: " + ex.Message);
            }
        }

        public DetalleDeclaracionSUNAT ObtenerDetalleDeclaracion(int idDeclaracion)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerDetalleDeclaracion", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@IdDeclaracion", idDeclaracion);

            var detalle = new DetalleDeclaracionSUNAT();
            detalle.Boletas = new List<BoletaDeclaracion>();

            try
            {
                using var reader = cmd.ExecuteReader();

                // Primer ResultSet: Datos de la declaración
                if (reader.Read())
                {
                    detalle.IdDeclaracion = Convert.ToInt32(reader["IdDeclaracion"]);
                    detalle.Periodo = reader["Periodo"].ToString();
                    detalle.FechaInicio = Convert.ToDateTime(reader["FechaInicio"]);
                    detalle.FechaFin = Convert.ToDateTime(reader["FechaFin"]);
                    detalle.TotalVentas = Convert.ToDecimal(reader["TotalVentas"]);
                    detalle.TotalBoletasEmitidas = Convert.ToInt32(reader["TotalBoletasEmitidas"]);
                    detalle.Estado = reader["Estado"].ToString();
                    detalle.FechaDeclaracion = reader["FechaDeclaracion"] != DBNull.Value
                        ? Convert.ToDateTime(reader["FechaDeclaracion"])
                        : (DateTime?)null;
                    detalle.Observaciones = reader["Observaciones"]?.ToString();
                    detalle.FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]);
                }

                // Segundo ResultSet: Boletas
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        detalle.Boletas.Add(new BoletaDeclaracion
                        {
                            IdBoleta = Convert.ToInt32(reader["IdBoleta"]),
                            NumeroBoleta = reader["NumeroBoleta"].ToString(),
                            FechaEmision = Convert.ToDateTime(reader["FechaEmision"]),
                            DNICliente = reader["DNICliente"].ToString(),
                            NombreCliente = reader["NombreCliente"]?.ToString(),
                            Total = Convert.ToDecimal(reader["Total"]),
                            EstadoDeclaracion = reader["EstadoDeclaracion"].ToString()
                        });
                    }
                }

                return detalle;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener detalle de declaración: " + ex.Message);
            }
        }
    }
}