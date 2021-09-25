using Microsoft.EntityFrameworkCore;

namespace Web.DataBase
{
    public class ApplicationDBContex : DbContext
    {
        public ApplicationDBContex(DbContextOptions<ApplicationDBContex> options) : base (options){ 

        }
        // public DbSet<Test> Tabela { get; set; }
    }
}