using A4_SongsMVC_MIST450.Models;
using Microsoft.EntityFrameworkCore;

namespace A4_SongsMVC_MIST450.Data
{
    public class SongsDbContext : DbContext
    {
        public SongsDbContext(DbContextOptions<SongsDbContext> options) : base(options)
        {

        }

        public DbSet<Song> Songs { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Song>().HasData
             (
                new Song
                {
                    Id = 1,
                    Title = "Lover",
                    Artist = "Taylor Swift",
                    ReleaseYear = 2019,
                    Genre = "Pop",
                    Length = 210
                },
                new Song
                {
                    Id = 2,
                    Title = "Cruel Summer",
                    Artist = "Taylor Swift",
                    ReleaseYear = 2019,
                    Genre = "Pop",
                    Length = 178
                },
                new Song
                {
                    Id = 3,
                    Title = "Flowers",
                    Artist = "Miley Cyrus",
                    ReleaseYear = 2023,
                    Genre = "Pop",
                    Length = 200
                },
                new Song
                {
                    Id = 4,
                    Title = "Levitating",
                    Artist = "Dua Lipa",
                    ReleaseYear = 2020,
                    Genre = "Pop",
                    Length = 203
                },
                new Song
                {
                    Id = 5,
                    Title = "Love Story",
                    Artist = "Taylor Swift",
                    ReleaseYear = 2008,
                    Genre = "Country",
                    Length = 236
                },
                new Song
                {
                    Id = 6,
                    Title = "Jolene",
                    Artist = "Dolly Parton",
                    ReleaseYear = 1973,
                    Genre = "Country",
                    Length = 162
                },
                new Song
                {
                    Id = 7,
                    Title = "Before He Cheats",
                    Artist = "Carrie Underwood",
                    ReleaseYear = 2005,
                    Genre = "Country",
                    Length = 199
                },
                new Song
                {
                    Id = 8,
                    Title = "Tennessee Whiskey",
                    Artist = "Chris Stapleton",
                    ReleaseYear = 2015,
                    Genre = "Country",
                    Length = 274
                },
                new Song
                {
                    Id = 9,
                    Title = "Bohemian Rhapsody",
                    Artist = "Queen",
                    ReleaseYear = 1975,
                    Genre = "Rock",
                    Length = 355
                },
                new Song
                {
                    Id = 10,
                    Title = "Hotel California",
                    Artist = "Eagles",
                    ReleaseYear = 1976,
                    Genre = "Rock",
                    Length = 390
                },
                new Song
                {
                    Id = 11,
                    Title = "Sweet Child O' Mine",
                    Artist = "Guns N' Roses",
                    ReleaseYear = 1987,
                    Genre = "Rock",
                    Length = 356
                },
                new Song
                {
                    Id = 12,
                    Title = "Dream On",
                    Artist = "Aerosmith",
                    ReleaseYear = 1973,
                    Genre = "Rock",
                    Length = 255
                },
                new Song
                {
                    Id = 13,
                    Title = "Take Five",
                    Artist = "Dave Brubeck",
                    ReleaseYear = 1959,
                    Genre = "Jazz",
                    Length = 325
                },
                new Song
                {
                    Id = 14,
                    Title = "So What",
                    Artist = "Miles Davis",
                    ReleaseYear = 1959,
                    Genre = "Jazz",
                    Length = 562
                },
                new Song
                {
                    Id = 15,
                    Title = "Feeling Good",
                    Artist = "Nina Simone",
                    ReleaseYear = 1965,
                    Genre = "Jazz",
                    Length = 162
                },
                new Song
                {
                    Id = 16,
                    Title = "Fly Me to the Moon",
                    Artist = "Frank Sinatra",
                    ReleaseYear = 1964,
                    Genre = "Jazz",
                    Length = 150
                },
                new Song
                {
                    Id = 17,
                    Title = "Lose Yourself",
                    Artist = "Eminem",
                    ReleaseYear = 2002,
                    Genre = "Hip-Hop",
                    Length = 326
                },
                new Song
                {
                    Id = 18,
                    Title = "Sicko Mode",
                    Artist = "Travis Scott",
                    ReleaseYear = 2018,
                    Genre = "Hip-Hop",
                    Length = 312
                },
                new Song
                {
                    Id = 19,
                    Title = "HUMBLE.",
                    Artist = "Kendrick Lamar",
                    ReleaseYear = 2017,
                    Genre = "Hip-Hop",
                    Length = 177
                },
                new Song
                {
                    Id = 20,
                    Title = "God's Plan",
                    Artist = "Drake",
                    ReleaseYear = 2018,
                    Genre = "Hip-Hop",
                    Length = 192
                },
                new Song
                {
                    Id = 21,
                    Title = "Moonlight Sonata",
                    Artist = "Ludwig van Beethoven",
                    ReleaseYear = 1801,
                    Genre = "Classical",
                    Length = 330
                },
                new Song
                {
                    Id = 22,
                    Title = "Clair de Lune",
                    Artist = "Claude Debussy",
                    ReleaseYear = 1905,
                    Genre = "Classical",
                    Length = 300
                },
                new Song
                {
                    Id = 23,
                    Title = "The Four Seasons: Spring",
                    Artist = "Antonio Vivaldi",
                    ReleaseYear = 1725,
                    Genre = "Classical",
                    Length = 207
                },
                new Song
                {
                    Id = 24,
                    Title = "Canon in D",
                    Artist = "Johann Pachelbel",
                    ReleaseYear = 1680,
                    Genre = "Classical",
                    Length = 270
                },
                new Song
                {
                    Id = 25,
                    Title = "Take Me Home, Country Roads",
                    Artist = "John Denver",
                    ReleaseYear = 1971,
                    Genre = "Country",
                    Length = 197
                }



             );
        }
    }
}
