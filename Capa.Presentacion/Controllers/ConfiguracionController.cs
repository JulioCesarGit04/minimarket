using Microsoft.AspNetCore.Http;
using Capa.Aplicacion.Servicios;
using Capa.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace Capa.Presentacion.Controllers
{
    public class ConfiguracionController : Controller
    {
        private readonly ServicioConfiguracion _servicioConfiguracion;

        public ConfiguracionController(ServicioConfiguracion servicioConfiguracion)
        {
            _servicioConfiguracion = servicioConfiguracion;
        }

        // Menú principal
        public IActionResult Index()
        {
            return View();
        }

        // Datos del negocio
        [HttpGet]
        public IActionResult DatosNegocio()
        {
            try
            {
                var config = _servicioConfiguracion.ObtenerConfiguracion();
                return View(config);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }

        // Actualizar datos del negocio
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DatosNegocio(Capa.Persistencia.DAO.ConfiguracionSistema config)
        {
            try
            {
                var resultado = _servicioConfiguracion.ActualizarConfiguracion(config);

                if (resultado.EsExitoso)
                {
                    TempData["Success"] = resultado.Mensaje;
                }
                else
                {
                    TempData["Error"] = resultado.Mensaje;
                }

                return View(config);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View(config);
            }
        }

        // Usuarios (futuro)
        public IActionResult Usuarios()
        {
            TempData["Info"] = "Esta funcionalidad estará disponible próximamente";
            return View();
        }

        // Parámetros del sistema
        public IActionResult Parametros()
        {
            try
            {
                var config = _servicioConfiguracion.ObtenerConfiguracion();
                return View(config);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return View();
            }
        }
    }
}
