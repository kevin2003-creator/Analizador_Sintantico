namespace SportGoApi.Models.DTOs
{
    public class LoginRequest
    {
        public string Usuario { get; set; } = string.Empty; // <-- mapea a "usuario" en la tabla
        public string Password { get; set; } = string.Empty;
    }
}
