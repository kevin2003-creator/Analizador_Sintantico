namespace Backend.Models
{
    public class AnalisisLexico
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public string Idioma { get; set; }
        public string ArchivoNombre { get; set; }
        public int TotalPalabras { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;

        // Relación con AnalisisDetalle
        public ICollection<AnalisisDetalle> Detalles { get; set; }
    }
}