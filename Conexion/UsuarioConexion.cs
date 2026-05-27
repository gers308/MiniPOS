using Microsoft.Data.SqlClient;
using System.Data;
using miniPOS.Tablas;

namespace miniPOS.Conexion
{
    public class UsuarioConexion
    {
        private readonly ConexionBD conexion = new ConexionBD();

        // Listar todos los usuarios para el DataGridView
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "SELECT UsuarioID, Username, NombreCompleto, Rol FROM Usuarios";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.Fill(dt);
            }
            return dt;
        }

        public bool Insertar(Usuario modelo, string password)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "INSERT INTO Usuarios (Username, Password, NombreCompleto, Rol) VALUES (@user, @pass, @nom, @rol)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@user", modelo.Username);
                cmd.Parameters.AddWithValue("@pass", password);
                cmd.Parameters.AddWithValue("@nom", modelo.NombreCompleto);
                cmd.Parameters.AddWithValue("@rol", modelo.Rol);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Editar(Usuario modelo, string nuevaPassword)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "UPDATE Usuarios SET Username=@user, NombreCompleto=@nom, Rol=@rol, Password = CASE WHEN @pass != '' THEN @pass ELSE Password END WHERE UsuarioID = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@user", modelo.Username);
                cmd.Parameters.AddWithValue("@nom", modelo.NombreCompleto);
                cmd.Parameters.AddWithValue("@rol", modelo.Rol);
                cmd.Parameters.AddWithValue("@pass", nuevaPassword);  
                cmd.Parameters.AddWithValue("@id", modelo.UsuarioID);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool Eliminar(int id)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "DELETE FROM Usuarios WHERE UsuarioID = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}