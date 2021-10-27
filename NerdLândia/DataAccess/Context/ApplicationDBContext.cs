using Microsoft.EntityFrameworkCore;
using Models;

namespace DataAccess.Context
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) { }

        public DbSet<ListaUsuario> ListaUsuarios { get; set; }
        public DbSet<Generos> Generos { get; set; }

<<<<<<< HEAD
=======
        public DbSet<ListaUsuario>  ListaUsuarios { get; set; }
        public DbSet<Usuario>  Usuarios { get; set; }
>>>>>>> origin/Leonardo
    }
}