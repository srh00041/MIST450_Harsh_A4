using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace A4_SongsMVC_MIST450.Migrations
{
    /// <inheritdoc />
    public partial class ChangedLengthDataType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AlterColumn<int>(
                name: "Length",
                table: "Songs",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Length",
                table: "Songs",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "Songs",
                columns: new[] { "Id", "Artist", "Genre", "Length", "ReleaseYear", "Title" },
                values: new object[] { 1, "Taylor Swift", "Pop", 3.5m, 2019, "Lover" });
        }
    }
}
