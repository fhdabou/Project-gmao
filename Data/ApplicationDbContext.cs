using Microsoft.EntityFrameworkCore;

namespace ProjectGmao.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Define your DbSets here
        // public DbSet<EntityType> EntityTypes { get; set; }
    }
}