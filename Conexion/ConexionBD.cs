using Microsoft.Data.SqlClient; //Se usa el paquete instalado para la conexión con SQL

namespace miniPOS.Conexion
{
    public class ConexionBD
    {
        // La cadena de conexión para  SQL Server, cambiar según el nombre de tu servidor y base de datos

        private readonly string ConexionSQL = "Server=LAPTOP-OMGEHGFU;Database=miniPOS;Integrated Security=True;TrustServerCertificate=True";
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(ConexionSQL);
        }
    }
}
