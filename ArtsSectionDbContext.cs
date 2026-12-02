using Microsoft.EntityFrameworkCore;

public class ArtsSectionDbContext : DbContext
{
    public ArtsSectionDbContext(DbContextOptions<ArtsSectionDbContext> options) : base(options) {}

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("user", "public");
        });
    }
}