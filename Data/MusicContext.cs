using Microsoft.EntityFrameworkCore;
using MusicAPI.Models;

namespace MusicAPI.Data
{
    public class MusicContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Review> Reviews { get; set; }

        public MusicContext(DbContextOptions<MusicContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.Artists)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Reviews)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Artist>()
                .HasMany(a => a.Albums)
                .WithOne(al => al.Artist)
                .HasForeignKey(al => al.ArtistId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Album>()
                .HasMany(al => al.Songs)
                .WithOne(s => s.Album)
                .HasForeignKey(s => s.AlbumId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Song>()
                .HasMany(s => s.Reviews)
                .WithOne(r => r.Song)
                .HasForeignKey(r => r.SongId)
                .OnDelete(DeleteBehavior.Restrict);

         

            // Users
            modelBuilder.Entity<User>().HasData(
          new User { UserId = 1, UserName = "admin", Password = "12345", Role = "Admin", Email = "admin@email.com" }
           );
            // Artists
            modelBuilder.Entity<Artist>().HasData(
                new Artist { ArtistId = 1, Name = "The Rockers", Genre = "Rock", Country = "USA", UserId = 1 },
                new Artist { ArtistId = 2, Name = "DJ Night", Genre = "EDM", Country = "UK", UserId = 2 }
            );

            // Albums
            modelBuilder.Entity<Album>().HasData(
                new Album { AlbumId = 1, Title = "Rock Legends", ReleaseDate = new DateTime(2022, 5, 10), Genre = "Rock", ArtistId = 1 },
                new Album { AlbumId = 2, Title = "Night Beats", ReleaseDate = new DateTime(2023, 3, 15), Genre = "EDM", ArtistId = 2 }
            );

            // Songs
            modelBuilder.Entity<Song>().HasData(
                new Song { SongId = 1, Title = "Guitar Hero", Duration = TimeSpan.FromSeconds(240), Language = "English", TrackNumber = 1, AlbumId = 1 },
                new Song { SongId = 2, Title = "Drum Power", Duration = TimeSpan.FromSeconds(200), Language = "English", TrackNumber = 2, AlbumId = 1 },
                new Song { SongId = 3, Title = "Midnight Party", Duration = TimeSpan.FromSeconds(300), Language = "English", TrackNumber = 1, AlbumId = 2 }
            );

            // Reviews
            modelBuilder.Entity<Review>().HasData(
                new Review { ReviewId = 1, Rating = 5, Comment = "Amazing rock vibes!", UserId = 1, SongId = 1 },
                new Review { ReviewId = 2, Rating = 4, Comment = "Good beat!", UserId = 2, SongId = 3 }
            );
        }
    }
}
