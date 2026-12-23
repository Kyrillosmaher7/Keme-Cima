using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeScenceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class buildDBV11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TMDBPersonId",
                table: "Celebrities",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TMDBPersonId",
                table: "Celebrities");
        }
    }
}
