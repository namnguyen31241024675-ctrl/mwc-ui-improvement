using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _31241024675_NguyenThanhNam.Migrations
{
    /// <inheritdoc />
    public partial class AddShippingFieldsToHoaDon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShippingAddress",
                table: "HoaDons",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShippingEmail",
                table: "HoaDons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShippingName",
                table: "HoaDons",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShippingPhone",
                table: "HoaDons",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShippingAddress",
                table: "HoaDons");

            migrationBuilder.DropColumn(
                name: "ShippingEmail",
                table: "HoaDons");

            migrationBuilder.DropColumn(
                name: "ShippingName",
                table: "HoaDons");

            migrationBuilder.DropColumn(
                name: "ShippingPhone",
                table: "HoaDons");
        }
    }
}
