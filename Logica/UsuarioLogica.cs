using Microsoft.Data.SqlClient;
using miniPOS.Conexion;
using miniPOS.Tablas;

namespace miniPOS.Logica
{
    public class UsuarioLogica
    {
        // Conexiones necesarias para eliminar, insertar y editar usuarios
        private readonly ConexionBD conexion = new ConexionBD();
        private readonly UsuarioConexion _usuarioConn = new UsuarioConexion();

        // Valida las credenciales en el Login
        public Usuario? Autenticar(string username, string password)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string query = "SELECT UsuarioID, Username, NombreCompleto, Rol FROM Usuarios WHERE Username = @user AND Password = @pass";

                using (var comando = new SqlCommand(query, con))
                {
                    comando.Parameters.AddWithValue("@user", username);
                    comando.Parameters.AddWithValue("@pass", password);

                    con.Open();

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Usuario
                            {
                                UsuarioID = Convert.ToInt32(reader["UsuarioID"]),
                                Username = reader["Username"].ToString() ?? string.Empty,
                                NombreCompleto = reader["NombreCompleto"].ToString() ?? string.Empty,
                                Rol = reader["Rol"].ToString() ?? string.Empty,
                            };
                        }
                    }
                }
            }

            return null;
        }

        // Elimina un usuario aplicando restricciones
        public bool EliminarUsuario(int idUsuarioEliminar, int idUsuarioLogueado, out string mensajeError)
        {
            mensajeError = string.Empty;

            // 1. Regla de negocio: Evitar autoeliminación
            if (idUsuarioEliminar == idUsuarioLogueado)
            {
                mensajeError = "No puedes eliminar tu propia cuenta.";
                return false;
            }

            // Nota: Para mantener tu código simple sin rehacer las consultas de conteo de admins, 
            // dejamos las validaciones aquí utilizando la conexión temporal que ya tenías, 
            // pero el bloque final del DELETE cambia por completo.

            using (var con = new ConexionBD().ObtenerConexion())
            {
                con.Open();

                // Contar administradores
                string queryAdmins = "SELECT COUNT(*) FROM Usuarios WHERE Rol = 'Administrador'";
                int totalAdmins = 0;
                using (var cmdAdmins = new SqlCommand(queryAdmins, con))
                {
                    var resAdmins = cmdAdmins.ExecuteScalar();
                    totalAdmins = resAdmins != null ? Convert.ToInt32(resAdmins) : 0;
                }

                // Obtener rol del usuario a eliminar
                string queryRol = "SELECT Rol FROM Usuarios WHERE UsuarioID = @id";
                string rolUsuario = "";
                using (var cmdRol = new SqlCommand(queryRol, con))
                {
                    cmdRol.Parameters.AddWithValue("@id", idUsuarioEliminar);
                    var resultado = cmdRol.ExecuteScalar();
                    if (resultado != null) rolUsuario = resultado.ToString()!;
                }

                // 2. Regla de negocio: Validar último administrador
                if (rolUsuario == "Administrador" && totalAdmins <= 1)
                {
                    mensajeError = "Debe existir al menos un administrador.";
                    return false;
                }
            }

            // 3. SEPARACIÓN DE RESPONSABILIDADES:
            // Las reglas pasaron con éxito, ahora le pedimos a la capa de datos que haga el borrado.
            return _usuarioConn.Eliminar(idUsuarioEliminar);
        }
    }
}