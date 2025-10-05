using Microsoft.EntityFrameworkCore;
using SportGoApi.Models;

namespace SportGoApi.Data
{
    public class SportGoDbContext : DbContext
    {
        public SportGoDbContext(DbContextOptions<SportGoDbContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<AutenticacionFacial> AutenticacionesFaciales { get; set; }
        public DbSet<CodigoQR> CodigosQR { get; set; }
        public DbSet<MetodoNotificacion> MetodosNotificacion { get; set; }
        public DbSet<Sesion> Sesiones { get; set; }
    }
}
