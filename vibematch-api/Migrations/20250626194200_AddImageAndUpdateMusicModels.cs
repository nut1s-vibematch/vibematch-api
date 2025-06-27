using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace vibematch_api.Migrations
{
    /// <inheritdoc />
    public partial class AddImageAndUpdateMusicModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MusicGenres_MusicProfiles_MusicProfileId",
                table: "MusicGenres");

            migrationBuilder.DropTable(
                name: "TopArtists");

            migrationBuilder.DropTable(
                name: "TopTracks");

            migrationBuilder.DropIndex(
                name: "IX_MusicGenres_MusicProfileId",
                table: "MusicGenres");

            migrationBuilder.DropColumn(
                name: "MusicProfileId",
                table: "MusicGenres");

            migrationBuilder.CreateTable(
                name: "Artists",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MusicProfileGenre",
                columns: table => new
                {
                    MusicProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    GenreId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusicProfileGenre", x => new { x.MusicProfileId, x.GenreId });
                    table.ForeignKey(
                        name: "FK_MusicProfileGenre_MusicGenres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "MusicGenres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MusicProfileGenre_MusicProfiles_MusicProfileId",
                        column: x => x.MusicProfileId,
                        principalTable: "MusicProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tracks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tracks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MusicProfileArtist",
                columns: table => new
                {
                    MusicProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    ArtistId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusicProfileArtist", x => new { x.MusicProfileId, x.ArtistId });
                    table.ForeignKey(
                        name: "FK_MusicProfileArtist_Artists_ArtistId",
                        column: x => x.ArtistId,
                        principalTable: "Artists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MusicProfileArtist_MusicProfiles_MusicProfileId",
                        column: x => x.MusicProfileId,
                        principalTable: "MusicProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Image",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Url = table.Column<string>(type: "text", nullable: false),
                    Height = table.Column<int>(type: "integer", nullable: true),
                    Width = table.Column<int>(type: "integer", nullable: true),
                    TopArtistId = table.Column<Guid>(type: "uuid", nullable: true),
                    TopTrackId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Image", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Image_Artists_TopArtistId",
                        column: x => x.TopArtistId,
                        principalTable: "Artists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Image_Tracks_TopTrackId",
                        column: x => x.TopTrackId,
                        principalTable: "Tracks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusicProfileTrack",
                columns: table => new
                {
                    MusicProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    TrackId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusicProfileTrack", x => new { x.MusicProfileId, x.TrackId });
                    table.ForeignKey(
                        name: "FK_MusicProfileTrack_MusicProfiles_MusicProfileId",
                        column: x => x.MusicProfileId,
                        principalTable: "MusicProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MusicProfileTrack_Tracks_TrackId",
                        column: x => x.TrackId,
                        principalTable: "Tracks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrackArtist",
                columns: table => new
                {
                    TrackId = table.Column<Guid>(type: "uuid", nullable: false),
                    ArtistId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackArtist", x => new { x.TrackId, x.ArtistId });
                    table.ForeignKey(
                        name: "FK_TrackArtist_Artists_ArtistId",
                        column: x => x.ArtistId,
                        principalTable: "Artists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrackArtist_Tracks_TrackId",
                        column: x => x.TrackId,
                        principalTable: "Tracks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Image_TopArtistId",
                table: "Image",
                column: "TopArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_Image_TopTrackId",
                table: "Image",
                column: "TopTrackId");

            migrationBuilder.CreateIndex(
                name: "IX_MusicProfileArtist_ArtistId",
                table: "MusicProfileArtist",
                column: "ArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_MusicProfileGenre_GenreId",
                table: "MusicProfileGenre",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_MusicProfileTrack_TrackId",
                table: "MusicProfileTrack",
                column: "TrackId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackArtist_ArtistId",
                table: "TrackArtist",
                column: "ArtistId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Image");

            migrationBuilder.DropTable(
                name: "MusicProfileArtist");

            migrationBuilder.DropTable(
                name: "MusicProfileGenre");

            migrationBuilder.DropTable(
                name: "MusicProfileTrack");

            migrationBuilder.DropTable(
                name: "TrackArtist");

            migrationBuilder.DropTable(
                name: "Artists");

            migrationBuilder.DropTable(
                name: "Tracks");

            migrationBuilder.AddColumn<Guid>(
                name: "MusicProfileId",
                table: "MusicGenres",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "TopArtists",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MusicProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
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
                    MusicProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    AlbumImageUrl = table.Column<string>(type: "text", nullable: false),
                    ArtistName = table.Column<string>(type: "text", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false)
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
                name: "IX_TopArtists_MusicProfileId",
                table: "TopArtists",
                column: "MusicProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_TopTracks_MusicProfileId",
                table: "TopTracks",
                column: "MusicProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_MusicGenres_MusicProfiles_MusicProfileId",
                table: "MusicGenres",
                column: "MusicProfileId",
                principalTable: "MusicProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
