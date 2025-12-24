using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GreenSite.Migrations
{
    /// <inheritdoc />
    public partial class PlantInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Plants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CareInfos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    LightRequirement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WateringFrequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DifficultyLevel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PetFriendly = table.Column<bool>(type: "bit", nullable: false),
                    SoilType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinTemperature = table.Column<int>(type: "int", nullable: true),
                    MaxTemperature = table.Column<int>(type: "int", nullable: true),
                    HeightCm = table.Column<int>(type: "int", nullable: true),
                    SpreadCm = table.Column<int>(type: "int", nullable: true),
                    GrowthRate = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareInfos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CareInfos_Plants_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentCategoryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categories_Categories_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "CareInfos",
                columns: new[] { "Id", "DifficultyLevel", "GrowthRate", "HeightCm", "LightRequirement", "MaxTemperature", "MinTemperature", "PetFriendly", "PlantId", "SoilType", "SpreadCm", "WateringFrequency" },
                values: new object[,]
                {
                    { 1, "Easy", "Fast", 200, "Partial Shade", 30, 18, false, 1, "Well-draining", 100, "Weekly" },
                    { 2, "Moderate", "Moderate", 300, "Bright Indirect Light", 29, 16, false, 2, "Well-draining", 120, "Weekly" },
                    { 3, "Easy", "Slow", 120, "Shade", 30, 15, false, 3, "Sandy", 60, "Bi-weekly" },
                    { 4, "Moderate", "Moderate", 90, "Partial Shade", 27, 18, false, 4, "Moist", 60, "2-3 times/week" },
                    { 5, "Easy", "Slow", 60, "Full Sun", 35, 10, true, 5, "Sandy", 50, "Bi-weekly" },
                    { 6, "Difficult", "Moderate", 90, "Partial Shade", 26, 18, true, 6, "Moist", 80, "2-3 times/week" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId", "Url" },
                values: new object[,]
                {
                    { 1, null, "Indoor Plants", null, "indoor_plants" },
                    { 2, null, "Outdoor Plants", null, "outdoor_plants" },
                    { 3, null, "Succulents & Cacti", null, "succulents_cacti" },
                    { 4, null, "Herbs & Vegetables", null, "herbs_vegetables" },
                    { 5, null, "Seeds", null, "seeds" }
                });

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 1,
                column: "CategoryId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 2,
                column: "CategoryId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 3,
                column: "CategoryId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 4,
                column: "CategoryId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 5,
                column: "CategoryId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 6,
                column: "CategoryId",
                value: 7);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId", "Url" },
                values: new object[,]
                {
                    { 6, null, "Tropical Plants", 1, "tropical_plants" },
                    { 7, null, "Low Light Plants", 1, "low_light_plants" },
                    { 8, null, "Flowering Plants", 1, "flowering_plants" },
                    { 9, null, "Tropical Plants", 2, "tropical_plants" },
                    { 10, null, "Low Light Plants", 2, "low_light_plants" },
                    { 11, null, "Flowering Plants", 2, "flowering_plants" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Plants_CategoryId",
                table: "Plants",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CareInfos_PlantId",
                table: "CareInfos",
                column: "PlantId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_ParentCategoryId",
                table: "Categories",
                column: "ParentCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Plants_Categories_CategoryId",
                table: "Plants",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plants_Categories_CategoryId",
                table: "Plants");

            migrationBuilder.DropTable(
                name: "CareInfos");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Plants_CategoryId",
                table: "Plants");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Plants");
        }
    }
}
