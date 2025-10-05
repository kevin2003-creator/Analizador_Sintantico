using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Data
{
    public class AnalisisDbContext : DbContext
    {
        public AnalisisDbContext(DbContextOptions<AnalisisDbContext> options)
            : base(options)
        {
        }

        // Tablas
        public DbSet<AnalisisLexico> AnalisisLexico { get; set; }
        public DbSet<AnalisisDetalle> AnalisisDetalle { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tabla analisis_lexico
            modelBuilder.Entity<AnalisisLexico>(entity =>
            {
                entity.ToTable("analisis_lexico");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
                entity.Property(e => e.Idioma).HasColumnName("idioma");
                entity.Property(e => e.ArchivoNombre).HasColumnName("archivo_nombre");
                entity.Property(e => e.TotalPalabras).HasColumnName("total_palabras");
                entity.Property(e => e.Fecha).HasColumnName("fecha");
            });

            // Tabla analisis_detalle
            modelBuilder.Entity<AnalisisDetalle>(entity =>
            {
                entity.ToTable("analisis_detalle");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.AnalisisId).HasColumnName("analisis_id");
                entity.Property(e => e.Palabra).HasColumnName("palabra");
                entity.Property(e => e.Tipo).HasColumnName("tipo");
                entity.Property(e => e.Frecuencia).HasColumnName("frecuencia");

                // Relación 1:N → Un análisis tiene muchos detalles
                entity.HasOne(d => d.Analisis)
                      .WithMany(a => a.Detalles)
                      .HasForeignKey(d => d.AnalisisId);
            });
        }
    }
}