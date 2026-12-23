using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeScenceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class buildDBV15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AlterColumn<decimal>(
          name: "Revenues",
          table: "Movie",
          type: "decimal(18,2)",
          nullable: true,
          oldClrType: typeof(int),
          oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "PosterId",
                table: "DigitalContents",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<int>(
                name: "DurationByMinutes",
                table: "DigitalContents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "RatesCount",
                table: "DigitalContents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "RatesReactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    RateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ReactionType = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RatesReactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RatesReactions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RatesReactions_Rates_RateId",
                        column: x => x.RateId,
                        principalTable: "Rates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RatesReactions_RateId",
                table: "RatesReactions",
                column: "RateId");

            migrationBuilder.CreateIndex(
                name: "IX_RatesReactions_UserId",
                table: "RatesReactions",
                column: "UserId");

            migrationBuilder.DropForeignKey(
name: "FK_RatesReactions_AspNetUsers_UserId",
table: "RatesReactions");

            migrationBuilder.DropForeignKey(
                name: "FK_RatesReactions_Rates_RateId",
                table: "RatesReactions");

            migrationBuilder.DropIndex(
                name: "IX_RatesReactions_RateId",
                table: "RatesReactions");

            migrationBuilder.CreateIndex(
                name: "IX_RatesReactions_RateId_UserId",
                table: "RatesReactions",
                columns: new[] { "RateId", "UserId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RatesReactions_AspNetUsers_UserId",
                table: "RatesReactions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RatesReactions_Rates_RateId",
                table: "RatesReactions",
                column: "RateId",
                principalTable: "Rates",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
    name: "RatesReactions");

            migrationBuilder.DropColumn(
                name: "RatesCount",
                table: "DigitalContents");

            migrationBuilder.AlterColumn<int>(
                name: "Revenues",
                table: "Movie",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PosterId",
                table: "DigitalContents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DurationByMinutes",
                table: "DigitalContents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
            migrationBuilder.DropForeignKey(
                name: "FK_RatesReactions_AspNetUsers_UserId",
                table: "RatesReactions");

            migrationBuilder.DropForeignKey(
                name: "FK_RatesReactions_Rates_RateId",
                table: "RatesReactions");

            migrationBuilder.DropIndex(
                name: "IX_RatesReactions_RateId_UserId",
                table: "RatesReactions");

            migrationBuilder.CreateIndex(
                name: "IX_RatesReactions_RateId",
                table: "RatesReactions",
                column: "RateId");

            migrationBuilder.AddForeignKey(
                name: "FK_RatesReactions_AspNetUsers_UserId",
                table: "RatesReactions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RatesReactions_Rates_RateId",
                table: "RatesReactions",
                column: "RateId",
                principalTable: "Rates",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
