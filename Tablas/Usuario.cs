namespace miniPOS.Tablas
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty; // "Administrador" o "Cajero"
    }
}