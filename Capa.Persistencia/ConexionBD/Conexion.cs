using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Capa.Persistencia.ConexionBD
{
    public class Conexion
    {
        //private readonly string cadena = "Data Source=DESKTOP-GL9OEPL\\SQL2022;Initial Catalog=MinimarketDB;Integrated Security=True;TrustServerCertificate=True";
        private readonly string cadena = "Data Source=DESKTOP-669IRSD\\SQL2022;Initial Catalog=MinimarketDB;Integrated Security=True;TrustServerCertificate=True";

        public SqlConnection AbrirConexion()
        {
            SqlConnection conexion = new SqlConnection(cadena);
            if (conexion.State == ConnectionState.Closed)
                conexion.Open();
            return conexion;
        }

        public void CerrarConexion(SqlConnection conexion)
        {
            if (conexion.State == ConnectionState.Open)
                conexion.Close();
        }
    }
}
