using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Aplicacion.Servicios
{
    public class ServicioCaja
    {
        private readonly CajaDAO cajaDAO;
        private readonly Dominio.ServicioDominio.ServicioCaja servicioCajaDominio;

        public ServicioCaja()
        {
            cajaDAO = new CajaDAO();
            servicioCajaDominio = new Dominio.ServicioDominio.ServicioCaja();
        }

        /// <summary>
        /// Abre una nueva caja con validaciones
        /// </summary>
        public ResultadoOperacion AbrirCaja(decimal montoInicial)
        {
            try
            {
                // Validar monto inicial
                if (!servicioCajaDominio.ValidarMontoApertura(montoInicial))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El monto inicial debe ser mayor o igual a cero"
                    };
                }

                // Verificar que no haya caja abierta
                var cajaAbierta = cajaDAO.ObtenerCajaAbierta();
                if (cajaAbierta != null)
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = $"Ya existe una caja abierta desde {cajaAbierta.FechaApertura:dd/MM/yyyy HH:mm}. Ciérrela primero."
                    };
                }

                var resultado = cajaDAO.AbrirCaja(montoInicial);

                if (resultado.EsExitoso)
                {
                    resultado.Mensaje = $"Caja #{resultado.Id} abierta | Monto inicial: S/ {montoInicial:F2} | Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}";
                }

                return resultado;
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al abrir caja: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Cierra la caja con cálculos y validaciones
        /// </summary>
        public CierreCaja CerrarCaja(int idCaja)
        {
            try
            {
                var cierre = cajaDAO.CerrarCaja(idCaja);

                if (cierre != null)
                {
                    // Calcular información adicional
                    decimal porcentajeGanancia = servicioCajaDominio.CalcularPorcentajeGanancia(
                        cierre.GananciaTotal,
                        cierre.TotalVentas
                    );

                    cierre.Mensaje += $" | Ganancia: {porcentajeGanancia:F2}% | " +
                                    $"Cierre: {DateTime.Now:dd/MM/yyyy HH:mm}";
                }

                return cierre;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al cerrar caja: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene la caja actualmente abierta
        /// </summary>
        public Caja ObtenerCajaAbierta()
        {
            try
            {
                return cajaDAO.ObtenerCajaAbierta();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener caja abierta: {ex.Message}");
            }
        }

        /// <summary>
        /// Valida si hay caja abierta
        /// </summary>
        public bool HayCajaAbierta()
        {
            try
            {
                return cajaDAO.ObtenerCajaAbierta() != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene el estado actual de la caja
        /// </summary>
        public Dictionary<string, object> ObtenerEstadoCaja()
        {
            try
            {
                var caja = cajaDAO.ObtenerCajaAbierta();

                if (caja == null)
                {
                    return new Dictionary<string, object>
                    {
                        ["hayCajaAbierta"] = false,
                        ["mensaje"] = "No hay caja abierta"
                    };
                }

                return new Dictionary<string, object>
                {
                    ["hayCajaAbierta"] = true,
                    ["idCaja"] = caja.IdCaja,
                    ["montoInicial"] = caja.MontoInicial,
                    ["fechaApertura"] = caja.FechaApertura,
                    ["horasAbiertas"] = (DateTime.Now - caja.FechaApertura).TotalHours,
                    ["estado"] = caja.Estado
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener estado de caja: {ex.Message}");
            }
        }

        /// <summary>
        /// Simula el cierre de caja sin cerrarlo
        /// </summary>
        public Dictionary<string, object> SimularCierre(int idCaja)
        {
            try
            {
                var caja = cajaDAO.ObtenerCajaAbierta();
                if (caja == null || caja.IdCaja != idCaja)
                {
                    throw new Exception("La caja no está abierta");
                }

                // Aquí podrías calcular totales actuales sin cerrar
                // Por ahora retornamos información básica
                return new Dictionary<string, object>
                {
                    ["idCaja"] = caja.IdCaja,
                    ["montoInicial"] = caja.MontoInicial,
                    ["fechaApertura"] = caja.FechaApertura,
                    ["mensaje"] = "Cierre simulado - No se han guardado cambios"
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al simular cierre: {ex.Message}");
            }
        }
    }
}
