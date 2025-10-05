using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportGoApi.Models
{
    [Table("sesiones")]
    public class Sesion
    {
        [Key]
        public int Id { get; set; }

        [Column("usuario_id")]
        public int UsuarioId { get; set; }

        [Column("session_token"), Required]
        public string Token { get; set; } = string.Empty;

        [Column("metodo_login"), Required]
        public string MetodoLogin { get; set; } = string.Empty; // password / facial / qr

        [Column("fecha_login")]
        public DateTime FechaLogin { get; set; } = DateTime.UtcNow;

        [Column("activa")]
        public bool Activa { get; set; } = true;

        [ForeignKey("UsuarioId")]
        public Usuario Usuario { get; set; } = null!;
    }
}
