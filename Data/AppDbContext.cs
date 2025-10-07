using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<LogEvent> LogEvents => Set<LogEvent>();
    public DbSet<AppSecret> AppSecrets => Set<AppSecret>(); // if you added secrets

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<LogEvent>(e =>
        {
            e.ToTable("LogEvents", "dbo");
            e.HasKey(x => x.Id);
            e.Property(x => x.Level).HasMaxLength(32);
            e.Property(x => x.Source).HasMaxLength(128);
            e.Property(x => x.Message).HasMaxLength(4000);
            e.HasIndex(x => x.UtcTimestamp);
            e.HasIndex(x => new { x.Level, x.UtcTimestamp });
        });
    }
}