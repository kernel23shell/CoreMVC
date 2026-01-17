using CORE_MVC_ENTITY03.Models;
using Microsoft.EntityFrameworkCore;

namespace CORE_MVC_ENTITY03.Data
{
    public class AplicationDbContext : DbContext
    {
        public AplicationDbContext(DbContextOptions<AplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<Categoria> categoria { get; set; }
        public DbSet<Departamento> departamento { get; set; }
        public DbSet<Equipo> equipo { get; set; }
    }
}
