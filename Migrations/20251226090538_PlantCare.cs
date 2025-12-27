using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenSite.Migrations
{
    /// <inheritdoc />
    public partial class PlantCare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FirstWateringDate",
                table: "UsersPlants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastWateredAt",
                table: "UsersPlants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlantedAt",
                table: "UsersPlants",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "UsersPlants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WateringIntervalDays",
                table: "UsersPlants",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstWateringDate",
                table: "UsersPlants");

            migrationBuilder.DropColumn(
                name: "LastWateredAt",
                table: "UsersPlants");

            migrationBuilder.DropColumn(
                name: "PlantedAt",
                table: "UsersPlants");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "UsersPlants");

            migrationBuilder.DropColumn(
                name: "WateringIntervalDays",
                table: "UsersPlants");
        }
    }
}
