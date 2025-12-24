using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GreenSite.Migrations
{
    /// <inheritdoc />
    public partial class PlantSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Plants",
                columns: new[] { "Id", "LongDescription", "Name", "Price", "ShortDescription", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "Monstera Deliciosa is an easy-to-care-for indoor plant known for its large, glossy leaves with natural holes.", "Monstera Deliciosa", 89.99m, "Popular tropical houseplant with large split leaves.", 15 },
                    { 2, "The Fiddle Leaf Fig is a stylish indoor tree that thrives in bright, indirect light.", "Fiddle Leaf Fig", 129.99m, "Elegant plant with large violin-shaped leaves.", 8 },
                    { 3, "Snake Plant is extremely hardy and perfect for beginners. It also improves indoor air quality.", "Snake Plant", 49.99m, "Low-maintenance plant with upright leaves.", 25 },
                    { 4, "Peace Lily prefers low to medium light and signals when it needs water.", "Peace Lily", 59.99m, "Flowering plant with glossy leaves and white blooms.", 12 },
                    { 5, "Aloe Vera is a sun-loving succulent known for its healing gel inside the leaves.", "Aloe Vera", 29.99m, "Succulent plant with medicinal properties.", 30 },
                    { 6, "Calathea Orbifolia is loved for its beautiful foliage and prefers high humidity.", "Calathea Orbifolia", 79.99m, "Decorative plant with round striped leaves.", 10 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
