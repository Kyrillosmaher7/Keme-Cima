using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeScenceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class buildDBV12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Episodes_Image_posterId",
                table: "Episodes");

            migrationBuilder.RenameColumn(
                name: "posterId",
                table: "Episodes",
                newName: "ImageId");

            migrationBuilder.RenameIndex(
                name: "IX_Episodes_posterId",
                table: "Episodes",
                newName: "IX_Episodes_ImageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Episodes_Image_ImageId",
                table: "Episodes",
                column: "ImageId",
                principalTable: "Image",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Episodes_Image_ImageId",
                table: "Episodes");

            migrationBuilder.RenameColumn(
                name: "ImageId",
                table: "Episodes",
                newName: "posterId");

            migrationBuilder.RenameIndex(
                name: "IX_Episodes_ImageId",
                table: "Episodes",
                newName: "IX_Episodes_posterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Episodes_Image_posterId",
                table: "Episodes",
                column: "posterId",
                principalTable: "Image",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
