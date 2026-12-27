using Microsoft.EntityFrameworkCore;


namespace IntegrationPlatform.Api.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<IntegrationEvent>()
                .HasIndex(e => e.EventId)
                .IsUnique();
        }
        public DbSet<IntegrationEvent> Events => Set<IntegrationEvent>();
    }
}
