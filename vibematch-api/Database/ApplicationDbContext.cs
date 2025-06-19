using Microsoft.EntityFrameworkCore;
using vibematch_api.Models;

namespace vibematch_api.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.HasIndex(u => u.SpotifyId)
                .IsUnique();

            entity.Property(u => u.SpotifyId)
                .IsRequired();

            entity.Property(u => u.EncryptedRefreshToken)
                .IsRequired();

            entity.Property(u => u.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(u => u.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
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