using Capa.Dominio.Entidades;
using Capa.Persistencia.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Aplicacion.Servicios
{
    public class ServicioBoleta
    {
        private readonly BoletaDAO boletaDAO;

        public ServicioBoleta()
        {
            boletaDAO = new BoletaDAO();
        }

        /// <summary>
        /// Genera una boleta simple (nota de venta)
        /// </summary>
        public ResultadoOperacion GenerarBoleta(int idVenta)
        {
            try
            {
                return boletaDAO.GenerarBoleta(idVenta);
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al generar boleta: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Genera una boleta declarable (requiere DNI)
        /// </summary>
        public ResultadoOperacion GenerarBoletaDeclarable(int idVenta, string dniCliente, string nombreCliente)
        {
            try
            {
                // Validar DNI
                if (!ValidarDNI(dniCliente))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El DNI debe tener 8 dígitos"
                    };
                }

                // Validar nombre
                if (string.IsNullOrWhiteSpace(nombreCliente))
                {
                    return new ResultadoOperacion
                    {
                        Id = -1,
                        Mensaje = "El nombre del cliente es obligatorio para boletas declarables"
                    };
                }

                return boletaDAO.GenerarBoletaDeclarable(idVenta, dniCliente.Trim(), nombreCliente.Trim());
            }
            catch (Exception ex)
            {
                return new ResultadoOperacion
                {
                    Id = -99,
                    Mensaje = $"Error al generar boleta declarable: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Obtiene los datos completos de una boleta para impresión
        /// </summary>
        public BoletaCompleta ObtenerDatosParaImprimir(int idBoleta)
        {
            try
            {
                return boletaDAO.ObtenerDatosBoleta(idBoleta);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener datos de boleta: {ex.Message}");
            }
        }

        /// <summary>
        /// Busca una boleta por su número para reimpresión
        /// </summary>
        public BoletaCompleta BuscarBoletaParaReimprimir(string numeroBoleta)
        {
            try
            {
                var idBoleta = boletaDAO.BuscarBoletaPorNumero(numeroBoleta);

                if (!idBoleta.HasValue)
                {
                    throw new Exception($"No se encontró la boleta '{numeroBoleta}'");
                }

                return boletaDAO.ObtenerDatosBoleta(idBoleta.Value);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar boleta: {ex.Message}");
            }
        }

        /// <summary>
        /// Genera el contenido de la boleta en formato texto para impresión
        /// </summary>
        public string GenerarTextoParaImpresion(BoletaCompleta boleta)
        {
            try
            {
                var texto = new System.Text.StringBuilder();

                // Encabezado
                texto.AppendLine(CentrarTexto(boleta.NombreMinimarket, 40));
                texto.AppendLine(CentrarTexto(boleta.DireccionMinimarket, 40));
                texto.AppendLine(new string('=', 40));
                texto.AppendLine($"Boleta: {boleta.NumeroBoleta}");
                texto.AppendLine($"Fecha: {boleta.FechaEmision:dd/MM/yyyy HH:mm}");

                if (!string.IsNullOrEmpty(boleta.NombreCliente))
                {
                    texto.AppendLine($"Cliente: {boleta.NombreCliente}");
                }

                texto.AppendLine(new string('-', 40));

                // Productos
                foreach (var producto in boleta.Productos)
                {
                    texto.AppendLine($"{producto.NombreProducto}");
                    texto.AppendLine($"  {producto.Cantidad} x S/ {producto.PrecioUnitario:F2} = S/ {producto.SubTotal:F2}");
                }

                texto.AppendLine(new string('-', 40));

                // Totales
                texto.AppendLine($"TOTAL:           S/ {boleta.Total:F2}");
                texto.AppendLine($"Pagado:          S/ {boleta.MontoPagado:F2}");
                texto.AppendLine($"Vuelto:          S/ {boleta.MontoVuelto:F2}");
                texto.AppendLine($"Tipo Pago:       {boleta.TipoPago}");

                texto.AppendLine(new string('=', 40));

                // Mensaje final
                if (!string.IsNullOrEmpty(boleta.MensajeAgradecimiento))
                {
                    texto.AppendLine(CentrarTexto(boleta.MensajeAgradecimiento, 40));
                }

                return texto.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar texto: {ex.Message}");
            }
        }

        #region Métodos Privados

        private bool ValidarDNI(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
                return false;

            dni = dni.Trim();
            return dni.Length == 8 && long.TryParse(dni, out _);
        }

        private string CentrarTexto(string texto, int ancho)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            if (texto.Length >= ancho)
                return texto;

            int espaciosIzq = (ancho - texto.Length) / 2;
            return new string(' ', espaciosIzq) + texto;
        }

        #endregion
    }
}
