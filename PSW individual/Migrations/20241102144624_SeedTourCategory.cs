using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PSW_individual.Migrations
{
    /// <inheritdoc />
    public partial class SeedTourCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TourCategory",
                columns: new[] { "Id", "Deleted", "Name" },
                values: new object[,]
                {
                    { 1L, false, "Nature" },
                    { 2L, false, "Art" },
                    { 3L, false, "Sport" },
                    { 4L, false, "Shopping" },
                    { 5L, false, "Food" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TourCategory",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "TourCategory",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "TourCategory",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "TourCategory",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "TourCategory",
                keyColumn: "Id",
                keyValue: 5L);
        }
    }
}
