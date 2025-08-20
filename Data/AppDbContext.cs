using Microsoft.EntityFrameworkCore;

namespace jwt_practice.Data
{
    public class AppDbContext : DbContext
    {
        // ✅ Parameterless constructor (needed for migrations)
        public AppDbContext() { }

        // ✅ Used by DI at runtime
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Models.User> Users { get; set; }
        public DbSet<Models.course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.User>().ToTable("Users");
            modelBuilder.Entity<Models.course>().ToTable("Courses");
        }

        
       
    }
}
