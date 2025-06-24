using Microsoft.EntityFrameworkCore;
using vibematch_api.Models;

namespace vibematch_api.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserImage> UserImage { get; set; } = null!;
    public DbSet<UserBioFact> UserBioFact { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.HasIndex(u => u.SpotifyId)
                .IsUnique();

            entity.Property(u => u.SpotifyId)
                .IsRequired()
                .HasMaxLength(128);

            entity.Property(u => u.EncryptedRefreshToken)
                .IsRequired();

            entity.Property(u => u.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(u => u.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(u => u.DisplayName)
                .HasMaxLength(100);

            entity.Property(u => u.Email)
                .HasMaxLength(255);

            entity.Property(u => u.Age);

            entity.Property(u => u.Gender)
                .HasConversion<string>()
                .HasMaxLength(32);

            entity.Property(u => u.Status)
                .HasConversion<string>()
                .HasMaxLength(64);

            entity.Property(u => u.MatchIntent)
                .HasConversion<string>()
                .HasMaxLength(64);

            entity.Property(u => u.City)
                .HasMaxLength(128);

            entity.Property(u => u.Latitude);

            entity.Property(u => u.Longitude);
        });
        
        modelBuilder.Entity<UserImage>(entity =>
        {
            entity.HasKey(ui => ui.Id);

            entity.Property(ui => ui.Url)
                .IsRequired();
            
            entity.HasOne(ui => ui.User)
                .WithMany(u => u.Images)
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<UserBioFact>(entity =>
        {
            entity.HasKey(bf => bf.Id);

            entity.Property(bf => bf.Fact)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasOne(bf => bf.User)
                .WithMany(u => u.Bio)
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
    
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries<User>()
            .Where(e => e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}