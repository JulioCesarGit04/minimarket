using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Aplicacion.Servicios
{
    public class ServicioDeclaracionSUNAT
    {
        private readonly DeclaracionSUNATDAO declaracionDAO;

        public ServicioDeclaracionSUNAT()
        {
            declaracionDAO = new DeclaracionSUNATDAO();
        }

        /// <summary>
        /// Lista boletas pendientes de declaración
        /// </summary>
        public List<BoletaPendiente> ListarBoletasPendientes(string periodo = null)
        {
            try
            {
                return declaracionDAO.ListarBoletasPendientes(periodo);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al listar boletas pendientes: {ex.Message}");
            }
        }

        /// <summary>
        /// Crea una nueva declaración para un periodo
        /// </summary>
        public ResultadoDeclaracion CrearDeclaracion(int anio, int mes)
        {
            try
            {
                // Validar año y mes
                if (anio < 2000 || anio > 2100)
                {
                    return new ResultadoDeclaracion
                    {
                        IdDeclaracion = -1,
                        Mensaje = "Año inválido"
                    };
                }

                if (mes < 1 || mes > 12)
                {
                    return new ResultadoDeclaracion
                    {
                        IdDeclaracion = -1,
                        Mensaje = "Mes inválido"
                    };
                }

                // Calcular fechas del periodo
                DateTime fechaInicio = new DateTime(anio, mes, 1);
                DateTime fechaFin = fechaInicio.AddMonths(1).AddDays(-1);
                string periodo = $"{anio:0000}-{mes:00}";

                return declaracionDAO.CrearDeclaracionSUNAT(periodo, fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                return new ResultadoDeclaracion
                {
                    IdDeclaracion = -99,
                    Mensaje = $"Error al crear declaración: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Marca una declaración como declarada
        /// </summary>
        public ResultadoOperacion MarcarComoDeclarada(int idDeclaracion, string observaciones = null)
        {
            try
            {
                return declaracionDAO.MarcarComoDeclarada(idDeclaracion, observaciones);
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al marcar como declarada: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Lista todas las declaraciones
        /// </summary>
        public List<DeclaracionSUNAT> ListarDeclaraciones(string estado = null)
        {
            try
            {
                return declaracionDAO.ListarDeclaraciones(estado);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al listar declaraciones: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene el detalle completo de una declaración
        /// </summary>
        public DetalleDeclaracionSUNAT ObtenerDetalleDeclaracion(int idDeclaracion)
        {
            try
            {
                return declaracionDAO.ObtenerDetalleDeclaracion(idDeclaracion);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener detalle: {ex.Message}");
            }
        }
    }
}
