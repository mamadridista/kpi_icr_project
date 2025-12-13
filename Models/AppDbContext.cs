using kpi_icr_project.Enums;
using kpi_icr_project.models;
using Microsoft.EntityFrameworkCore;

namespace kpi_icr_project.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<KpiIcr> KpiIcrs { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();  

            base.OnModelCreating(modelBuilder);
        }
        


    }
}