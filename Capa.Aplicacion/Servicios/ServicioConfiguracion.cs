using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Aplicacion.Servicios
{
    public class ServicioConfiguracion
    {
        private readonly ConfiguracionDAO configuracionDAO;
        private readonly Dominio.ServicioDominio.ServicioConfiguracion servicioConfigDominio;

        public ServicioConfiguracion()
        {
            configuracionDAO = new ConfiguracionDAO();
            servicioConfigDominio = new Dominio.ServicioDominio.ServicioConfiguracion();
        }

        /// <summary>
        /// Obtiene la configuración actual del sistema
        /// </summary>
        public Persistencia.DAO.ConfiguracionSistema ObtenerConfiguracion()
        {
            try
            {
                return configuracionDAO.ObtenerConfiguracion();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener configuración: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza la configuración del sistema con validaciones
        /// </summary>
        public ResultadoOperacion ActualizarConfiguracion(Persistencia.DAO.ConfiguracionSistema config)
        {
            try
            {
                // Validar nombre del minimarket
                if (!servicioConfigDominio.ValidarNombreMinimarket(config.NombreMinimarket))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El nombre del minimarket es obligatorio y no debe exceder 200 caracteres"
                    };
                }

                // Validar dirección
                if (!servicioConfigDominio.ValidarDireccion(config.Direccion))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "La dirección es obligatoria y no debe exceder 255 caracteres"
                    };
                }

                // Validar teléfono (opcional)
                if (!string.IsNullOrEmpty(config.Telefono) && !servicioConfigDominio.ValidarTelefono(config.Telefono))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El teléfono debe tener entre 7 y 15 dígitos"
                    };
                }

                // Validar mensaje de agradecimiento
                if (!servicioConfigDominio.ValidarMensajeAgradecimiento(config.MensajeAgradecimiento))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El mensaje de agradecimiento no debe exceder 500 caracteres"
                    };
                }

                // Validar y ajustar días de alerta
                if (!servicioConfigDominio.ValidarDiasAlerta(config.DiasAlertaVencimiento))
                {
                    config.DiasAlertaVencimiento = servicioConfigDominio.AjustarDiasAlerta(config.DiasAlertaVencimiento);
                }

                // Formatear datos
                if (!string.IsNullOrEmpty(config.Telefono))
                {
                    config.Telefono = servicioConfigDominio.FormatearTelefono(config.Telefono);
                }

                config.Direccion = servicioConfigDominio.FormatearDireccion(config.Direccion);

                // Actualizar
                int resultado = configuracionDAO.ActualizarConfiguracion(config);

                return new ResultadoOperacion
                {
                    Id = resultado,
                    Mensaje = resultado > 0
                        ? "Configuración actualizada exitosamente"
                        : "No se pudo actualizar la configuración"
                };
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al actualizar configuración: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Genera un mensaje de agradecimiento predeterminado
        /// </summary>
        public string GenerarMensajePredeterminado()
        {
            try
            {
                var config = configuracionDAO.ObtenerConfiguracion();
                return servicioConfigDominio.GenerarMensajeAgradecimientoPredeterminado(config?.NombreMinimarket);
            }
            catch (Exception ex)
            {
                return "¡Gracias por su compra!";
            }
        }

        /// <summary>
        /// Obtiene los días de alerta de vencimiento configurados
        /// </summary>
        public int ObtenerDiasAlerta()
        {
            try
            {
                var config = configuracionDAO.ObtenerConfiguracion();
                return config?.DiasAlertaVencimiento ?? 7;
            }
            catch
            {
                return 7; // Valor por defecto
            }
        }
    }
}
