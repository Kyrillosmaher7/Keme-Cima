using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeScenceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class buildDBV19 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WatchedByUser_AspNetUsers_ApplicationUserId",
                table: "WatchedByUser");

            migrationBuilder.DropIndex(
                name: "IX_WatchedByUser_ApplicationUserId",
                table: "WatchedByUser");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "WatchedByUser");

            migrationBuilder.AddColumn<bool>(
                name: "IsFavoritesPublic",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRatingsPublic",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWatchListPublic",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWatchedHistoryPublic",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFavoritesPublic",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsRatingsPublic",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsWatchListPublic",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsWatchedHistoryPublic",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "WatchedByUser",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WatchedByUser_ApplicationUserId",
                table: "WatchedByUser",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_WatchedByUser_AspNetUsers_ApplicationUserId",
                table: "WatchedByUser",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
