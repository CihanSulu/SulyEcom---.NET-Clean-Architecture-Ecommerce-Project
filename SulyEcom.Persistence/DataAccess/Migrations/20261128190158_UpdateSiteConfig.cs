using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SulyEcom.Persistence.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSiteConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "config_siteurl",
                table: "tbl_siteconfig",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "config_siteurl",
                table: "tbl_siteconfig");
        }
    }
}
