using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeScenceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class buildDBV13 : Migration
    {
        /// <inheritdoc />
protected override void Up(MigrationBuilder migrationBuilder)
{
    // 1. Drop the foreign key constraint first
    migrationBuilder.DropForeignKey(
        name: "FK_Genres_Image_ImageId",
        table: "Genres");

    // 2. Drop the index that depends on the column
    migrationBuilder.DropIndex(
        name: "IX_Genres_ImageId",
        table: "Genres");

    // 3. Now it is safe to drop the column
    migrationBuilder.DropColumn(
        name: "ImageId",
        table: "Genres");

    // 4. Add the new Url column
    migrationBuilder.AddColumn<string>(
        name: "Url",
        table: "Genres",
        type: "nvarchar(max)",
        nullable: true);
}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {


           migrationBuilder.DropColumn(
        name: "Url",
        table: "Genres");

    migrationBuilder.AddColumn<Guid>(
        name: "ImageId",
        table: "Genres",
        type: "uniqueidentifier",
        nullable: true);

    // Recreate the index and foreign key
    migrationBuilder.CreateIndex(
        name: "IX_Genres_ImageId",
        table: "Genres",
        column: "ImageId");

    migrationBuilder.AddForeignKey(
        name: "FK_Genres_Image_ImageId",
        table: "Genres",
        column: "ImageId",
        principalTable: "Image",
        principalColumn: "Id");


        }
    }
}
