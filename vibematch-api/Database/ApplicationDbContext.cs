using Microsoft.EntityFrameworkCore;
using vibematch_api.Models;

namespace vibematch_api.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserImage> UserImages { get; set; } = null!;
    public DbSet<UserBioFact> UserBioFacts { get; set; } = null!;
    public DbSet<MusicProfile> MusicProfiles { get; set; } = null!;
    public DbSet<MusicGenre> MusicGenres { get; set; } = null!;
    public DbSet<TopArtist> TopArtists { get; set; } = null!;
    public DbSet<TopTrack> TopTracks { get; set; } = null!;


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

        modelBuilder.Entity<MusicProfile>(entity =>
        {
            entity.HasKey(mp => mp.Id);

            entity.Property(mp => mp.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(mp => mp.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(mp => mp.User)
                .WithOne(u => u.MusicProfile)
                .HasForeignKey<MusicProfile>(mp => mp.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MusicGenre>(entity =>
        {
            entity.HasKey(g => g.Id);

            entity.Property(g => g.Name).IsRequired();

            entity.HasOne(g => g.Profile)
                .WithMany(p => p.Genres)
                .HasForeignKey("MusicProfileId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TopArtist>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Name).IsRequired();
            entity.Property(a => a.ImageUrl).IsRequired();

            entity.HasOne(a => a.Profile)
                .WithMany(p => p.TopArtists)
                .HasForeignKey("MusicProfileId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TopTrack>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Title).IsRequired();
            entity.Property(t => t.ArtistName).IsRequired();
            entity.Property(t => t.AlbumImageUrl).IsRequired();

            entity.HasOne(t => t.Profile)
                .WithMany(p => p.TopTracks)
                .HasForeignKey("MusicProfileId")
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
    
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var userEntries = ChangeTracker
            .Entries<User>()
            .Where(e => e.State == EntityState.Modified);

        foreach (var entry in userEntries)
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        var musicProfileEntries = ChangeTracker
            .Entries<MusicProfile>()
            .Where(e => e.State == EntityState.Modified);

        foreach (var entry in musicProfileEntries)
        {
            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}