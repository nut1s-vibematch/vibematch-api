using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace vibematch_api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGenres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MusicProfileGenre_MusicGenres_GenreId",
                table: "MusicProfileGenre");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MusicGenres",
                table: "MusicGenres");

            migrationBuilder.RenameTable(
                name: "MusicGenres",
                newName: "Genres");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Genres",
                table: "Genres",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MusicProfileGenre_Genres_GenreId",
                table: "MusicProfileGenre",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MusicProfileGenre_Genres_GenreId",
                table: "MusicProfileGenre");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Genres",
                table: "Genres");

            migrationBuilder.RenameTable(
                name: "Genres",
                newName: "MusicGenres");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MusicGenres",
                table: "MusicGenres",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MusicProfileGenre_MusicGenres_GenreId",
                table: "MusicProfileGenre",
                column: "GenreId",
                principalTable: "MusicGenres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
