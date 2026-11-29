using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SulyEcom.Persistence.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ProductRate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "product_rate",
                table: "tbl_products",
                type: "decimal(2,1)",
                precision: 2,
                scale: 1,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "product_rate",
                table: "tbl_products");
        }
    }
}
