using Microsoft.Data.SqlClient;
using System.Data;
using miniPOS.Tablas;

namespace miniPOS.Conexion
{
    public class ProductoConexion
    {
        private readonly ConexionBD conexion = new ConexionBD();

        // Se listan todos los productos. 
        public DataTable ListarProductos()
        {
            DataTable tabla = new DataTable();
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "SELECT * FROM Productos";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                adapter.Fill(tabla);
            }
            return tabla;
        }

        // 2. INSERTAR
        public bool Insertar(Producto producto)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = @"INSERT INTO Productos (Codigo, Nombre, PrecioCompra, PrecioVenta, Stock, CategoriaID) 
                             VALUES (@cod, @nom, @pc, @pv, @st, @cat)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@cod", producto.Codigo);
                cmd.Parameters.AddWithValue("@nom", producto.Nombre);
                cmd.Parameters.AddWithValue("@pc", producto.PrecioCompra);
                cmd.Parameters.AddWithValue("@pv", producto.PrecioVenta);
                cmd.Parameters.AddWithValue("@st", producto.Stock);
                cmd.Parameters.AddWithValue("@cat", (object)producto.CategoriaID ?? DBNull.Value);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 3. ACTUALIZAR/EDITAR
        public bool Editar(Producto producto)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = @"UPDATE Productos SET Codigo=@cod, Nombre=@nom, PrecioCompra=@pc, 
                             PrecioVenta=@pv, Stock=@st, CategoriaID=@cat WHERE ProductoID=@id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", producto.ProductoID);
                cmd.Parameters.AddWithValue("@cod", producto.Codigo);
                cmd.Parameters.AddWithValue("@nom", producto.Nombre);
                cmd.Parameters.AddWithValue("@pc", producto.PrecioCompra);
                cmd.Parameters.AddWithValue("@pv", producto.PrecioVenta);
                cmd.Parameters.AddWithValue("@st", producto.Stock);
                cmd.Parameters.AddWithValue("@cat", (object)producto.CategoriaID ?? DBNull.Value);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 4. ELIMINAR
        public bool Eliminar(int id)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "DELETE FROM Productos WHERE ProductoID = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 5. BUSCAR POR CODIGO
        public Producto? BuscarPorCodigo(string codigo)
        {
            using (var con = conexion.ObtenerConexion())
            {
                string sql = "SELECT * FROM Productos WHERE Codigo = @cod";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@cod", codigo);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Producto
                        {
                            ProductoID = (int)dr["ProductoID"],
                            Codigo = dr["Codigo"].ToString()!,
                            Nombre = dr["Nombre"].ToString()!,
                            PrecioVenta = (decimal)dr["PrecioVenta"],
                            Stock = (int)dr["Stock"]
                        };
                    }
                }
            }
            return null;
        }
    }
}