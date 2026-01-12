using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Aplicacion.Servicios
{
    public class ServicioReporte
    {
        private readonly ReporteDAO reporteDAO;
        private readonly Dominio.ServicioDominio.ServicioReporte servicioReporteDominio;

        public ServicioReporte()
        {
            reporteDAO = new ReporteDAO();
            servicioReporteDominio = new Dominio.ServicioDominio.ServicioReporte();
        }

        /// <summary>
        /// Genera reporte de ventas por rango de fechas
        /// </summary>
        public List<ReporteVentasFecha> ReporteVentasPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                ValidarRangoFechas(fechaInicio, fechaFin);
                return reporteDAO.ReporteVentasPorFecha(fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar reporte: {ex.Message}");
            }
        }

        /// <summary>
        /// Genera reporte de ventas diarias con análisis
        /// </summary>
        public Dictionary<string, object> ReporteVentasDiariasConAnalisis(DateTime fecha)
        {
            try
            {
                var ventas = reporteDAO.ReporteVentasDiarias(fecha);

                decimal totalVentas = ventas.Sum(v => v.Total);
                decimal totalGanancias = ventas.Sum(v => v.Ganancia);
                int numeroVentas = ventas.Count;

                return new Dictionary<string, object>
                {
                    ["fecha"] = fecha,
                    ["ventas"] = ventas,
                    ["totalVentas"] = totalVentas,
                    ["totalGanancias"] = totalGanancias,
                    ["numeroVentas"] = numeroVentas,
                    ["ticketPromedio"] = servicioReporteDominio.CalcularTicketPromedio(totalVentas, numeroVentas),
                    ["margenOperativo"] = servicioReporteDominio.CalcularMargenOperativo(totalGanancias, totalVentas)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar reporte diario: {ex.Message}");
            }
        }

        /// <summary>
        /// Genera reporte semanal
        /// </summary>
        public List<ReporteVentaSemanal> ReporteVentasSemanales(DateTime fechaInicio)
        {
            try
            {
                return reporteDAO.ReporteVentasSemanales(fechaInicio);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar reporte semanal: {ex.Message}");
            }
        }

        /// <summary>
        /// Genera reporte mensual completo
        /// </summary>
        public ReporteVentaMensual ReporteVentasMensuales(int anio, int mes)
        {
            try
            {
                ValidarAnioMes(anio, mes);
                return reporteDAO.ReporteVentasMensuales(anio, mes);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar reporte mensual: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene los productos más vendidos
        /// </summary>
        public List<ProductoMasVendido> ObtenerProductosMasVendidos(DateTime? fechaInicio = null, DateTime? fechaFin = null, int top = 10)
        {
            try
            {
                return reporteDAO.ReporteProductosMasVendidos(fechaInicio, fechaFin, top);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener productos más vendidos: {ex.Message}");
            }
        }

        /// <summary>
        /// Genera reporte de ingresos vs gastos
        /// </summary>
        public ReporteIngresosGastos ReporteIngresosGastos(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                ValidarRangoFechas(fechaInicio, fechaFin);
                return reporteDAO.ReporteIngresosGastos(fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar reporte de ingresos/gastos: {ex.Message}");
            }
        }

        /// <summary>
        /// Genera dashboard con métricas clave
        /// </summary>
        public Dictionary<string, object> GenerarDashboard(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var reporteIngresos = reporteDAO.ReporteIngresosGastos(fechaInicio, fechaFin);
                var productosTop = reporteDAO.ReporteProductosMasVendidos(fechaInicio, fechaFin, 5);
                var ventasPorFecha = reporteDAO.ReporteVentasPorFecha(fechaInicio, fechaFin);

                int diasPeriodo = (fechaFin - fechaInicio).Days + 1;
                decimal promedioVentasDiarias = servicioReporteDominio.CalcularPromedioVentasDiarias(
                    reporteIngresos.TotalIngresos,
                    diasPeriodo
                );

                return new Dictionary<string, object>
                {
                    ["periodo"] = $"{fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}",
                    ["totalIngresos"] = reporteIngresos.TotalIngresos,
                    ["totalGastos"] = reporteIngresos.TotalGastos,
                    ["gananciaNeta"] = reporteIngresos.GananciaNeta,
                    ["margenOperativo"] = servicioReporteDominio.CalcularMargenOperativo(reporteIngresos.GananciaNeta, reporteIngresos.TotalIngresos),
                    ["promedioVentasDiarias"] = promedioVentasDiarias,
                    ["productosTop5"] = productosTop,
                    ["tendenciaVentas"] = CalcularTendenciaVentas(ventasPorFecha)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar dashboard: {ex.Message}");
            }
        }

        public ReporteDiaCaja ReportePorDiaCaja(int idCaja)
        {
            try
            {
                if (idCaja <= 0)
                    throw new ArgumentException("Id de caja inválido");

                return reporteDAO.ReportePorDiaCaja(idCaja);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar reporte por día de caja: {ex.Message}");
            }
        }

        #region Métodos Privados

        private void ValidarRangoFechas(DateTime inicio, DateTime fin)
        {
            if (inicio > fin)
            {
                throw new ArgumentException("La fecha de inicio no puede ser mayor a la fecha fin");
            }

            if ((fin - inicio).Days > 365)
            {
                throw new ArgumentException("El rango de fechas no puede ser mayor a un año");
            }
        }

        private void ValidarAnioMes(int anio, int mes)
        {
            if (anio < 2000 || anio > 2100)
            {
                throw new ArgumentException("Año inválido");
            }

            if (mes < 1 || mes > 12)
            {
                throw new ArgumentException("Mes inválido");
            }
        }

        private string CalcularTendenciaVentas(List<ReporteVentasFecha> ventas)
        {
            if (ventas.Count < 2)
                return "INSUFICIENTE";

            var primeraQuincena = ventas.Take(ventas.Count / 2).Sum(v => v.TotalIngresos);
            var segundaQuincena = ventas.Skip(ventas.Count / 2).Sum(v => v.TotalIngresos);

            return servicioReporteDominio.DeterminarTendencia(segundaQuincena, primeraQuincena);
        }

        #endregion
    }
}
