using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorServerAplikace.Migrations
{
    /// <inheritdoc />
    public partial class PridaniSloupceWeby : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Server",
                table: "Produkty",
                newName: "Weby");

            migrationBuilder.RenameColumn(
                name: "Nazev",
                table: "Produkty",
                newName: "Razory");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Weby",
                table: "Produkty",
                newName: "Server");

            migrationBuilder.RenameColumn(
                name: "Razory",
                table: "Produkty",
                newName: "Nazev");
        }
    }
}
