using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace A4_SongsMVC_MIST450.Migrations
{
    /// <inheritdoc />
    public partial class addedSongs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Songs",
                columns: new[] { "Id", "Artist", "Genre", "Length", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, "Taylor Swift", "Pop", 210, 2019, "Lover" },
                    { 2, "Taylor Swift", "Pop", 178, 2019, "Cruel Summer" },
                    { 3, "Miley Cyrus", "Pop", 200, 2023, "Flowers" },
                    { 4, "Dua Lipa", "Pop", 203, 2020, "Levitating" },
                    { 5, "Taylor Swift", "Country", 236, 2008, "Love Story" },
                    { 6, "Dolly Parton", "Country", 162, 1973, "Jolene" },
                    { 7, "Carrie Underwood", "Country", 199, 2005, "Before He Cheats" },
                    { 8, "Chris Stapleton", "Country", 274, 2015, "Tennessee Whiskey" },
                    { 9, "Queen", "Rock", 355, 1975, "Bohemian Rhapsody" },
                    { 10, "Eagles", "Rock", 390, 1976, "Hotel California" },
                    { 11, "Guns N' Roses", "Rock", 356, 1987, "Sweet Child O' Mine" },
                    { 12, "Aerosmith", "Rock", 255, 1973, "Dream On" },
                    { 13, "Dave Brubeck", "Jazz", 325, 1959, "Take Five" },
                    { 14, "Miles Davis", "Jazz", 562, 1959, "So What" },
                    { 15, "Nina Simone", "Jazz", 162, 1965, "Feeling Good" },
                    { 16, "Frank Sinatra", "Jazz", 150, 1964, "Fly Me to the Moon" },
                    { 17, "Eminem", "Hip-Hop", 326, 2002, "Lose Yourself" },
                    { 18, "Travis Scott", "Hip-Hop", 312, 2018, "Sicko Mode" },
                    { 19, "Kendrick Lamar", "Hip-Hop", 177, 2017, "HUMBLE." },
                    { 20, "Drake", "Hip-Hop", 192, 2018, "God's Plan" },
                    { 21, "Ludwig van Beethoven", "Classical", 330, 1801, "Moonlight Sonata" },
                    { 22, "Claude Debussy", "Classical", 300, 1905, "Clair de Lune" },
                    { 23, "Antonio Vivaldi", "Classical", 207, 1725, "The Four Seasons: Spring" },
                    { 24, "Johann Pachelbel", "Classical", 270, 1680, "Canon in D" },
                    { 25, "John Denver", "Country", 197, 1971, "Take Me Home, Country Roads" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 25);
        }
    }
}
