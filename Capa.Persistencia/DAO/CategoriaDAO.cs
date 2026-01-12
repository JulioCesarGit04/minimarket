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
    public class CategoriaDAO
    {
        private readonly Conexion conexion = new Conexion();

        private static void AddParam(SqlCommand cmd, string name, object? value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public int CrearCategoria(Categoria categoria)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_CrearCategoria", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@NombreCategoria", categoria.NombreCategoria);
            AddParam(cmd, "@Descripcion", categoria.Descripcion);

            try
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al crear categoría: " + ex.Message);
            }
        }

        public int EditarCategoria(Categoria categoria)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_EditarCategoria", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdCategoria", categoria.IdCategoria);
            AddParam(cmd, "@NombreCategoria", categoria.NombreCategoria);
            AddParam(cmd, "@Descripcion", categoria.Descripcion);

            try
            {
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al editar categoría: " + ex.Message);
            }
        }

        public int CambiarEstadoCategoria(int idCategoria, bool estado)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_CambiarEstadoCategoria", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@IdCategoria", idCategoria);
            AddParam(cmd, "@Estado", estado);

            try
            {
                return cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al cambiar estado de categoría: " + ex.Message);
            }
        }

        public List<Categoria> ListarCategorias(bool? estado = null)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ListarCategorias", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddParam(cmd, "@Estado", estado);

            var lista = new List<Categoria>();

            try
            {
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Categoria
                    {
                        IdCategoria = Convert.ToInt32(reader["IdCategoria"]),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        Descripcion = reader["Descripcion"]?.ToString(),
                        Estado = Convert.ToBoolean(reader["Estado"]),
                        FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                        FechaModificacion = reader["FechaModificacion"] != DBNull.Value
                            ? Convert.ToDateTime(reader["FechaModificacion"])
                            : (DateTime?)null
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al listar categorías: " + ex.Message);
            }
        }
        public Categoria ObtenerCategoriaPorId(int idCategoria)
        {
            using var con = conexion.AbrirConexion();
            using var cmd = new SqlCommand("SP_ObtenerCategoriaPorId", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddParam(cmd, "@IdCategoria", idCategoria);

            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Categoria
                    {
                        IdCategoria = Convert.ToInt32(reader["IdCategoria"]),
                        NombreCategoria = reader["NombreCategoria"].ToString(),
                        Descripcion = reader["Descripcion"]?.ToString(),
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
                throw new Exception("Error al obtener categoría: " + ex.Message);
            }
        }
    }
}
