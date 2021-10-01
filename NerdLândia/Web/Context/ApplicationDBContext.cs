using Microsoft.EntityFrameworkCore;
using Models;

namespace Web.Context
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base (options){ 

        }
    }
}