using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace vibematch_api.Migrations
{
    /// <inheritdoc />
    public partial class AddMusicProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserBioFact_Users_UserId",
                table: "UserBioFact");

            migrationBuilder.DropForeignKey(
                name: "FK_UserImage_Users_UserId",
                table: "UserImage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserImage",
                table: "UserImage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserBioFact",
                table: "UserBioFact");

            migrationBuilder.RenameTable(
                name: "UserImage",
                newName: "UserImages");

            migrationBuilder.RenameTable(
                name: "UserBioFact",
                newName: "UserBioFacts");

            migrationBuilder.RenameIndex(
                name: "IX_UserImage_UserId",
                table: "UserImages",
                newName: "IX_UserImages_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserBioFact_UserId",
                table: "UserBioFacts",
                newName: "IX_UserBioFacts_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserImages",
                table: "UserImages",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserBioFacts",
                table: "UserBioFacts",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "MusicProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusicProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MusicProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusicGenres",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    MusicProfileId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusicGenres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MusicGenres_MusicProfiles_MusicProfileId",
                        column: x => x.MusicProfileId,
                        principalTable: "MusicProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TopArtists",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false),
                    MusicProfileId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopArtists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TopArtists_MusicProfiles_MusicProfileId",
                        column: x => x.MusicProfileId,
                        principalTable: "MusicProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TopTracks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    ArtistName = table.Column<string>(type: "text", nullable: false),
                    AlbumImageUrl = table.Column<string>(type: "text", nullable: false),
                    MusicProfileId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopTracks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TopTracks_MusicProfiles_MusicProfileId",
                        column: x => x.MusicProfileId,
                        principalTable: "MusicProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MusicGenres_MusicProfileId",
                table: "MusicGenres",
                column: "MusicProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_MusicProfiles_UserId",
                table: "MusicProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TopArtists_MusicProfileId",
                table: "TopArtists",
                column: "MusicProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_TopTracks_MusicProfileId",
                table: "TopTracks",
                column: "MusicProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserBioFacts_Users_UserId",
                table: "UserBioFacts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserImages_Users_UserId",
                table: "UserImages",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserBioFacts_Users_UserId",
                table: "UserBioFacts");

            migrationBuilder.DropForeignKey(
                name: "FK_UserImages_Users_UserId",
                table: "UserImages");

            migrationBuilder.DropTable(
                name: "MusicGenres");

            migrationBuilder.DropTable(
                name: "TopArtists");

            migrationBuilder.DropTable(
                name: "TopTracks");

            migrationBuilder.DropTable(
                name: "MusicProfiles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserImages",
                table: "UserImages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserBioFacts",
                table: "UserBioFacts");

            migrationBuilder.RenameTable(
                name: "UserImages",
                newName: "UserImage");

            migrationBuilder.RenameTable(
                name: "UserBioFacts",
                newName: "UserBioFact");

            migrationBuilder.RenameIndex(
                name: "IX_UserImages_UserId",
                table: "UserImage",
                newName: "IX_UserImage_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserBioFacts_UserId",
                table: "UserBioFact",
                newName: "IX_UserBioFact_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserImage",
                table: "UserImage",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserBioFact",
                table: "UserBioFact",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserBioFact_Users_UserId",
                table: "UserBioFact",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserImage_Users_UserId",
                table: "UserImage",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
