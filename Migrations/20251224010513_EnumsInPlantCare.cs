using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenSite.Migrations
{
    /// <inheritdoc />
    public partial class EnumsInPlantCare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "GrowthRate",
                table: "CareInfos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 1,
                column: "LightRequirement",
                value: "PartialShade");

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 2,
                column: "LightRequirement",
                value: "FullSun");

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 3,
                column: "WateringFrequency",
                value: "BiWeekly");

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "LightRequirement", "WateringFrequency" },
                values: new object[] { "PartialShade", "TwoThreeTimesAWeek" });

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "LightRequirement", "WateringFrequency" },
                values: new object[] { "FullSun", "BiWeekly" });

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "LightRequirement", "WateringFrequency" },
                values: new object[] { "PartialShade", "TwoThreeTimesAWeek" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "GrowthRate",
                table: "CareInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 1,
                column: "LightRequirement",
                value: "Partial Shade");

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 2,
                column: "LightRequirement",
                value: "Bright Indirect Light");

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 3,
                column: "WateringFrequency",
                value: "Bi-weekly");

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "LightRequirement", "WateringFrequency" },
                values: new object[] { "Partial Shade", "2-3 times/week" });

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "LightRequirement", "WateringFrequency" },
                values: new object[] { "Full Sun", "Bi-weekly" });

            migrationBuilder.UpdateData(
                table: "CareInfos",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "LightRequirement", "WateringFrequency" },
                values: new object[] { "Partial Shade", "2-3 times/week" });
        }
    }
}
