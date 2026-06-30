using FootballFantasy.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FootballFantasy.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Player> Players => Set<Player>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Player>(entity =>
        {
            entity.ToTable("Players");
            entity.HasKey(p => p.PlayerId);
            entity.Property(p => p.PlayerId).ValueGeneratedOnAdd();
            entity.Property(p => p.FirstName).HasMaxLength(200).IsRequired();
            entity.Property(p => p.LastName).HasMaxLength(200).IsRequired();
            entity.Property(p => p.Club).HasMaxLength(150).IsRequired();
            // Store enum as string ("Forward") rather than integer (4) for readability in SQL
            entity.Property(p => p.Position).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(p => p.Price).HasPrecision(9, 2).IsRequired();
            entity.Property(p => p.CreatedAt).IsRequired();
            entity.Property(p => p.UpdatedAt).IsRequired();
        });

        // Seed dates must be static constants — DateTime.UtcNow is not allowed in HasData
        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Player>().HasData(
            new Player { PlayerId = 1, FirstName = "Mohamed", LastName = "Salah", Club = "Liverpool", Position = Position.Forward, Price = 13.5m, CreatedAt = seedDate, UpdatedAt = seedDate },
            new Player { PlayerId = 2, FirstName = "Erling", LastName = "Haaland", Club = "Manchester City", Position = Position.Forward, Price = 15.0m, CreatedAt = seedDate, UpdatedAt = seedDate },
            new Player { PlayerId = 3, FirstName = "Virgil", LastName = "van Dijk", Club = "Liverpool", Position = Position.Defender, Price = 6.5m, CreatedAt = seedDate, UpdatedAt = seedDate },
            new Player { PlayerId = 4, FirstName = "Alisson", LastName = "Becker", Club = "Liverpool", Position = Position.Goalkeeper, Price = 6.0m, CreatedAt = seedDate, UpdatedAt = seedDate }
        );
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<Player>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
