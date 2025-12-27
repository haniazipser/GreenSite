using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenSite.Migrations
{
    /// <inheritdoc />
    public partial class PlantCareSeedFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "UsersPlants",
                keyColumns: new[] { "PlantId", "UserId" },
                keyValues: new object[] { 1, "94ddb296-a2ba-481b-8a6a-aaf0d3110427" },
                columns: new[] { "FirstWateringDate", "LastWateredAt", "PlantedAt" },
                values: new object[] { new DateTime(2025, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "UsersPlants",
                keyColumns: new[] { "PlantId", "UserId" },
                keyValues: new object[] { 1, "94ddb296-a2ba-481b-8a6a-aaf0d3110427" },
                columns: new[] { "FirstWateringDate", "LastWateredAt", "PlantedAt" },
                values: new object[] { new DateTime(2025, 12, 26, 9, 38, 47, 436, DateTimeKind.Utc).AddTicks(3269), new DateTime(2025, 12, 26, 9, 38, 47, 436, DateTimeKind.Utc).AddTicks(3724), new DateTime(2025, 12, 26, 9, 38, 47, 436, DateTimeKind.Utc).AddTicks(3582) });
        }
    }
}
