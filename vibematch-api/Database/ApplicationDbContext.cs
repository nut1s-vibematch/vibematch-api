using Microsoft.EntityFrameworkCore;
using vibematch_api.Models;

namespace vibematch_api.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserImage> UserImages { get; set; } = null!;
    public DbSet<UserBioFact> UserBioFacts { get; set; } = null!;
    public DbSet<MusicProfile> MusicProfiles { get; set; } = null!;
    public DbSet<Genre> Genres { get; set; } = null!;
    public DbSet<Artist> Artists { get; set; } = null!;
    public DbSet<Track> Tracks { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.HasIndex(u => u.SpotifyId).IsUnique();

            entity.Property(u => u.SpotifyId).IsRequired().HasMaxLength(128);
            entity.Property(u => u.EncryptedRefreshToken).IsRequired();
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(u => u.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(u => u.DisplayName).HasMaxLength(100);
            entity.Property(u => u.Email).HasMaxLength(255);
            entity.Property(u => u.Age);
            entity.Property(u => u.Gender).HasConversion<string>().HasMaxLength(32);
            entity.Property(u => u.Status).HasConversion<string>().HasMaxLength(64);
            entity.Property(u => u.MatchIntent).HasConversion<string>().HasMaxLength(64);
            entity.Property(u => u.City).HasMaxLength(128);
            entity.Property(u => u.Latitude);
            entity.Property(u => u.Longitude);
        });

        modelBuilder.Entity<UserImage>(entity =>
        {
            entity.HasKey(ui => ui.Id);

            entity.Property(ui => ui.Url).IsRequired();

            entity.HasOne(ui => ui.User)
                .WithMany(u => u.Images)
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserBioFact>(entity =>
        {
            entity.HasKey(bf => bf.Id);

            entity.Property(bf => bf.Fact).IsRequired().HasMaxLength(255);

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
            
            entity.HasMany(mp => mp.TopArtists)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "MusicProfileArtist",
                    j => j
                        .HasOne<Artist>()
                        .WithMany()
                        .HasForeignKey("ArtistId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne<MusicProfile>()
                        .WithMany()
                        .HasForeignKey("MusicProfileId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.HasKey("MusicProfileId", "ArtistId");
                    });
            
            entity.HasMany(mp => mp.TopTracks)
                .WithMany(t => t.Profiles)
                .UsingEntity<Dictionary<string, object>>(
                    "MusicProfileTrack",
                    j => j
                        .HasOne<Track>()
                        .WithMany()
                        .HasForeignKey("TrackId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne<MusicProfile>()
                        .WithMany()
                        .HasForeignKey("MusicProfileId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.HasKey("MusicProfileId", "TrackId");
                    });

            entity.HasMany(mp => mp.Genres)
                .WithMany(g => g.Profiles)
                .UsingEntity<Dictionary<string, object>>(
                    "MusicProfileGenre",
                    j => j
                        .HasOne<Genre>()
                        .WithMany()
                        .HasForeignKey("GenreId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne<MusicProfile>()
                        .WithMany()
                        .HasForeignKey("MusicProfileId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.HasKey("MusicProfileId", "GenreId");
                    });
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Name).IsRequired();
        });

        modelBuilder.Entity<Artist>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired();
            entity.Property(a => a.SpotifyId).IsRequired().HasMaxLength(128);

            entity.HasMany(a => a.Images)
                .WithOne(i => i.Artist)
                .HasForeignKey("TopArtistId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Track>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired();

            entity.HasMany(t => t.AlbumImages)
                .WithOne(i => i.Track)
                .HasForeignKey("TopTrackId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(t => t.Artists)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "TrackArtist",
                    j => j
                        .HasOne<Artist>()
                        .WithMany()
                        .HasForeignKey("ArtistId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne<Track>()
                        .WithMany()
                        .HasForeignKey("TrackId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.HasKey("TrackId", "ArtistId");
                    });
        });

        modelBuilder.Entity<Image>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Url).IsRequired();
            entity.Property(i => i.Height);
            entity.Property(i => i.Width);

            entity.HasOne(i => i.Artist)
                .WithMany(a => a.Images)
                .HasForeignKey("TopArtistId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.Track)
                .WithMany(t => t.AlbumImages)
                .HasForeignKey("TopTrackId")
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