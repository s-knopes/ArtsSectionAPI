using Microsoft.EntityFrameworkCore;

public class ArtsSectionDbContext : DbContext
{
    public ArtsSectionDbContext(DbContextOptions<ArtsSectionDbContext> options) : base(options) {}

    public DbSet<AppUser> AppUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("appuser", "public");
        });
    }
}