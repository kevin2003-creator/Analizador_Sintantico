namespace Backend.Models
{
    public class AnalisisDetalle
    {
        public int Id { get; set; }
        public int AnalisisId { get; set; }     // FK hacia AnalisisLexico
        public string Palabra { get; set; }
        public string Tipo { get; set; }        // pronombre, verbo, sustantivo, etc.
        public int Frecuencia { get; set; }

        // Relación inversa
        public AnalisisLexico Analisis { get; set; }
    }
}