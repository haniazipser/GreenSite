using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenSite.Migrations
{
    /// <inheritdoc />
    public partial class PlantCareSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "UsersPlants",
                columns: new[] { "PlantId", "UserId", "FirstWateringDate", "LastWateredAt", "PlantedAt", "Quantity", "WateringIntervalDays" },
                values: new object[] { 1, "94ddb296-a2ba-481b-8a6a-aaf0d3110427", new DateTime(2025, 12, 26, 9, 38, 47, 436, DateTimeKind.Utc).AddTicks(3269), new DateTime(2025, 12, 26, 9, 38, 47, 436, DateTimeKind.Utc).AddTicks(3724), new DateTime(2025, 12, 26, 9, 38, 47, 436, DateTimeKind.Utc).AddTicks(3582), 0, 7 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UsersPlants",
                keyColumns: new[] { "PlantId", "UserId" },
                keyValues: new object[] { 1, "94ddb296-a2ba-481b-8a6a-aaf0d3110427" });
        }
    }
}
