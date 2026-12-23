using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EyeScenceApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class buildDBV18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Departments_DepartmentId",
                table: "Roles");

            migrationBuilder.DropForeignKey(
                name: "FK_WorksOn_Roles_RoleId",
                table: "WorksOn");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                table: "Roles");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "DepartmentRoles");

            migrationBuilder.RenameIndex(
                name: "IX_Roles_DepartmentId",
                table: "DepartmentRoles",
                newName: "IX_DepartmentRoles_DepartmentId");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "WatchedByUser",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FavoritesCount",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RatesCount",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetPasswordCodeExpiry",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WatchListCount",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WatchedHistoryCount",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DepartmentRoles",
                table: "DepartmentRoles",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_WatchedByUser_ApplicationUserId",
                table: "WatchedByUser",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentRoles_Departments_DepartmentId",
                table: "DepartmentRoles",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WatchedByUser_AspNetUsers_ApplicationUserId",
                table: "WatchedByUser",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorksOn_DepartmentRoles_RoleId",
                table: "WorksOn",
                column: "RoleId",
                principalTable: "DepartmentRoles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentRoles_Departments_DepartmentId",
                table: "DepartmentRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_WatchedByUser_AspNetUsers_ApplicationUserId",
                table: "WatchedByUser");

            migrationBuilder.DropForeignKey(
                name: "FK_WorksOn_DepartmentRoles_RoleId",
                table: "WorksOn");

            migrationBuilder.DropIndex(
                name: "IX_WatchedByUser_ApplicationUserId",
                table: "WatchedByUser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DepartmentRoles",
                table: "DepartmentRoles");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "WatchedByUser");

            migrationBuilder.DropColumn(
                name: "FavoritesCount",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "RatesCount",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ResetPasswordCodeExpiry",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "WatchListCount",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "WatchedHistoryCount",
                table: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "DepartmentRoles",
                newName: "Roles");

            migrationBuilder.RenameIndex(
                name: "IX_DepartmentRoles_DepartmentId",
                table: "Roles",
                newName: "IX_Roles_DepartmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                table: "Roles",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Departments_DepartmentId",
                table: "Roles",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorksOn_Roles_RoleId",
                table: "WorksOn",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id");
        }
    }
}
