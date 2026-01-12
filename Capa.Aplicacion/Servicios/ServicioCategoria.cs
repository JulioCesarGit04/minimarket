using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Aplicacion.Servicios
{
    public class ServicioCategoria
    {
        private readonly CategoriaDAO categoriaDAO;

        public ServicioCategoria()
        {
            categoriaDAO = new CategoriaDAO();
        }

        /// <summary>
        /// Crea una nueva categoría
        /// </summary>
        public ResultadoOperacion CrearCategoria(Categoria categoria)
        {
            try
            {
                // Validar nombre
                if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El nombre de la categoría es obligatorio"
                    };
                }

                int id = categoriaDAO.CrearCategoria(categoria);

                return new ResultadoOperacion
                {
                    Id = id,
                    Mensaje = id > 0 ? "Categoría creada exitosamente" : "Error al crear categoría"
                };
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al crear categoría: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Edita una categoría existente
        /// </summary>
        public ResultadoOperacion EditarCategoria(Categoria categoria)
        {
            try
            {
                // Validar nombre
                if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El nombre de la categoría es obligatorio"
                    };
                }

                int resultado = categoriaDAO.EditarCategoria(categoria);

                return new ResultadoOperacion
                {
                    Id = resultado,
                    Mensaje = resultado > 0 ? "Categoría actualizada exitosamente" : "Error al actualizar categoría"
                };
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al editar categoría: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Cambia el estado de una categoría
        /// </summary>
        public ResultadoOperacion CambiarEstadoCategoria(int idCategoria, bool estado)
        {
            try
            {
                int resultado = categoriaDAO.CambiarEstadoCategoria(idCategoria, estado);

                return new ResultadoOperacion
                {
                    Id = resultado,
                    Mensaje = resultado > 0
                        ? $"Categoría {(estado ? "activada" : "desactivada")} correctamente"
                        : "Error al cambiar estado"
                };
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al cambiar estado: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Lista categorías
        /// </summary>
        public List<Categoria> ListarCategorias(bool? estado = null)
        {
            try
            {
                return categoriaDAO.ListarCategorias(estado);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al listar categorías: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene una categoría por ID
        /// </summary>
        public Categoria ObtenerCategoriaPorId(int idCategoria)
        {
            try
            {
                return categoriaDAO.ObtenerCategoriaPorId(idCategoria);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener categoría: {ex.Message}");
            }
        }
    }
}
