using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestAPIBestPractices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSubAndBrandTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "SubCategory");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "SubCategory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "SubCategory",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "Brand",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Brand",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "SubCategory");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "SubCategory");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Brand");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Brand");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "SubCategory",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
