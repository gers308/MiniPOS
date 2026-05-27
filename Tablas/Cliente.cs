namespace miniPOS.Tablas
{
    public class Cliente
    {
        public int ClienteID { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string? DUI { get; set; } // Ejemplo: 00000000-0
        public string? Telefono { get; set; } // Ejemplo: 7777-7777
        public string? Email { get; set; } // el ? permite nulos para los usuarios sin registros. 
    }
}
