using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using CinemaApp.Data;

#nullable disable

namespace CinemaApp.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("202612060001_CatalogMoviesAndGenres")]
public partial class CatalogMoviesAndGenres : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(name: "GenreId", table: "Movies", type: "int", nullable: false, defaultValue: 1);
        migrationBuilder.AddColumn<bool>(name: "IsAvailable", table: "Movies", type: "tinyint(1)", nullable: false, defaultValue: true);
        migrationBuilder.CreateIndex(name: "IX_Movies_GenreId", table: "Movies", column: "GenreId");
        migrationBuilder.AddForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies", column: "GenreId",
            principalTable: "Genres", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        migrationBuilder.InsertData("Movies", new[] { "Id", "Name", "GenreId", "IsAvailable" }, new object[,] {
            { 1, "Inception", 1, true }, { 2, "Gladiator", 1, true }, { 3, "Intouchables", 3, true }
        });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData("Movies", "Id", 1);
        migrationBuilder.DeleteData("Movies", "Id", 2);
        migrationBuilder.DeleteData("Movies", "Id", 3);
        migrationBuilder.DropForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies");
        migrationBuilder.DropIndex(name: "IX_Movies_GenreId", table: "Movies");
        migrationBuilder.DropColumn(name: "GenreId", table: "Movies");
        migrationBuilder.DropColumn(name: "IsAvailable", table: "Movies");
    }
}
