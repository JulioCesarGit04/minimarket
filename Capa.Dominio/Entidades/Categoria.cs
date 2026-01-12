using System;

namespace Capa.Dominio.Entidades
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; }
        public string Descripcion { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }

        public Categoria()
        {
            Estado = true;
            FechaCreacion = DateTime.Now;
        }
    }
}
