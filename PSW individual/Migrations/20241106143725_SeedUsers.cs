using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PSW_individual.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Deleted", "Email", "Name", "Password", "Role", "Surname", "Username" },
                values: new object[,]
                {
                    { 1L, false, "kalargic@gmail.com", "Admin", "$2a$10$rv1H2CMRSEvw8APD1YihGeijcqykh0tlyhJO/fs2GQDYWkhPNJFDC", 0, "Adminovic", "admin" },
                    { 2L, false, "kalargic@gmail.com", "Autor", "$2a$10$rv1H2CMRSEvw8APD1YihGeijcqykh0tlyhJO/fs2GQDYWkhPNJFDC", 1, "Autoric", "author" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2L);
        }
    }
}
