using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PSW_individual.Migrations
{
    /// <inheritdoc />
    public partial class FixTourCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tours_TourCategory_CategoryId",
                table: "Tours");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TourCategory",
                table: "TourCategory");

            migrationBuilder.RenameTable(
                name: "TourCategory",
                newName: "TourCategories");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TourCategories",
                table: "TourCategories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_TourCategories_CategoryId",
                table: "Tours",
                column: "CategoryId",
                principalTable: "TourCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tours_TourCategories_CategoryId",
                table: "Tours");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TourCategories",
                table: "TourCategories");

            migrationBuilder.RenameTable(
                name: "TourCategories",
                newName: "TourCategory");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TourCategory",
                table: "TourCategory",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_TourCategory_CategoryId",
                table: "Tours",
                column: "CategoryId",
                principalTable: "TourCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
