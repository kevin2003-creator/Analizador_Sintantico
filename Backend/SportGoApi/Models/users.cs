using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportGoApi.Models
{
    [Table("usuarios")]
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Column("usuario")]
        [Required, MaxLength(50)]
        public string UsuarioNombre { get; set; } = string.Empty;

        [Column("email")]
        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Column("nombre_completo")]
        [Required, MaxLength(150)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Column("password_hash")]
        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Column("telefono")]
        [MaxLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        // Relaciones
        public List<AutenticacionFacial> AutenticacionesFaciales { get; set; } = new();
        public List<CodigoQR> CodigosQR { get; set; } = new();
        public List<MetodoNotificacion> MetodosNotificacion { get; set; } = new();
        public List<Sesion> Sesiones { get; set; } = new();
    }
}

