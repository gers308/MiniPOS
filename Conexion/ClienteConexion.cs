using Microsoft.Data.SqlClient;
using System.Data;
using miniPOS.Tablas;

namespace miniPOS.Conexion
{
    public class ClienteConexion
    {
        private readonly ConexionBD conexion = new ConexionBD();

        public DataTable Buscar(string texto)
        {
            DataTable dt = new DataTable();
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "SELECT * FROM Clientes WHERE NombreCompleto LIKE @txt OR DUI LIKE @txt";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.SelectCommand.Parameters.AddWithValue("@txt", "%" + texto + "%");
                da.Fill(dt);
            }
            return dt;
        }

        public bool Insertar(Cliente modelo)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "INSERT INTO Clientes (NombreCompleto, DUI, Telefono, Email) VALUES (@nom, @dui, @tel, @mail)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nom", modelo.NombreCompleto);
                cmd.Parameters.AddWithValue("@dui", (object)modelo.DUI ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tel", (object)modelo.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@mail", (object)modelo.Email ?? DBNull.Value);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}