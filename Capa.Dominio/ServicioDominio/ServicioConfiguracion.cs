using System;

namespace Capa.Dominio.ServicioDominio
{
    public class ServicioConfiguracion
    {
        private const int DIAS_ALERTA_MINIMO = 1;
        private const int DIAS_ALERTA_MAXIMO = 365;
        private const int LONGITUD_MAXIMA_MENSAJE = 500;

        public bool ValidarDiasAlerta(int dias)
        {
            return dias >= DIAS_ALERTA_MINIMO && dias <= DIAS_ALERTA_MAXIMO;
        }

        public int AjustarDiasAlerta(int dias)
        {
            if (dias < DIAS_ALERTA_MINIMO)
                return DIAS_ALERTA_MINIMO;

            if (dias > DIAS_ALERTA_MAXIMO)
                return DIAS_ALERTA_MAXIMO;

            return dias;
        }

        public bool ValidarTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return true; // Opcional

            string telefonoLimpio = LimpiarTelefono(telefono);

            // Validar que contenga solo números y tenga longitud válida (7-15 dígitos)
            return telefonoLimpio.Length >= 7 &&
                   telefonoLimpio.Length <= 15 &&
                   long.TryParse(telefonoLimpio, out _);
        }

        public string FormatearTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return string.Empty;

            string telefonoLimpio = LimpiarTelefono(telefono);

            // Formato: XXX-XXX-XXX para Perú (9 dígitos)
            if (telefonoLimpio.Length == 9)
            {
                return $"{telefonoLimpio.Substring(0, 3)}-{telefonoLimpio.Substring(3, 3)}-{telefonoLimpio.Substring(6, 3)}";
            }

            return telefonoLimpio;
        }

        public bool ValidarMensajeAgradecimiento(string mensaje)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
                return true; // Opcional

            return mensaje.Length <= LONGITUD_MAXIMA_MENSAJE;
        }

        public string GenerarMensajeAgradecimientoPredeterminado(string nombreMinimarket)
        {
            if (string.IsNullOrWhiteSpace(nombreMinimarket))
                return "¡Gracias por su compra!";

            return $"¡Gracias por su compra en {nombreMinimarket}!";
        }

        public bool ValidarNombreMinimarket(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return false;

            return nombre.Length <= 200;
        }

        public bool ValidarDireccion(string direccion)
        {
            if (string.IsNullOrWhiteSpace(direccion))
                return false;

            return direccion.Length <= 255;
        }

        private string LimpiarTelefono(string telefono)
        {
            return telefono.Trim()
                          .Replace("-", "")
                          .Replace(" ", "")
                          .Replace("(", "")
                          .Replace(")", "");
        }

        public string FormatearDireccion(string direccion)
        {
            if (string.IsNullOrWhiteSpace(direccion))
                return string.Empty;

            // Capitalizar primera letra de cada palabra
            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(direccion.ToLower());
        }
    }
}