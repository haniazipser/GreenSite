using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenSite.Migrations
{
    /// <inheritdoc />
    public partial class FixPlantImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://www.thespruce.com/thmb/hPevMR96qmcbz7c1bPuPlM6FpUY=/750x0/filters:no_upscale():max_bytes(150000):strip_icc()/snake-plant-care-overview-1902772-04-d3990a1d0e1d4202a824e929abb12fc1-349b52d646f04f31962707a703b94298.jpeg");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://www.mydomaine.com/thmb/HsVfCOnAL26U_k3JHLKFZEt_jWg=/750x0/filters:no_upscale():max_bytes(150000):strip_icc()/1566417254329_20190821-1566417255317-b9314f1d9f7a4668a466c5ffb1913a8f.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://www.mydomaine.com/thmb/HsVfCOnAL26U_k3JHLKFZEt_jWg=/750x0/filters:no_upscale():max_bytes(150000):strip_icc()/1566417254329_20190821-1566417255317-b9314f1d9f7a4668a466c5ffb1913a8f.jpg");

            migrationBuilder.UpdateData(
                table: "Plants",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/7/7f/Spathiphyllum_cochlearispathum1.jpg");
        }
    }
}
