using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportGoApi.Models
{
    [Table("codigos_qr")]
    public class CodigoQR
    {
        [Key]
        public int Id { get; set; }

        [Column("usuario_id")]
        public int UsuarioId { get; set; }

        [Column("codigo_qr"), Required]
        public string Codigo { get; set; } = string.Empty;

        [Column("qr_hash"), Required]
        public string QrHash { get; set; } = string.Empty;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [ForeignKey("UsuarioId")]
        public Usuario Usuario { get; set; } = null!;
    }
}
