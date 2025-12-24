using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenSite.Migrations
{
    /// <inheritdoc />
    public partial class PlantImagesLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://florastore.com/cdn/shop/files/3512101_Atmosphere_04_SQ_MJ.jpg?v=1764599758&width=1800");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://cdn.shopify.com/s/files/1/0062/8532/8445/products/Bambino_FIddleLeafFIg_3_BB.jpg?v=1641843293");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://www.mydomaine.com/thmb/HsVfCOnAL26U_k3JHLKFZEt_jWg=/750x0/filters:no_upscale():max_bytes(150000):strip_icc()/1566417254329_20190821-1566417255317-b9314f1d9f7a4668a466c5ffb1913a8f.jpg");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://zielony-parapet.pl/4101-thickbox_default/aloe-vera-aloes-leczniczy.jpg");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "https://www.jungleboogie.pl/wp-content/uploads/2023/04/calathea-orbifolia_21x55-0-1536x2048-1-990x1320.jpeg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/4/40/Monstera_deliciosa.jpg");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/3/3a/Ficus_lyrata_01.jpg");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/4/4e/Sansevieria_trifasciata.jpg");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/f/fb/Aloe_vera_flower.jpg");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/1/12/Calathea_Orbifolia.jpg");
        }
    }
}
