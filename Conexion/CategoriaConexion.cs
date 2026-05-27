using Microsoft.Data.SqlClient;
using miniPOS.Tablas;

namespace miniPOS.Conexion
{
    public class CategoriaConexion
    {
        private readonly ConexionBD conexion = new ConexionBD();
        public List<Categoria> Listar()
        {
            var lista = new List<Categoria>();
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "SELECT CategoriaID, Nombre, Descripcion FROM Categorias";
                SqlCommand cmd = new SqlCommand(sql, con);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Categoria
                        {
                            CategoriaID = (int)dr["CategoriaID"],
                            Nombre = dr["Nombre"].ToString()!,
                            Descripcion = dr["Descripcion"]?.ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public bool Insertar(Categoria modelo)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "INSERT INTO Categorias (Nombre, Descripcion) VALUES (@nom, @des)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nom", modelo.Nombre);
                cmd.Parameters.AddWithValue("@des", (object)modelo.Descripcion ?? DBNull.Value);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool Editar(Categoria modelo)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "UPDATE Categorias SET Nombre=@nom, Descripcion=@des WHERE CategoriaID=@id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", modelo.CategoriaID);
                cmd.Parameters.AddWithValue("@nom", modelo.Nombre);
                cmd.Parameters.AddWithValue("@des", (object)modelo.Descripcion ?? DBNull.Value);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool Eliminar(int id)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "DELETE FROM Categorias WHERE CategoriaID=@id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}